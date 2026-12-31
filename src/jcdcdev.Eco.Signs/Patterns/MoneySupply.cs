using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Eco.Gameplay.Economy;
using Eco.Gameplay.Objects;
using Eco.Gameplay.Players;
using Over9000SignPowerMod.Plugins.Interfaces;

namespace jcdcdev.Eco.Signs.Patterns;

public partial class MoneySupply : IOver9000SignPowerModPluginTag
{
    public bool CanProcessed(WorldObject worldObject, User registrar) => true;

    public string ProcessTag(Match match, int tagNum, WorldObject worldObject, User registrar)
    {
        var currencyName = match.Groups[1].Value.Trim();
        if (string.IsNullOrWhiteSpace(currencyName))
        {
            var total = CurrencyManager.Currencies.Sum(x => x.Circulation);
            return total.ToString("F2", CultureInfo.InvariantCulture);
        }

        var currency = CurrencyManager.Currencies.FirstOrDefault(
            x => string.Equals(x.Name, currencyName, StringComparison.OrdinalIgnoreCase));
        if (currency == null)
        {
            return string.Format(Constants.Errors.CurrencyNotFound, currencyName);
        }

        var builder = new StringBuilder();
        builder.Append($"{currency.Name}<br>");
        builder.Append("<size=70%>");
        builder.Append($"Circulation {currency.Circulation.ToString("F2", CultureInfo.InvariantCulture)}<br>");
        builder.Append($"Total supply {currency.TotalCurrency.ToString("F2", CultureInfo.InvariantCulture)}");
        builder.Append("</size>");
        return builder.ToString();
    }

    public string TagName => "moneySupply";
    public bool Enabled => true;
    public Regex TagRegex => Pattern();

    [GeneratedRegex(@"</moneySupply([^>]*)>", RegexOptions.Compiled)]
    private static partial Regex Pattern();
}
