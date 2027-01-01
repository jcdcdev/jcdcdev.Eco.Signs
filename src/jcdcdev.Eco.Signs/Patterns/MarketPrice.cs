using System.Collections.Concurrent;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Eco.Gameplay.Components;
using Eco.Gameplay.Items;
using Eco.Gameplay.Objects;
using Eco.Gameplay.Players;
using jcdcdev.Eco.Core.Models;
using jcdcdev.Eco.Core.Services;
using Over9000SignPowerMod.Plugins.Interfaces;

namespace jcdcdev.Eco.Signs.Patterns;

public partial class MarketPrice : IOver9000SignPowerModPluginTag
{
    private static readonly ConcurrentDictionary<string, ItemLookup> ItemLookups = new(StringComparer.OrdinalIgnoreCase);
    private static readonly object CacheLock = new();
    private static StoreLookup? _cachedSnapshot;
    private static Dictionary<(Type ItemType, bool Buying), float> _bestPrices = new();

    public bool CanProcessed(WorldObject worldObject, User registrar) => true;

    public string ProcessTag(Match match, int tagNum, WorldObject worldObject, User registrar)
    {
        var value = match.Groups[1].Value;
        var parts = value.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0)
        {
            return Constants.Errors.NoItemSpecified;
        }

        var showSell = false;
        var showBuy = false;
        var itemTokens = new List<string>();
        foreach (var part in parts)
        {
            if (part.Equals("sell", StringComparison.OrdinalIgnoreCase))
            {
                showSell = true;
                continue;
            }

            if (part.Equals("buy", StringComparison.OrdinalIgnoreCase))
            {
                showBuy = true;
                continue;
            }

            itemTokens.Add(part);
        }

        if (itemTokens.Count == 0)
        {
            return Constants.Errors.NoItemSpecified;
        }

        if (!showSell && !showBuy)
        {
            showSell = true;
            showBuy = true;
        }

        var itemQuery = string.Join(" ", itemTokens);
        var lookup = ResolveItem(itemQuery);
        if (lookup.Ambiguous)
        {
            return string.Format(Constants.Errors.ItemAmbiguous, itemQuery);
        }

        if (lookup.Item == null)
        {
            return string.Format(Constants.Errors.ItemNotFound, itemQuery);
        }

        var item = lookup.Item;
        var prices = GetBestPrices(item);
        var sell = prices.Sell;
        var buy = prices.Buy;
        var name = item.DisplayName.ToString();

        if (showSell && showBuy && sell == null && buy == null)
        {
            return $"{name}<br><size=70%>No offers</size>";
        }

        if (showSell && !showBuy && sell == null)
        {
            return $"{name}<br><size=70%>No sell offers</size>";
        }

        if (!showSell && showBuy && buy == null)
        {
            return $"{name}<br><size=70%>No buy offers</size>";
        }

        var builder = new StringBuilder();
        builder.Append($"{name}<br><size=70%>");
        if (showSell)
        {
            builder.Append($"Sell {FormatPrice(sell)}");
            if (showBuy)
            {
                builder.Append("<br>");
            }
        }

        if (showBuy)
        {
            builder.Append($"Buy {FormatPrice(buy)}");
        }

        builder.Append("</size>");
        return builder.ToString();
    }

    public string TagName => "marketPrice";
    public bool Enabled => true;
    public Regex TagRegex => Pattern();

    [GeneratedRegex(@"</marketPrice([^>]*)>", RegexOptions.Compiled)]
    private static partial Regex Pattern();

    private static ItemLookup ResolveItem(string query)
    {
        return ItemLookups.GetOrAdd(query, static key =>
        {
            var items = Item.AllItemsExceptHidden;
            var exact = items.Where(item => MatchesExact(item, key)).ToList();
            if (exact.Count == 1)
            {
                return new ItemLookup(exact[0], false);
            }

            if (exact.Count > 1)
            {
                return new ItemLookup(null, true);
            }

            var partial = items.Where(item => MatchesPartial(item, key)).ToList();
            return partial.Count switch
            {
                1 => new ItemLookup(partial[0], false),
                > 1 => new ItemLookup(null, true),
                _ => new ItemLookup(null, false)
            };
        });
    }

    private static bool MatchesExact(Item item, string query)
    {
        return string.Equals(item.Type.Name, query, StringComparison.OrdinalIgnoreCase)
            || string.Equals(WithoutItemSuffix(item.Type.Name), query, StringComparison.OrdinalIgnoreCase)
            || string.Equals(item.DisplayName.ToString(), query, StringComparison.OrdinalIgnoreCase)
            || string.Equals(item.DisplayName.NotTranslated, query, StringComparison.OrdinalIgnoreCase);
    }

    private static bool MatchesPartial(Item item, string query)
    {
        return item.Type.Name.Contains(query, StringComparison.OrdinalIgnoreCase)
            || WithoutItemSuffix(item.Type.Name).Contains(query, StringComparison.OrdinalIgnoreCase)
            || item.DisplayName.ToString().Contains(query, StringComparison.OrdinalIgnoreCase)
            || item.DisplayName.NotTranslated.Contains(query, StringComparison.OrdinalIgnoreCase);
    }

    private static string WithoutItemSuffix(string name)
    {
        return name.EndsWith("Item", StringComparison.Ordinal) ? name[..^4] : name;
    }

    private static (float? Sell, float? Buy) GetBestPrices(Item item)
    {
        var snapshot = StoreService.Data;
        EnsureCache(snapshot);
        _bestPrices.TryGetValue((item.Type, false), out var sell);
        _bestPrices.TryGetValue((item.Type, true), out var buy);
        return (_bestPrices.ContainsKey((item.Type, false)) ? sell : null,
            _bestPrices.ContainsKey((item.Type, true)) ? buy : null);
    }

    private static void EnsureCache(StoreLookup snapshot)
    {
        if (ReferenceEquals(_cachedSnapshot, snapshot))
        {
            return;
        }

        lock (CacheLock)
        {
            if (ReferenceEquals(_cachedSnapshot, snapshot))
            {
                return;
            }

            var bestPrices = new Dictionary<(Type ItemType, bool Buying), float>();
            foreach (var store in snapshot.Stores.Values)
            {
                foreach (var offer in store.Selling.Concat(store.Buying))
                {
                    if (offer.Stack == null || offer.Stack.Quantity <= 0)
                    {
                        continue;
                    }

                    if (!offer.HasPrice && offer.Price <= 0)
                    {
                        continue;
                    }

                    var types = offer.IsTagOffer
                        ? offer.MatchingTypes
                        : offer.Stack.Item == null
                            ? Array.Empty<Type>()
                            : new[] { offer.Stack.Item.Type };
                    foreach (var type in types)
                    {
                        var key = (type, offer.Buying);
                        if (!bestPrices.TryGetValue(key, out var current)
                            || (offer.Buying ? offer.Price > current : offer.Price < current))
                        {
                            bestPrices[key] = offer.Price;
                        }
                    }
                }
            }

            _bestPrices = bestPrices;
            _cachedSnapshot = snapshot;
        }
    }

    private static string FormatPrice(float? price)
    {
        return price?.ToString("F2", CultureInfo.InvariantCulture) ?? "-";
    }

    private sealed record ItemLookup(Item? Item, bool Ambiguous);
}
