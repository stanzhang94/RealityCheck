using System;
using System.Collections.Generic;
using StardewValley;

namespace RealityCheck.Services;

public sealed class MarketCategoryResolver
{
    public const int MinimumMarketManagedBaseUnitPrice = 10;

    private readonly ArtisanIdentityService artisanIdentityService;

    private static readonly HashSet<int> MarketCategoryWhitelist = new()
    {
        -2,  // Gem
        -4,  // Fish
        -5,  // Egg
        -6,  // Milk
        -15, // Metal Resource
        -16, // Building Resource
        -26, // Artisan Goods
        -75, // Vegetable
        -79, // Fruit
        -80, // Flower
        -81  // Forage / Greens
    };

    private static readonly HashSet<string> GenericFlavoredArtisanTemplateIds = new(StringComparer.OrdinalIgnoreCase)
    {
        "(O)342",           // Pickles
        "(O)344",           // Jelly
        "(O)348",           // Wine
        "(O)350",           // Juice
        ArtisanIdentityService.AgedRoeId,
        "(O)SmokedFish",
        "(O)DriedMushrooms",
        "(O)DriedFruit"
    };

    public MarketCategoryResolver(ArtisanIdentityService artisanIdentityService)
    {
        this.artisanIdentityService = artisanIdentityService;
    }

    internal static bool IsRetiredTemplate(string key)
    {
        return key is "(O)812" or "812" or "447" || GenericFlavoredArtisanTemplateIds.Contains(key);
    }

    internal static bool IsRetiredContract(string itemId, string key, string parentId)
    {
        if (IsRetiredTemplate(key))
            return true;

        if (key?.StartsWith("Artisan:", StringComparison.Ordinal) == true)
            return !CanListDiscoveredArtisan(itemId, key, parentId);

        return IsRetiredTemplate(itemId);
    }

    internal static bool CanListDiscoveredArtisan(string itemId, string key, string parentId)
    {
        // Old income rows may outlive their ingredient, or refer to a product
        // (e.g. unprocessed roe) which never passed the market category filter.
        return ArtisanIdentityService.IsValidDiscoveredIdentity(itemId, key, parentId)
            && !string.IsNullOrEmpty(itemId) && itemId.StartsWith("(O)", StringComparison.Ordinal)
            && Game1.objectData.TryGetValue(itemId[3..], out var product)
            && MarketCategoryWhitelist.Contains(product.Category);
    }

    public MarketCategoryResult Resolve(
        Item? item,
        int baseUnitPrice
    )
    {
        if (item is null)
            return MarketCategoryResult.NotManaged("MissingItem");

        int safeBaseUnitPrice = Math.Max(0, baseUnitPrice);
        string itemId = item.QualifiedItemId ?? string.Empty;
        if (!itemId.StartsWith("(O)", StringComparison.Ordinal) || !Game1.objectData.ContainsKey(itemId[3..]))
            return MarketCategoryResult.NotManaged("UnknownObject");

        string category = this.ResolveBaseCategory(item);
        ArtisanIdentity identity = this.artisanIdentityService.Resolve(item);
        bool isFlavoredArtisan = IsFlavoredArtisanIdentity(identity);
        bool isGenericTemplate = this.IsGenericFlavoredArtisanTemplate(item, identity);

        if (safeBaseUnitPrice < MinimumMarketManagedBaseUnitPrice)
        {
            return new MarketCategoryResult
            {
                Category = category,
                IsMarketManaged = false,
                IsFlavoredArtisan = isFlavoredArtisan,
                IsGenericFlavoredArtisanTemplate = isGenericTemplate,
                MarketCommodityKey = identity.MarketCommodityKey,
                ParentItemId = identity.ParentItemId,
                ExclusionReason = "BaseUnitPriceBelowMinimum"
            };
        }

        if (!MarketCategoryWhitelist.Contains(item.Category))
        {
            return new MarketCategoryResult
            {
                Category = category,
                IsMarketManaged = false,
                IsFlavoredArtisan = isFlavoredArtisan,
                IsGenericFlavoredArtisanTemplate = isGenericTemplate,
                MarketCommodityKey = identity.MarketCommodityKey,
                ParentItemId = identity.ParentItemId,
                ExclusionReason = "CategoryNotWhitelisted"
            };
        }

        if (this.IsSlimeEgg(item))
        {
            return new MarketCategoryResult
            {
                Category = category,
                IsMarketManaged = false,
                IsFlavoredArtisan = isFlavoredArtisan,
                IsGenericFlavoredArtisanTemplate = isGenericTemplate,
                MarketCommodityKey = identity.MarketCommodityKey,
                ParentItemId = identity.ParentItemId,
                ExclusionReason = "SlimeEgg"
            };
        }

        if (isGenericTemplate)
        {
            return new MarketCategoryResult
            {
                Category = category,
                IsMarketManaged = false,
                IsFlavoredArtisan = false,
                IsGenericFlavoredArtisanTemplate = true,
                MarketCommodityKey = identity.MarketCommodityKey,
                ParentItemId = identity.ParentItemId,
                ExclusionReason = "GenericFlavoredArtisanTemplate"
            };
        }

        return new MarketCategoryResult
        {
            Category = isFlavoredArtisan ? "FlavoredArtisan" : category,
            IsMarketManaged = true,
            IsFlavoredArtisan = isFlavoredArtisan,
            IsGenericFlavoredArtisanTemplate = false,
            MarketCommodityKey = identity.MarketCommodityKey,
            ParentItemId = identity.ParentItemId,
            ExclusionReason = string.Empty
        };
    }

