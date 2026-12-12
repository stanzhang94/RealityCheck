using System;
using System.Collections.Generic;
using System.Reflection;
using StardewModdingAPI;
using StardewValley;

namespace RealityCheck.Services;

public sealed class ArtisanIdentityService
{
    internal const string AgedRoeId = "(O)447";

    public ArtisanIdentityService(IMonitor monitor)
    {
    }

    public ArtisanIdentity Resolve(Item item)
    {
        if (item is null)
            return CreateFallbackIdentity(string.Empty);

        string itemId = item.QualifiedItemId ?? string.Empty;

        // Aged roe stores the original fish ID, not the intermediate roe ID.
        // Goby is a vanilla fish with a non-numeric ID in Stardew Valley 1.6.
        if (itemId == AgedRoeId)
        {
            if (item is not StardewValley.Object roe
                || roe.preserve.Value != StardewValley.Object.PreserveType.AgedRoe
                || !IsRoeFish(roe.preservedParentSheetIndex.Value))
                return CreateFallbackIdentity(itemId);

            string fishId = $"(O){roe.preservedParentSheetIndex.Value}";
            return new ArtisanIdentity($"Artisan:AgedRoe:{fishId}", fishId);
        }

        string? preserveType = this.TryReadPreserveType(item);

        // Don't infer a different parent from tags when an explicit ID is unknown.
        string? parent = item is StardewValley.Object obj && HasParent(obj)
            ? obj.preservedParentSheetIndex.Value
            : (this.TryReadPreservedParentSheetIndex(item)
                ?? this.TryReadPreservedParentSheetIndexFromContextTags(item))?.ToString();

        if (!IsKnownNumericParent(parent) || !IsKnownPreserveType(preserveType))
            return CreateFallbackIdentity(itemId);

        string parentItemId = $"(O){parent}";

        return new ArtisanIdentity(
            MarketCommodityKey: $"Artisan:{preserveType}:{parentItemId}",
            ParentItemId: parentItemId
        );
    }

    internal static bool HasParent(StardewValley.Object item)
    {
        string? id = item.preservedParentSheetIndex.Value;
        return !string.IsNullOrWhiteSpace(id) && id != "-1";
    }

    private static bool IsKnownNumericParent(string? id)
    {
        return int.TryParse(id, out int index) && index >= 0 && id == index.ToString()
            && Game1.objectData.ContainsKey(id);
    }

    private static bool IsKnownPreserveType(string? name)
    {
        return !string.IsNullOrEmpty(name) && name != "AgedRoe"
            && Enum.IsDefined(typeof(StardewValley.Object.PreserveType), name);
    }

    private static bool IsRoeFish(string? id)
    {
        // Sturgeon roe becomes caviar, which has a separate, fixed item ID.
        return id is not null && id != "698" && (id == "Goby" || IsKnownNumericParent(id))
            && Game1.objectData.TryGetValue(id, out var fish) && fish.Category == -4
            && fish.ContextTags?.Contains("fish_has_roe") == true;
    }

    internal static bool IsValidDiscoveredIdentity(string itemId, string key, string parentId)
    {
        if (string.IsNullOrEmpty(parentId) || !parentId.StartsWith("(O)", StringComparison.Ordinal)
            || string.IsNullOrEmpty(key) || !key.StartsWith("Artisan:", StringComparison.Ordinal))
            return false;

        string id = parentId[3..];
        if (itemId == AgedRoeId)
            return key == $"Artisan:AgedRoe:{parentId}" && IsRoeFish(id);

        string[] parts = key.Split(':');
        return parts.Length == 3 && parts[2] == parentId && IsKnownPreserveType(parts[1])
            && IsKnownNumericParent(id);
    }

