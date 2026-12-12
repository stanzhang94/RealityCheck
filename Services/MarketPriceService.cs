using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RealityCheck.Data;
using RealityCheck.Models;
using StardewModdingAPI;
using StardewValley;

namespace RealityCheck.Services;

public class MarketPriceService
{
    public const double MinimumItemDailyFactor = 0.95;
    public const double MaximumItemDailyFactor = 1.05;

    [ThreadStatic]
    private static int vanillaPriceProbeDepth;

    private readonly ConfigService configService;
    private readonly MarketCategoryResolver marketCategoryResolver;
    private readonly WeatherFactorService weatherFactorService;
    private readonly FestivalFactorService festivalFactorService;
    private readonly OffSeasonFactorService offSeasonFactorService;
    private readonly MarketTrendService marketTrendService;
    private readonly IMonitor monitor;

    public MarketPriceService(
        ConfigService configService,
        MarketCategoryResolver marketCategoryResolver,
        WeatherFactorService weatherFactorService,
        FestivalFactorService festivalFactorService,
        OffSeasonFactorService offSeasonFactorService,
        MarketTrendService marketTrendService,
        IMonitor monitor
    )
    {
        this.configService = configService;
        this.marketCategoryResolver = marketCategoryResolver;
        this.weatherFactorService = weatherFactorService;
        this.festivalFactorService = festivalFactorService;
        this.offSeasonFactorService = offSeasonFactorService;
        this.marketTrendService = marketTrendService;
        this.monitor = monitor;
    }

    public bool IsShippingBinShadowPriceTestEnabled()
    {
        return this.configService.Config.Market.EnableShippingBinShadowPriceTest;
    }

    public bool IsShippingSettlementTraceEnabled()
    {
        return this.configService.Config.Market.EnableShippingSettlementVerboseTrace;
    }

    public bool IsShippingBinMarketSettlementEnabled()
    {
        return this.configService.Config.Market.EnableShippingBinMarketSettlement;
    }

    public bool IsVanillaPriceProbeActive()
    {
        return vanillaPriceProbeDepth > 0;
    }

    public string GetItemDailyFactorMinimumLabel()
    {
        return MinimumItemDailyFactor.ToString("0.000");
    }

    public string GetItemDailyFactorMaximumLabel()
    {
        return MaximumItemDailyFactor.ToString("0.000");
    }

    public List<MarketPriceTableEntry> GetSellableObjectMarketPriceTable(
        IEnumerable<LedgerEntry>? ledgerEntries = null
    )
    {
        List<MarketPriceTableEntry> entries = new();
        HashSet<string> entryKeys = new(StringComparer.OrdinalIgnoreCase);

        if (!Context.IsWorldReady)
            return entries;

        foreach (var pair in Game1.objectData)
        {
            string objectId = pair.Key;

            if (string.IsNullOrWhiteSpace(objectId))
                continue;

            string qualifiedItemId = objectId.StartsWith("(O)", StringComparison.Ordinal)
                ? objectId
                : $"(O){objectId}";

            Item item;

            try
            {
                item = ItemRegistry.Create(qualifiedItemId);
            }
            catch
            {
                continue;
            }

            int baseUnitPrice;

            try
            {
                baseUnitPrice = item.sellToStorePrice(-1L);
            }
            catch
            {
                continue;
            }

            MarketCategoryResult category = this.marketCategoryResolver.Resolve(
                item,
                baseUnitPrice
            );

            if (!category.IsMarketManaged)
                continue;

            if (category.IsGenericFlavoredArtisanTemplate)
                continue;

            string marketCommodityKey = string.IsNullOrWhiteSpace(category.MarketCommodityKey)
                ? item.QualifiedItemId
                : category.MarketCommodityKey;

            MarketPriceFactorBreakdown factors = this.GetCurrentMarketFactorBreakdown(
                category,
                marketCommodityKey,
                item
            );

            int marketUnitPrice = this.CalculateRecursiveMarketUnitPrice(
                marketCommodityKey,
                baseUnitPrice,
                factors.DailyMultiplier
            );

            double displayDailyMultiplier = this.GetDisplayDailyMultiplier(
                marketCommodityKey,
                marketUnitPrice
            );
            double displayTotalMultiplier = GetDisplayTotalMultiplier(
                baseUnitPrice,
                marketUnitPrice
            );

            this.RecordMarketPriceHistory(
                marketCommodityKey,
                item.QualifiedItemId,
                item.DisplayName,
                baseUnitPrice,
                marketUnitPrice,
                displayDailyMultiplier,
                displayTotalMultiplier
            );

            var entry = new MarketPriceTableEntry
            {
                ItemId = item.QualifiedItemId,
                MarketCommodityKey = marketCommodityKey,
                ParentItemId = category.ParentItemId,
                ItemName = item.DisplayName,
                BaseUnitPrice = baseUnitPrice,
                DailyMultiplier = displayDailyMultiplier,
                TotalMultiplier = displayTotalMultiplier,
                MarketMultiplier = displayTotalMultiplier,
                MarketUnitPrice = marketUnitPrice,
                Difference = marketUnitPrice - baseUnitPrice,
                IconItem = item
            };

            entries.Add(entry);
            entryKeys.Add(entry.MarketCommodityKey);
        }

        this.AddDiscoveredFlavoredArtisanEntries(
            entries,
            entryKeys,
            ledgerEntries
        );

        return entries
            .OrderByDescending(e => Math.Abs(e.Difference))
            .ThenBy(e => e.ItemName)
            .ToList();
    }

