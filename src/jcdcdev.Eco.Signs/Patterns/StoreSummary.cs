using System.Text;
using System.Text.RegularExpressions;
using Eco.Gameplay.Objects;
using Eco.Gameplay.Players;
using jcdcdev.Eco.Core.Services;
using Over9000SignPowerMod.Plugins.Interfaces;

namespace jcdcdev.Eco.Signs.Patterns;

public partial class StoreSummary : IOver9000SignPowerModPluginTag
{
    public bool CanProcessed(WorldObject worldObject, User registrar) => true;

    public string ProcessTag(Match match, int tagNum, WorldObject worldObject, User registrar)
    {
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

        var selling = store.Selling.Count;
        var buying = store.Buying.Count;
        var outOfStock = store.Selling
            .Concat(store.Buying)
            .Count(x => x.Stack == null || x.Stack.Quantity <= 0);

        var builder = new StringBuilder();
        builder.Append("<size=70%>");
        builder.Append($"Selling {selling}<br>");
        builder.Append($"Buying {buying}<br>");
        builder.Append($"Out of stock {outOfStock}");
        builder.Append("</size>");
        return builder.ToString();
    }

    public string TagName => "storeSummary";
    public bool Enabled => true;
    public Regex TagRegex => Pattern();

    [GeneratedRegex(@"</storeSummary([^>]*)>", RegexOptions.Compiled)]
    private static partial Regex Pattern();
}