    internal static StardewValley.Object? CreateAgedRoe(string key, string parentId)
    {
        if (!IsValidDiscoveredIdentity(AgedRoeId, key, parentId))
            return null;

        var fish = ItemRegistry.Create<StardewValley.Object>(parentId);
        return ItemRegistry.GetObjectTypeDefinition().CreateFlavoredAgedRoe(fish);
    }

    public static ArtisanIdentity CreateFallbackIdentity(string itemId)
    {
        return new ArtisanIdentity(
            MarketCommodityKey: itemId ?? string.Empty,
            ParentItemId: string.Empty
        );
    }

    private string? TryReadPreserveType(Item item)
    {
        object? value = TryReadMemberValue(item, "preserve");
        string? text = Normalize(value?.ToString());

        if (!string.IsNullOrWhiteSpace(text))
            return text;

        return this.TryInferPreserveTypeFromContextTags(item);
    }

    private int? TryReadPreservedParentSheetIndex(Item item)
    {
        object? value = TryReadMemberValue(item, "preservedParentSheetIndex");
        return TryConvertToInt(value);
    }

    private int? TryReadPreservedParentSheetIndexFromContextTags(Item item)
    {
        foreach (string tag in SafeGetContextTags(item))
        {
            const string prefix = "preserve_sheet_index_";

            if (!tag.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                continue;

            if (int.TryParse(tag[prefix.Length..], out int parsed))
                return parsed;
        }

        return null;
    }

    private string? TryInferPreserveTypeFromContextTags(Item item)
    {
        HashSet<string> tags = new(
            SafeGetContextTags(item),
            StringComparer.OrdinalIgnoreCase
        );

        if (tags.Contains("item_wine") || tags.Contains("wine_item"))
            return "Wine";

        if (tags.Contains("item_jelly") || tags.Contains("jelly_item"))
            return "Jelly";

        if (tags.Contains("item_pickles") || tags.Contains("pickle_item"))
            return "Pickle";

        if (tags.Contains("item_honey") || tags.Contains("honey_item"))
            return "Honey";

        if (tags.Contains("item_aged_roe"))
            return "AgedRoe";

        if (tags.Contains("item_smoked"))
            return "SmokedFish";

        if (tags.Contains("item_dried"))
        {
            if (string.Equals(item.QualifiedItemId, "(O)DriedMushrooms", StringComparison.OrdinalIgnoreCase))
                return "DriedMushroom";

            return "DriedFruit";
        }

        return null;
    }

    private static IEnumerable<string> SafeGetContextTags(Item item)
    {
        try
        {
            return item.GetContextTags();
        }
        catch
        {
            return Array.Empty<string>();
        }
    }

    private static object? TryReadMemberValue(Item item, string memberName)
    {
        Type? type = item.GetType();

        while (type is not null)
        {
            FieldInfo? field = type.GetField(
                memberName,
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic
            );

            if (field is not null)
                return field.GetValue(item);

            PropertyInfo? property = type.GetProperty(
                memberName,
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic
            );

            if (property is not null && property.GetIndexParameters().Length == 0)
            {
                try
                {
                    return property.GetValue(item);
                }
                catch
                {
                    return null;
                }
            }

            type = type.BaseType;
        }

        return null;
    }

    private static int? TryConvertToInt(object? value)
    {
        if (value is null)
            return null;

        if (value is int intValue)
            return intValue;

        if (value is long longValue)
            return longValue > int.MaxValue || longValue < int.MinValue
                ? null
                : (int)longValue;

        string? text = Normalize(value.ToString());

        if (int.TryParse(text, out int parsed))
            return parsed;

        return null;
    }

    private static string? Normalize(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return null;

        string trimmed = text.Trim();

        if (string.Equals(trimmed, "null", StringComparison.OrdinalIgnoreCase))
            return null;

        if (string.Equals(trimmed, "-1", StringComparison.OrdinalIgnoreCase))
            return trimmed;

        return trimmed;
    }
}

public readonly record struct ArtisanIdentity(
    string MarketCommodityKey,
    string ParentItemId
);