    internal bool TryGetAgedRoe(string key, string parentId, out Item? roe, out int basePrice)
    {
        // Reconstruct the standard product from the original fish, even if the
        // last sale in the ledger used a different quality or profit margin.
        roe = null;
        basePrice = 0;
        vanillaPriceProbeDepth++;
        try
        {
            roe = ArtisanIdentityService.CreateAgedRoe(key, parentId);
            if (roe is null)
                return false;

            basePrice = roe.sellToStorePrice(-1L);
            return basePrice >= MarketCategoryResolver.MinimumMarketManagedBaseUnitPrice;
        }
        catch (Exception ex)
        {
            this.monitor.Log($"Skipping aged roe for {parentId}: {ex.Message}", LogLevel.Warn);
            return false;
        }
        finally
        {
            vanillaPriceProbeDepth--;
        }
    }

    private void AddDiscoveredFlavoredArtisanEntries(
        List<MarketPriceTableEntry> entries,
        HashSet<string> entryKeys,
        IEnumerable<LedgerEntry>? ledgerEntries
    )
    {
        if (ledgerEntries is null)
            return;

        HashSet<string> added = new(StringComparer.OrdinalIgnoreCase);

        foreach (LedgerEntry entry in ledgerEntries.Reverse())
        {
            if (!this.IsDiscoveredFlavoredArtisanLedgerEntry(entry))
                continue;

            if (!added.Add(entry.MarketCommodityKey))
                continue;

            if (entryKeys.Contains(entry.MarketCommodityKey))
                continue;

            Item? iconItem;
            int baseUnitPrice;
            if (entry.ItemId == ArtisanIdentityService.AgedRoeId)
            {
                if (!this.TryGetAgedRoe(entry.MarketCommodityKey, entry.ParentItemId, out iconItem, out baseUnitPrice))
                    continue;
            }
            else
            {
                iconItem = this.TryCreateIconItem(entry.ItemId);
                baseUnitPrice = Math.Max(0, entry.BaseUnitPrice);
            }

            if (baseUnitPrice < MarketCategoryResolver.MinimumMarketManagedBaseUnitPrice)
                continue;

            MarketCategoryResult category = new()
            {
                Category = "FlavoredArtisan",
                IsMarketManaged = true,
                IsFlavoredArtisan = true,
                IsGenericFlavoredArtisanTemplate = false,
                MarketCommodityKey = entry.MarketCommodityKey,
                ParentItemId = entry.ParentItemId,
                ExclusionReason = string.Empty
            };

            MarketPriceFactorBreakdown factors = this.GetCurrentMarketFactorBreakdown(
                category,
                entry.MarketCommodityKey,
                iconItem
            );

            int marketUnitPrice = this.CalculateRecursiveMarketUnitPrice(
                entry.MarketCommodityKey,
                baseUnitPrice,
                factors.DailyMultiplier
            );

            double displayDailyMultiplier = this.GetDisplayDailyMultiplier(
                entry.MarketCommodityKey,
                marketUnitPrice
            );
            double displayTotalMultiplier = GetDisplayTotalMultiplier(
                baseUnitPrice,
                marketUnitPrice
            );

            this.RecordMarketPriceHistory(
                entry.MarketCommodityKey,
                entry.ItemId,
                entry.ItemName,
                baseUnitPrice,
                marketUnitPrice,
                displayDailyMultiplier,
                displayTotalMultiplier
            );

            entries.Add(
                new MarketPriceTableEntry
                {
                    ItemId = entry.ItemId,
                    MarketCommodityKey = entry.MarketCommodityKey,
                    ParentItemId = entry.ParentItemId,
                    IsDiscoveredArtisan = true,
                    ItemName = entry.ItemName,
                    BaseUnitPrice = baseUnitPrice,
                    DailyMultiplier = displayDailyMultiplier,
                    TotalMultiplier = displayTotalMultiplier,
                    MarketMultiplier = displayTotalMultiplier,
                    MarketUnitPrice = marketUnitPrice,
                    Difference = marketUnitPrice - baseUnitPrice,
                    IconItem = iconItem
                }
            );

            entryKeys.Add(entry.MarketCommodityKey);
        }
    }

