using Il2Cpp;
using Starlight.Prism.Creators;
using Starlight.Prism.Data.Native;
using Starlight.Utils;

namespace MoreTeleporters;

internal sealed class Teleporter
{
    internal required string Name { get; init; }
    internal required int Price { get; init; }
    internal required string Icon { get; init; }
    internal required string Shadow { get; init; }
    internal required string Body { get; init; }
    internal required string Trim { get; init; }
    internal TeleporterBase Base { get; init; } = TeleporterBase.Amber;
    internal Dictionary<string, int> Recipe { get; } = new();
}

/// <summary>
/// A vanilla teleporter used as a template for new ones
/// </summary>
/// <param name="Name"> The gadget copied </param>
/// <param name="IconAccent"> The color on its icon that each teleporter's Icon color replaces </param>
/// <param name="PaletteRows"> The rows of its telepad palette that carry its color </param>
internal sealed record TeleporterBase(string Name, Color IconAccent, int[] PaletteRows)
{
    internal static readonly TeleporterBase Amber = new("TeleporterAmber", new Color(0.871f, 0.478f, 0.086f), new[] { 0 });

    internal static readonly TeleporterBase Gold = new("TeleporterGold", new Color(0.914f, 0.549f, 0.020f), new[] { 0, 1, 3 });
}

internal static class Teleporters
{
    private const int CraftNewbucks = 6000;
    
    private const float AccentHueRange = 0.08f;

    private const int MaxRecipeItems = 5;


    private static readonly Teleporter[] All =
    {
        new()
        {
            Name   = "Maroon",
            Price  = 6000,
            Icon   = "8C1A2B",
            Shadow = "400A1A",
            Body   = "801729",
            Trim   = "4D1A14",
            Recipe =
            {
                ["BattyPlort"]      = 30,
                ["WildHoneyCraft"]  = 20,
                ["JellystoneCraft"] = 10,
                ["AquaGlassCraft"]  = 10,
                ["SunSapCraft"]     = 1
            }
        },
        new()
        {
            Name   = "Sapphire",
            Price  = 6000,
            Icon   = "130F96",
            Shadow = "080640",
            Body   = "130F96",
            Trim   = "0B0A38",
            Recipe =
            {
                ["RockPlort"]        = 40,
                ["CrystalPlort"]     = 30,
                ["SlimeFossilCraft"] = 15,
                ["AquaGlassCraft"]   = 10,
                ["RoyalJellyCraft"]  = 3
            }
        },
        new()
        {
            Name   = "White",
            Price  = 6000,
            Icon   = "D2D8E2",
            Shadow = "9EA8BD",
            Body   = "F0F0F2",
            Trim   = "8C99B3",
            Recipe =
            {
                ["FirePlort"]           = 30,
                ["MagmaCombCraft"]      = 20,
                ["SilkySandCraft"]      = 10,
                ["PrimordyOilCraft"]    = 10,
                ["StrangeDiamondCraft"] = 1
            }
        },
        new()
        {
            Name   = "Yolky",
            Price  = 6000,
            Icon   = "FFAE3B",
            Shadow = "8A4A0A",
            Body   = "FFAE3B",
            Trim   = "5C330F",
            Recipe =
            {
                ["YolkyPlort"]          = 30,
                ["MagmaCombCraft"]      = 20,
                ["HyperPlort"]          = 20,
                ["JellystoneCraft"]     = 10,
                ["StrangeDiamondCraft"] = 1
            }
        },
        new()
        {
            Name   = "Silver",
            Price  = 6000,
            Base   = TeleporterBase.Gold,
            Icon   = "A7B0BF",
            Shadow = "232836",
            Body   = "363D44",
            Trim   = "ADB4BF",
            Recipe =
            {
                ["PinkPlort"]           = 30,
                ["TinPetalCraft"]       = 20,
                ["GoldPlort"]           = 10,
                ["StrangeDiamondCraft"] = 10,
                ["SloomberPlort"]       = 10
            }
        },
        new()
        {
            Name   = "Purpur",
            Price  = 6000,
            Icon   = "8F1D70",
            Shadow = "3D0A2E",
            Body   = "8F1D70",
            Trim   = "380F2C",
            Recipe =
            {
                ["BattyPlort"]            = 30,
                ["RoyalJellyCraft"]       = 10,
                ["DeepBrineCraft"]        = 10,
                ["BuzzWaxCraft"]          = 10,
                ["PerfectSnowflakeCraft"] = 10
            }
        },
        new()
        {
            Name   = "Mint",
            Price  = 6000,
            Icon   = "8CFF94",
            Shadow = "1A6B33",
            Body   = "8CFF94",
            Trim   = "14402A",
            Recipe =
            {
                ["HoneyPlort"]     = 30,
                ["AquaGlassCraft"] = 20,
                ["DeepBrineCraft"] = 20,
                ["AnglerPlort"]    = 10,
                ["SunSapCraft"]    = 1
            }
        }
    };

