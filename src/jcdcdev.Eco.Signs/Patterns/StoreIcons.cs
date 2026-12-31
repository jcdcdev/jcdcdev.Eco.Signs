using System.Collections.Concurrent;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Eco.Gameplay.Components;
using Eco.Gameplay.Objects;
using Eco.Gameplay.Players;
using jcdcdev.Eco.Core.Services;
using Over9000SignPowerMod.Plugins.Interfaces;

namespace jcdcdev.Eco.Signs.Patterns;

public partial class StoreIcons : IOver9000SignPowerModPluginTag
{
    private static readonly ConcurrentDictionary<(Guid ObjectId, int TagNum), int> Counts = new();

    static StoreIcons()
    {
        WorldObjectManager.WorldObjectRemovedEvent.Add(RemoveState);
    }

    public bool CanProcessed(WorldObject worldObject, User registrar) => true;

    public string ProcessTag(Match match, int tagNum, WorldObject worldObject, User registrar)
    {
        var key = (worldObject.ObjectID, tagNum);
        var tick = GetCurrentTick(key);
        var id = Constants.RegexPatterns.Guid.Match(match.Value);
        if (!Guid.TryParse(id.Value, out var guid))
        {
            return Constants.Errors.StoreInvalid;
        }

        var store = StoreService.Data.Get(guid);
        if (store == null)
        {
            return Constants.Errors.StoreNotFound;
        }

        var selling = match.Value.Contains("sell");
        var buying = match.Value.Contains("buy");
        var showPrice = match.Value.Contains("price");
        var showStock = match.Value.Contains("stock");
        var oos = match.Value.Contains("oos");
        if (!buying && !selling)
        {
            buying = true;
            selling = true;
        }

        var items = new List<TradeOffer>();
        if (selling)
        {
            var sellingItems = store.Selling;
            if (!oos)
            {
                sellingItems = sellingItems.Where(x => x.MaxNumWanted > 0).ToList();
            }

            items.AddRange(sellingItems);
        }

        if (buying)
        {
            var buyingItems = store.Buying;
            if (!oos)
            {
                buyingItems = buyingItems.Where(x => x.Stack.Quantity > 0).ToList();
            }

            items.AddRange(buyingItems);
        }

        if (items.Count == 0)
        {
            return string.Empty;
        }

        if (tick > items.Count)
        {
            tick = 1;
        }

        var item = items[tick - 1];
        var output = new StringBuilder();
        if (showPrice || showStock)
        {
            output.Append("<br>");
        }

        if (showStock)
        {
            var stock = item.Buying ? item.MaxNumWanted : item.Stack.Quantity;
            stock = Math.Min(stock, 999);
            var stockText = stock.ToString();
            output.Append($"{stockText}<br>");
        }

        output.Append($"<ecoicon item='{item.Stack.Item?.Name}'>");

        if (showPrice)
        {
            if (showStock)
            {
                output.Append("<br>");
            }

            output.Append(
                $"<br><size=50%><ecoicon name=\"Currency\"> {item.Price.ToString("F2", CultureInfo.InvariantCulture)}</size>");
        }

        tick++;
        SetNextTick(key, tick);
        return output.ToString();
    }

    public string TagName => "store";
    public bool Enabled => true;
    public Regex TagRegex => Pattern();

    private static int GetCurrentTick((Guid ObjectId, int TagNum) key) => Counts.GetValueOrDefault(key, 1);

    private static void SetNextTick((Guid ObjectId, int TagNum) key, int tick) => Counts[key] = tick;

    private static void RemoveState(WorldObject worldObject)
    {
        if (worldObject == null) return;
        foreach (var key in Counts.Keys.Where(x => x.ObjectId == worldObject.ObjectID).ToList())
        {
            Counts.TryRemove(key, out _);
        }
    }
    
    [GeneratedRegex("</store (.*?)>", RegexOptions.Compiled)]
    private static partial Regex Pattern();
}