using System.Text.RegularExpressions;
using Eco.Gameplay.Economy;
using Eco.Gameplay.Objects;
using Eco.Gameplay.Players;
using Over9000SignPowerMod.Plugins.Interfaces;

namespace jcdcdev.Eco.Signs.Patterns;

public partial class CurrencyCountSign : IOver9000SignPowerModPluginTag
{
    public bool CanProcessed(WorldObject worldObject, User registrar) => true;

    public string ProcessTag(Match match, int tagNum, WorldObject worldObject, User registrar) =>
        CurrencyManager.Currencies.Count().ToString();

    public string TagName => "currencyCount";
    public bool Enabled => true;
    public Regex TagRegex => Pattern();

    [GeneratedRegex("</currencyCount>", RegexOptions.Compiled)]
    private static partial Regex Pattern();
}