    internal static void Create()
    {
        var amber = Find(TeleporterBase.Amber);
        if (amber == null) return;

        var items = UnityEUtil.GetAll<IdentifiableType>()
            .Where(type => type != null)
            .GroupBy(type => type.name)
            .ToDictionary(group => group.Key, group => group.First());

        foreach (var teleporter in All)
        {
            var template = teleporter.Base == TeleporterBase.Amber ? amber : Find(teleporter.Base);

            if (template != null)
                Create(teleporter, template, amber, items);
        }
    }

    private static GadgetDefinition? Find(TeleporterBase teleporterBase)
    {
        var gadget = NativeGadgets.Find(teleporterBase.Name);

        if (gadget == null)
            Main.Log.Error($"Couldn't find the '{teleporterBase.Name}' gadget to copy");

        return gadget;
    }

    private static void Create(Teleporter teleporter, GadgetDefinition template, GadgetDefinition amber, Dictionary<string, IdentifiableType> items)
    {
        var id = teleporter.Name.ToLowerInvariant();

        var created = PrismGadgetCreatorV02.Create(new GadgetRequest
        {
            Name           = teleporter.Name + "Teleporter",
            DisplayName    = LanguageEUtil.AddTranslationFromStarlight($"moreteleporters.{id}.name", $"m.moreteleporters.{id}"),
            Template       = template,
            Color          = Hex(teleporter.Icon),
            ArtShift       = new ColorShift(teleporter.Base.IconAccent, Hex(teleporter.Icon)) { HueRange = AccentHueRange, MatchTone = true },
            MaterialColors = Palette(teleporter),
            Cost           = new GadgetCost { Newbucks = CraftNewbucks, Items = Recipe(teleporter, items) },
            BlueprintCost  = teleporter.Price,
            CountLimit     = amber.CountLimit,
            BuyCountLimit  = amber.BuyCountLimit,
            Pedia          = new PediaInfo { Description = amber._localizedDescription }
        });

        if (created == null)
        {
            Main.Log.Error($"Couldn't create the {teleporter.Name} teleporter");
            return;
        }

        PrismShopCreatorV02.Create(new ShopRequest
        {
            Item     = created.Definition,
            Template = amber,
            Price    = teleporter.Price
        });
    }

    private static Dictionary<string, Color> Palette(Teleporter teleporter)
    {
        var palette = new Dictionary<string, Color>();

        foreach (var row in teleporter.Base.PaletteRows)
        {
            palette[$"_Color{row}0"] = Hex(teleporter.Shadow);
            palette[$"_Color{row}1"] = Hex(teleporter.Body);
            palette[$"_Color{row}2"] = Hex(teleporter.Trim);
        }

        return palette;
    }

    private static (IdentifiableType Item, int Amount)[] Recipe(Teleporter teleporter, Dictionary<string, IdentifiableType> items)
    {
        var recipe = new List<(IdentifiableType, int)>();

        foreach (var (name, amount) in teleporter.Recipe)
        {
            if (items.TryGetValue(name, out var item))
                recipe.Add((item, amount));
            else
                Main.Log.Warning($"The {teleporter.Name} teleporter's recipe needs '{name}', which doesn't exist");
        }

        if (recipe.Count > MaxRecipeItems)
            Main.Log.Error($"The {teleporter.Name} teleporter's recipe has {recipe.Count} items, but the fabricator only fits {MaxRecipeItems}");

        return recipe.ToArray();
    }

    private static Color Hex(string hex)
    {
        var value = Convert.ToUInt32(hex, 16);

        return new Color32((byte)(value >> 16), (byte)(value >> 8), (byte)value, byte.MaxValue);
    }
}