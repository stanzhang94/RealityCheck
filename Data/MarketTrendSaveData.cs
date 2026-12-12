using System.Collections.Generic;
using RealityCheck.Models;

namespace RealityCheck.Data;

public class MarketTrendSaveData
{
    public string PricingModelVersion { get; set; } = string.Empty;

    // Independent of the global pricing model. Missing in pre-fix saves.
    public int AgedRoePriceMigrationVersion { get; set; }

    public Dictionary<string, MarketTrendItemState> TrendStates { get; set; } = new();

    public Dictionary<string, List<MarketPriceHistoryPoint>> PriceHistory { get; set; } = new();
}
