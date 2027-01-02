using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using Eco.Gameplay.Components;
using Eco.Gameplay.Objects;
using Eco.Gameplay.Players;
using Eco.Gameplay.PowerGrids;
using Over9000SignPowerMod.Plugins.Interfaces;

namespace jcdcdev.Eco.Signs.Patterns;

public partial class PowerGridSummary : IOver9000SignPowerModPluginTag
{
    private static readonly object CacheLock = new();
    private static readonly PropertyInfo PowerGridsProperty = typeof(PowerGridManager).GetProperty("PowerGrids")!;
    private static readonly TimeSpan CacheDuration = TimeSpan.FromSeconds(1);
    private static PowerSnapshot _cache = new(new GridSnapshot(0, 0, 0, 0, 0), new Dictionary<Guid, GridSnapshot>(), 0);
    private static DateTime _cacheTime = DateTime.MinValue;

    public bool CanProcessed(WorldObject worldObject, User registrar) => true;

    public string ProcessTag(Match match, int tagNum, WorldObject worldObject, User registrar)
    {
        var snapshot = GetSnapshot();
        if (snapshot.GridCount == 0)
        {
            return Constants.Errors.NoPowerGrids;
        }

        var value = match.Groups[1].Value.Trim();
        GridSnapshot grid;
        if (string.IsNullOrWhiteSpace(value))
        {
            grid = snapshot.Aggregate;
        }
        else
        {
            var id = Constants.RegexPatterns.Guid.Match(value);
            if (!Guid.TryParse(id.Value, out var guid))
            {
                return Constants.Errors.PowerGridInvalid;
            }

            if (!snapshot.ByObject.TryGetValue(guid, out grid!))
            {
                return Constants.Errors.PowerGridNotFound;
            }
        }

        var builder = new StringBuilder();
        builder.Append("<size=70%>");
        builder.Append($"Stored {Format(grid.Stored)}/{Format(grid.Capacity)}<br>");
        builder.Append($"Supply {Format(grid.Supply)}<br>");
        builder.Append($"Demand {Format(grid.Demand)}<br>");
        builder.Append($"Efficiency {(grid.Efficiency * 100f).ToString("F0", CultureInfo.InvariantCulture)}%");
        builder.Append("</size>");
        return builder.ToString();
    }

    public string TagName => "powerGrid";
    public bool Enabled => true;
    public Regex TagRegex => Pattern();

    [GeneratedRegex(@"</powerGrid([^>]*)>", RegexOptions.Compiled)]
    private static partial Regex Pattern();

    private static string Format(float value)
    {
        return value.ToString("F1", CultureInfo.InvariantCulture);
    }

    private static PowerSnapshot GetSnapshot()
    {
        lock (CacheLock)
        {
            var now = DateTime.UtcNow;
            if (now - _cacheTime < CacheDuration)
            {
                return _cache;
            }

            var powerGridSet = (IEnumerable?)PowerGridsProperty.GetValue(PowerGridManager.Obj);
            var grids = powerGridSet?.Cast<PowerGrid>().ToList() ?? new List<PowerGrid>();
            var byObject = new Dictionary<Guid, GridSnapshot>();
            var totalStored = 0f;
            var totalCapacity = 0f;
            var totalSupply = 0f;
            var totalDemand = 0f;

            foreach (var powerGrid in grids)
            {
                var components = powerGrid.Components.ToList();
                var stored = components.Sum(x => x.EnergyAccumalated);
                var capacity = components.Sum(x => x.AccumulatorCapacity);
                var grid = new GridSnapshot(stored, capacity, powerGrid.EnergySupply, powerGrid.EnergyDemand, powerGrid.Efficiency);

                totalStored += stored;
                totalCapacity += capacity;
                totalSupply += powerGrid.EnergySupply;
                totalDemand += powerGrid.EnergyDemand;

                foreach (var component in components)
                {
                    var parent = component.Parent;
                    if (parent != null)
                    {
                        byObject[parent.ObjectID] = grid;
                    }
                }
            }

            var aggregate = new GridSnapshot(
                totalStored,
                totalCapacity,
                totalSupply,
                totalDemand,
                totalDemand > float.Epsilon ? Math.Min(1f, totalSupply / totalDemand) : 0f);

            _cache = new PowerSnapshot(aggregate, byObject, grids.Count);
            _cacheTime = now;
            return _cache;
        }
    }

    private sealed record GridSnapshot(float Stored, float Capacity, float Supply, float Demand, float Efficiency);

    private sealed record PowerSnapshot(GridSnapshot Aggregate, Dictionary<Guid, GridSnapshot> ByObject, int GridCount);
}