    public bool ShouldApplyMarketPricing(
        Item? item,
        int baseUnitPrice
    )
    {
        return this.Resolve(item, baseUnitPrice).IsMarketManaged;
    }

    public bool IsGenericFlavoredArtisanTemplate(
        Item? item,
        ArtisanIdentity? identity = null
    )
    {
        if (item is null)
            return false;

        ArtisanIdentity resolvedIdentity = identity ?? this.artisanIdentityService.Resolve(item);

        if (IsFlavoredArtisanIdentity(resolvedIdentity))
            return false;

        string itemId = item.QualifiedItemId ?? string.Empty;
        // Fixed products like wild honey have no parent. A declared but unresolved
        // ingredient must never fall back to a shared market quote.
        return GenericFlavoredArtisanTemplateIds.Contains(itemId)
            || (item is StardewValley.Object obj
                && (ArtisanIdentityService.HasParent(obj)
                    || (obj.preserve.Value.HasValue && itemId != "(O)340")));
    }

    private string ResolveBaseCategory(Item item)
    {
        if (this.IsSlimeEgg(item))
            return "SlimeEgg";

        return item.Category switch
        {
            -2 => "Gem",
            -4 => "Fish",
            -5 => "Egg",
            -6 => "Milk",
            -15 => "MetalResource",
            -16 => "BuildingResource",
            -26 => "ArtisanGoods",
            -75 => "Vegetable",
            -79 => "Fruit",
            -80 => "Flower",
            -81 => "Forage",
            _ => "Unmanaged"
        };
    }

    private bool IsSlimeEgg(Item item)
    {
        return !string.IsNullOrWhiteSpace(item.Name)
            && item.Name.Contains("Slime Egg", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsFlavoredArtisanIdentity(ArtisanIdentity identity)
    {
        return !string.IsNullOrWhiteSpace(identity.MarketCommodityKey)
            && identity.MarketCommodityKey.StartsWith("Artisan:", StringComparison.OrdinalIgnoreCase)
            && !string.IsNullOrWhiteSpace(identity.ParentItemId);
    }
}

public sealed class MarketCategoryResult
{
    public string Category { get; init; } = "Unmanaged";

    public bool IsMarketManaged { get; init; }

    public bool IsFlavoredArtisan { get; init; }

    public bool IsGenericFlavoredArtisanTemplate { get; init; }

    public string MarketCommodityKey { get; init; } = string.Empty;

    public string ParentItemId { get; init; } = string.Empty;

    public string ExclusionReason { get; init; } = string.Empty;

    public static MarketCategoryResult NotManaged(string reason)
    {
        return new MarketCategoryResult
        {
            IsMarketManaged = false,
            ExclusionReason = reason
        };
    }
}