    private bool IsDiscoveredFlavoredArtisanLedgerEntry(LedgerEntry entry)
    {
        if (!string.Equals(entry.Type, "Income", StringComparison.OrdinalIgnoreCase))
            return false;

        return entry.BaseUnitPrice > 0
            && MarketCategoryResolver.CanListDiscoveredArtisan(
                entry.ItemId, entry.MarketCommodityKey, entry.ParentItemId);
    }

    private Item? TryCreateIconItem(string itemId)
    {
        if (string.IsNullOrWhiteSpace(itemId))
            return null;

        try
        {
            return ItemRegistry.Create(itemId);
        }
        catch
        {
            return null;
        }
    }

    public void UpdateAllMarketPricesForToday(
        IEnumerable<LedgerEntry>? ledgerEntries = null,
        IReadOnlyList<ExchangePosition>? positions = null
    )
    {
        if (!Context.IsWorldReady)
            return;

        var rows = this.GetSellableObjectMarketPriceTable(ledgerEntries);
        if (positions is null || positions.Count == 0)
            return;

        // An older save can still have a position after its discovery row is gone.
        // Keep settling the position without listing a new contract.
        var priced = rows.Select(row => row.MarketCommodityKey).ToHashSet(StringComparer.Ordinal);
        foreach (var position in positions)
        {
            if (position.IsOpenLike() && position.ItemId == ArtisanIdentityService.AgedRoeId
                && priced.Add(position.MarketCommodityKey)
                && this.TryGetAgedRoe(position.MarketCommodityKey, position.ParentItemId, out Item? roe, out int price)
                && roe is not null)
                this.GetShopSaleMarketUnitPrice(roe, price);
        }
    }

    public bool ShouldApplyMarketPricing(
        Item? item,
        int baseUnitPrice
    )
    {
        return this.marketCategoryResolver.ShouldApplyMarketPricing(
            item,
            baseUnitPrice
        );
    }

