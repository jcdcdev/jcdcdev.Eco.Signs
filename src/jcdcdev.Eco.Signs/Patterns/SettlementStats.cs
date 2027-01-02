using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Eco.Core.Systems;
using Eco.Gameplay.Objects;
using Eco.Gameplay.Players;
using Eco.Gameplay.Settlements;
using Over9000SignPowerMod.Plugins.Interfaces;

namespace jcdcdev.Eco.Signs.Patterns;

public partial class SettlementStats : IOver9000SignPowerModPluginTag
{
    public bool CanProcessed(WorldObject worldObject, User registrar) => true;

    public string ProcessTag(Match match, int tagNum, WorldObject worldObject, User registrar)
    {
        var parts = match.Groups[1].Value
            .Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0)
        {
            return Constants.Errors.NoSettlementSpecified;
        }

        var showPopulationOnly = false;
        var nameParts = new List<string>();
        foreach (var part in parts)
        {
            if (part.Equals("population", StringComparison.OrdinalIgnoreCase))
            {
                showPopulationOnly = true;
                continue;
            }

            nameParts.Add(part);
        }

        if (nameParts.Count == 0)
        {
            return Constants.Errors.NoSettlementSpecified;
        }

        var settlementName = string.Join(" ", nameParts);
        var settlements = Registrars.Get<Settlement>().ToList();
        var settlement = settlements.FirstOrDefault(
            x => string.Equals(x.Name, settlementName, StringComparison.OrdinalIgnoreCase)
                || string.Equals(x.OriginalName, settlementName, StringComparison.OrdinalIgnoreCase));
        if (settlement == null)
        {
            return string.Format(Constants.Errors.SettlementNotFound, settlementName);
        }

        var population = settlement.CitizenDemographic?.Count
            ?? settlement.Citizens?.Count
            ?? settlement.Citizenship?.CitizenCount
            ?? 0;
        if (showPopulationOnly)
        {
            return population.ToString();
        }

        var citizens = settlement.Citizens?.Count
            ?? settlement.Citizenship?.CitizenCount
            ?? 0;
        var cultureBoost = settlement.CultureBoost;
        var treasury = 0f;
        if (settlement.TreasuryBankAccount != null)
        {
            var currency = settlement.DefaultCurrency;
            treasury = currency != null
                ? settlement.TreasuryBankAccount.GetCurrencyHoldingVal(currency)
                : settlement.TreasuryBankAccount.CurrencyHoldings.Values.Sum(x => x.Val);
        }

        var builder = new StringBuilder();
        builder.Append("<size=70%>");
        builder.Append($"Population {population}<br>");
        builder.Append($"Citizens {citizens}<br>");
        builder.Append($"Culture boost {cultureBoost.ToString("F2", CultureInfo.InvariantCulture)}<br>");
        builder.Append($"Treasury {treasury.ToString("F2", CultureInfo.InvariantCulture)}");
        builder.Append("</size>");
        return builder.ToString();
    }

    public string TagName => "settlement";
    public bool Enabled => true;
    public Regex TagRegex => Pattern();

    [GeneratedRegex(@"</settlement([^>]*)>", RegexOptions.Compiled)]
    private static partial Regex Pattern();
}
