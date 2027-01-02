using System.Text.RegularExpressions;
using Eco.Gameplay.Objects;
using Eco.Gameplay.Players;
using jcdcdev.Eco.Core.Services;
using Over9000SignPowerMod.Plugins.Interfaces;

namespace jcdcdev.Eco.Signs.Patterns;

public partial class StoreCountSign : IOver9000SignPowerModPluginTag
{
    public bool CanProcessed(WorldObject worldObject, User registrar) => true;

    public string ProcessTag(Match match, int tagNum, WorldObject worldObject, User registrar) =>
        StoreService.Data.Stores.Count.ToString();

    public string TagName => "storeCount";
    public bool Enabled => true;
    public Regex TagRegex => Pattern();

    [GeneratedRegex("</storeCount>", RegexOptions.Compiled)]
    private static partial Regex Pattern();
}