    public MarketPriceResult GetShippingBinMarketSellPrice(
        Item item,
        int quantity,
        int baseUnitPrice
    )
    {
        int safeQuantity = Math.Max(0, quantity);
        int safeBaseUnitPrice = Math.Max(0, baseUnitPrice);
        int baseTotal = safeBaseUnitPrice * safeQuantity;
        int normalQualityBaseUnitPrice = this.GetNormalQualityVanillaUnitPrice(
            item,
            safeBaseUnitPrice,
            -1L
        );

        MarketCategoryResult category = this.marketCategoryResolver.Resolve(
            item,
            normalQualityBaseUnitPrice
        );

        if (!category.IsMarketManaged)
        {
            return new MarketPriceResult
            {
                ItemName = item.DisplayName,
                ItemId = item.QualifiedItemId,
                Quantity = safeQuantity,
                BaseUnitPrice = safeBaseUnitPrice,
                BaseTotal = baseTotal,
                MarketMultiplier = 1.0,
                DailyMultiplier = 1.0,
                TotalMultiplier = 1.0,
                MarketTotal = baseTotal,
                MarketUnitPrice = safeBaseUnitPrice
            };
        }

        string marketCommodityKey = string.IsNullOrWhiteSpace(category.MarketCommodityKey)
            ? item.QualifiedItemId
            : category.MarketCommodityKey;

        MarketPriceFactorBreakdown factors = this.GetCurrentMarketFactorBreakdown(
            category,
            marketCommodityKey,
            item
        );

        int standardMarketUnitPrice = this.CalculateRecursiveMarketUnitPrice(
            marketCommodityKey,
            normalQualityBaseUnitPrice,
            factors.DailyMultiplier
        );
        int marketUnitPrice = ApplyItemQualityToStandardMarketPrice(
            item,
            standardMarketUnitPrice
        );
        int marketTotal = marketUnitPrice * safeQuantity;

        double displayDailyMultiplier = this.GetDisplayDailyMultiplier(
            marketCommodityKey,
            standardMarketUnitPrice
        );
        double displayTotalMultiplier = GetDisplayTotalMultiplier(
            normalQualityBaseUnitPrice,
            standardMarketUnitPrice
        );

        this.RecordMarketPriceHistory(
            marketCommodityKey,
            item.QualifiedItemId,
            item.DisplayName,
            normalQualityBaseUnitPrice,
            standardMarketUnitPrice,
            displayDailyMultiplier,
            displayTotalMultiplier
        );

        double saleTotalMultiplier = GetDisplayTotalMultiplier(
            safeBaseUnitPrice,
            marketUnitPrice
        );

        return new MarketPriceResult
        {
            ItemName = item.DisplayName,
            ItemId = item.QualifiedItemId,
            Quantity = safeQuantity,
            BaseUnitPrice = safeBaseUnitPrice,
            BaseTotal = baseTotal,
            MarketMultiplier = saleTotalMultiplier,
            DailyMultiplier = displayDailyMultiplier,
            TotalMultiplier = saleTotalMultiplier,
            MarketTotal = marketTotal,
            MarketUnitPrice = safeQuantity > 0
                ? (double)marketTotal / safeQuantity
                : 0.0
        };
    }

    public MarketPriceResult GetShippingBinShadowSellPrice(
        Item item,
        int quantity,
        int baseUnitPrice
    )
    {
        return this.GetShippingBinMarketSellPrice(
            item,
            quantity,
            baseUnitPrice
        );
    }

    public int GetShopSaleMarketUnitPrice(
        Item item,
        int baseUnitPrice,
        long specificPlayerId = -1L
    )
    {
        int safeBaseUnitPrice = Math.Max(0, baseUnitPrice);
        int normalQualityBaseUnitPrice = this.GetNormalQualityVanillaUnitPrice(
            item,
            safeBaseUnitPrice,
            specificPlayerId
        );

        MarketCategoryResult category = this.marketCategoryResolver.Resolve(
            item,
            normalQualityBaseUnitPrice
        );

        if (!category.IsMarketManaged)
            return safeBaseUnitPrice;

        string marketCommodityKey = string.IsNullOrWhiteSpace(category.MarketCommodityKey)
            ? item.QualifiedItemId
            : category.MarketCommodityKey;

        MarketPriceFactorBreakdown factors = this.GetCurrentMarketFactorBreakdown(
            category,
            marketCommodityKey,
            item
        );

        int standardMarketUnitPrice = this.CalculateRecursiveMarketUnitPrice(
            marketCommodityKey,
            normalQualityBaseUnitPrice,
            factors.DailyMultiplier
        );

        double displayDailyMultiplier = this.GetDisplayDailyMultiplier(
            marketCommodityKey,
            standardMarketUnitPrice
        );
        double displayTotalMultiplier = GetDisplayTotalMultiplier(
            normalQualityBaseUnitPrice,
            standardMarketUnitPrice
        );

        this.RecordMarketPriceHistory(
            marketCommodityKey,
            item.QualifiedItemId,
            item.DisplayName,
            normalQualityBaseUnitPrice,
            standardMarketUnitPrice,
            displayDailyMultiplier,
            displayTotalMultiplier
        );

        return ApplyItemQualityToStandardMarketPrice(
            item,
            standardMarketUnitPrice
        );
    }

    private int GetNormalQualityVanillaUnitPrice(
        Item item,
        int fallbackUnitPrice,
        long specificPlayerId
    )
    {
        int safeFallbackUnitPrice = Math.Max(0, fallbackUnitPrice);

        if (!UsesStandardQualityMarketPricing(item) || item.Quality == 0)
            return safeFallbackUnitPrice;

        try
        {
            Item normalQualityItem = item.getOne();
            normalQualityItem.Stack = Math.Max(1, item.Stack);
            normalQualityItem.Quality = 0;

            vanillaPriceProbeDepth++;
            return Math.Max(0, normalQualityItem.sellToStorePrice(specificPlayerId));
        }
        catch (Exception ex)
        {
            this.monitor.Log(
                $"Failed to probe normal-quality vanilla price for {item.DisplayName}: {ex.GetType().Name}: {ex.Message}",
                LogLevel.Warn
            );

            int qualityNumerator = GetQualityPriceNumerator(item.Quality);
            return qualityNumerator > 4
                ? Math.Max(0, (int)((long)safeFallbackUnitPrice * 4 / qualityNumerator))
                : safeFallbackUnitPrice;
        }
        finally
        {
            if (vanillaPriceProbeDepth > 0)
                vanillaPriceProbeDepth--;
        }
    }

    private static int ApplyItemQualityToStandardMarketPrice(
        Item item,
        int standardMarketUnitPrice
    )
    {
        int safeStandardMarketUnitPrice = Math.Max(0, standardMarketUnitPrice);

        if (!UsesStandardQualityMarketPricing(item))
            return safeStandardMarketUnitPrice;

        int qualityNumerator = GetQualityPriceNumerator(item.Quality);
        long adjustedPrice = (long)safeStandardMarketUnitPrice * qualityNumerator / 4;
        return adjustedPrice > int.MaxValue
            ? int.MaxValue
            : (int)adjustedPrice;
    }

    private static bool UsesStandardQualityMarketPricing(Item item)
    {
        return item is StardewValley.Object obj
            && obj is not Fence
            && obj.Category != StardewValley.Object.tackleCategory;
    }

    private static int GetQualityPriceNumerator(int quality)
    {
        return quality switch
        {
            StardewValley.Object.medQuality => 5,
            StardewValley.Object.highQuality => 6,
            StardewValley.Object.bestQuality => 8,
            _ => 4
        };
    }

    public MarketPriceFactorBreakdown GetCurrentMarketFactorBreakdown(
        MarketCategoryResult category,
        string marketCommodityKey,
        Item? item = null
    )
    {
        double itemDailyFactor = this.GetItemDailyFactor(marketCommodityKey);
        MarketTrendSnapshot trend = this.marketTrendService.GetTrendSnapshot(marketCommodityKey);

        if (category.IsFlavoredArtisan)
        {
            MarketPriceFactorBreakdown artisanTransmission = this.GetArtisanTransmissionFactor(category);

            return new MarketPriceFactorBreakdown
            {
                DailyMultiplier = CombineFactorDeltas(
                    trend.TodayTrendChange,
                    itemDailyFactor,
                    artisanTransmission.DailyMultiplier
                ),
                TotalMultiplier = CombineFactorDeltas(
                    trend.TodayTrendChange,
                    itemDailyFactor,
                    artisanTransmission.DailyMultiplier
                )
            };
        }

        double weatherFactor = this.weatherFactorService.GetWeatherFactor(category.Category);
        double festivalFactor = this.festivalFactorService.GetFestivalFactor(category.Category);
        double offSeasonFactor = this.offSeasonFactorService.GetOffSeasonFactor(
            category,
            item,
            marketCommodityKey
        );

        return new MarketPriceFactorBreakdown
        {
            DailyMultiplier = CombineFactorDeltas(
                trend.TodayTrendChange,
                itemDailyFactor,
                weatherFactor,
                festivalFactor,
                offSeasonFactor
            ),
            TotalMultiplier = CombineFactorDeltas(
                trend.TodayTrendChange,
                itemDailyFactor,
                weatherFactor,
                festivalFactor,
                offSeasonFactor
            )
        };
    }

    private MarketPriceFactorBreakdown GetArtisanTransmissionFactor(MarketCategoryResult artisanCategory)
    {
        if (!artisanCategory.IsFlavoredArtisan)
            return new MarketPriceFactorBreakdown();

        if (string.IsNullOrWhiteSpace(artisanCategory.ParentItemId))
            return new MarketPriceFactorBreakdown();

        Item? parentItem = this.TryCreateIconItem(artisanCategory.ParentItemId);

        if (parentItem is null)
            return new MarketPriceFactorBreakdown();

        int parentBaseUnitPrice;

        try
        {
            parentBaseUnitPrice = Math.Max(0, parentItem.sellToStorePrice(-1L));
        }
        catch
        {
            return new MarketPriceFactorBreakdown();
        }

        MarketCategoryResult parentCategory = this.marketCategoryResolver.Resolve(
            parentItem,
            parentBaseUnitPrice
        );

        if (!parentCategory.IsMarketManaged)
            return new MarketPriceFactorBreakdown();

        if (parentCategory.IsFlavoredArtisan)
            return new MarketPriceFactorBreakdown();

        string parentMarketCommodityKey = string.IsNullOrWhiteSpace(parentCategory.MarketCommodityKey)
            ? parentItem.QualifiedItemId
            : parentCategory.MarketCommodityKey;

        MarketPriceFactorBreakdown parentFactors = this.GetBaseMarketFactorBreakdownWithoutArtisanTransmission(
            parentCategory,
            parentMarketCommodityKey,
            parentItem
        );

        return new MarketPriceFactorBreakdown
        {
            DailyMultiplier = Math.Max(0.0, 1.0 + (parentFactors.DailyMultiplier - 1.0) * 0.5),
            TotalMultiplier = Math.Max(0.0, 1.0 + (parentFactors.TotalMultiplier - 1.0) * 0.5)
        };
    }

    private MarketPriceFactorBreakdown GetBaseMarketFactorBreakdownWithoutArtisanTransmission(
        MarketCategoryResult category,
        string marketCommodityKey,
        Item? item
    )
    {
        double itemDailyFactor = this.GetItemDailyFactor(marketCommodityKey);
        MarketTrendSnapshot trend = this.marketTrendService.GetTrendSnapshot(marketCommodityKey);
        double weatherFactor = this.weatherFactorService.GetWeatherFactor(category.Category);
        double festivalFactor = this.festivalFactorService.GetFestivalFactor(category.Category);
        double offSeasonFactor = this.offSeasonFactorService.GetOffSeasonFactor(
            category,
            item,
            marketCommodityKey
        );

        return new MarketPriceFactorBreakdown
        {
            DailyMultiplier = CombineFactorDeltas(
                trend.TodayTrendChange,
                itemDailyFactor,
                weatherFactor,
                festivalFactor,
                offSeasonFactor
            ),
            TotalMultiplier = CombineFactorDeltas(
                trend.TodayTrendChange,
                itemDailyFactor,
                weatherFactor,
                festivalFactor,
                offSeasonFactor
            )
        };
    }

    private void RecordMarketPriceHistory(
        string marketCommodityKey,
        string itemId,
        string itemName,
        int baseUnitPrice,
        int marketUnitPrice,
        double displayDailyMultiplier,
        double displayTotalMultiplier
    )
    {
        this.marketTrendService.RecordPrice(
            marketCommodityKey,
            itemId,
            itemName,
            baseUnitPrice,
            marketUnitPrice,
            displayDailyMultiplier,
            displayTotalMultiplier
        );
    }


    // Step 16.6 formula model:
    // Today market price = yesterday market price * today multiplier.
    // Today multiplier = 1 + trend offset today + item daily offset + weather offset + festival offset + off-season offset + artisan transmission offset.
    // Base price is only used when there is no previous market price, and for total multiplier display / boundary checks.
    private int CalculateRecursiveMarketUnitPrice(
        string marketCommodityKey,
        int baseUnitPrice,
        double dailyMultiplier
    )
    {
        int safeBaseUnitPrice = Math.Max(0, baseUnitPrice);

        if (safeBaseUnitPrice <= 0)
            return 0;

        int previousMarketUnitPrice = this.marketTrendService.GetPreviousMarketUnitPrice(
            marketCommodityKey,
            safeBaseUnitPrice
        );

        double safeDailyMultiplier = Math.Max(0.0, dailyMultiplier);

        return Math.Max(
            0,
            (int)Math.Round(
                previousMarketUnitPrice * safeDailyMultiplier,
                MidpointRounding.AwayFromZero
            )
        );
    }

    private double GetDisplayDailyMultiplier(
        string marketCommodityKey,
        int currentMarketUnitPrice
    )
    {
        return this.marketTrendService.GetDayOverDayMultiplier(
            marketCommodityKey,
            currentMarketUnitPrice
        );
    }

    private static double GetDisplayTotalMultiplier(
        int baseUnitPrice,
        int marketUnitPrice
    )
    {
        if (baseUnitPrice <= 0)
            return 1.0;

        return Math.Max(0.0, (double)Math.Max(0, marketUnitPrice) / baseUnitPrice);
    }

    private static double CombineFactorDeltas(params double[] factors)
    {
        double total = 1.0;

        foreach (double factor in factors)
        {
            if (double.IsNaN(factor) || double.IsInfinity(factor))
                continue;

            total += Math.Max(0.0, factor) - 1.0;
        }

        return Math.Max(0.0, total);
    }


    public IReadOnlyList<MarketPriceHistoryPoint> GetMarketPriceHistory(string marketCommodityKey)
    {
        return this.marketTrendService.GetHistory(marketCommodityKey);
    }

    public int CalculateMarketUnitPrice(
        int baseUnitPrice,
        double multiplier
    )
    {
        if (baseUnitPrice <= 0)
            return 0;

        double safeMultiplier = Math.Max(0.0, multiplier);

        return Math.Max(
            0,
            (int)Math.Round(
                baseUnitPrice * safeMultiplier,
                MidpointRounding.AwayFromZero
            )
        );
    }

    public int CalculateMarketTotal(
        int baseTotal,
        double multiplier
    )
    {
        if (baseTotal <= 0)
            return 0;

        double safeMultiplier = Math.Max(0.0, multiplier);

        return Math.Max(
            0,
            (int)Math.Round(
                baseTotal * safeMultiplier,
                MidpointRounding.AwayFromZero
            )
        );
    }

    public double GetItemDailyFactor(string marketCommodityKey)
    {
        if (string.IsNullOrWhiteSpace(marketCommodityKey))
            return 1.0;

        string seed = $"{Game1.uniqueIDForThisGame}|{Game1.year}|{Game1.currentSeason}|{Game1.dayOfMonth}|{marketCommodityKey}";
        ulong hash = ComputeStableHash(seed);
        double normalized = hash / (double)ulong.MaxValue;

        return MinimumItemDailyFactor
            + normalized * (MaximumItemDailyFactor - MinimumItemDailyFactor);
    }

    private static ulong ComputeStableHash(string text)
    {
        const ulong offsetBasis = 14695981039346656037UL;
        const ulong prime = 1099511628211UL;

        unchecked
        {
            ulong hash = offsetBasis;

            foreach (byte value in Encoding.UTF8.GetBytes(text))
            {
                hash ^= value;
                hash *= prime;
            }

            return hash;
        }
    }
}
