using Content.Shared._NF.Shipyard.Prototypes;
using Content.Shared._Triad.ShipSize;
using Robust.Shared.Prototypes;

namespace Content.Shared._Triad.Drydock;

/// <summary>
/// The berth half of a vessel's shipyard price, read the same way on both sides so the listing's
/// total and the purchase's charge come from one lookup.
/// </summary>
public static class DrydockVesselBerths
{
    /// <summary>
    /// Most a Titan berth can cost after scaling. Smaller classes cap at the same multiple of their
    /// base price, so the ladder keeps its order and upgrades still cost the difference.
    /// </summary>
    public const int TitanPriceCap = 50_000_000;

    /// <summary>The vessel's berth class from the table, false when it has no row.</summary>
    public static bool TryGetClass(IPrototypeManager prototypes, ProtoId<VesselPrototype> vesselId, out ShipSizeClass sizeClass)
    {
        if (prototypes.TryIndex(vesselId, out var vessel))
        {
            sizeClass = vessel.Category;
            return true;
        }

        sizeClass = default;
        return false;
    }

    /// <summary>The price of a berth of a class, from the <c>drydockBerthClass</c> ladder. Zero when the ladder has no entry.</summary>
    public static int BerthPrice(IPrototypeManager prototypes, ShipSizeClass sizeClass)
    {
        return prototypes.TryIndex<DrydockBerthClassPrototype>(sizeClass.ToString(), out var proto) ? proto.Price : 0;
    }

    /// <summary>
    /// Price steps a character's berths add up to: Cutter 1, Corvette 2, and so on up the ladder.
    /// An upgrade therefore raises later prices just as buying the larger berth would.
    /// </summary>
    public static int OwnedSteps(IEnumerable<string> ownedClasses)
    {
        var steps = 0;
        foreach (var text in ownedClasses)
        {
            if (ShipSizeRules.TryParseClass(text, out var owned))
                steps += (int) owned + 1;
        }

        return steps;
    }

    /// <summary>
    /// The berth price after applying compound scaling for the price steps already owned.
    /// </summary>
    public static int ScaledBerthPrice(IPrototypeManager prototypes, ShipSizeClass sizeClass, int ownedSteps, float perStep)
    {
        var basePrice = BerthPrice(prototypes, sizeClass);
        if (basePrice <= 0)
            return 0;

        if (perStep <= 1f)
            return basePrice;

        var scaled = Math.Ceiling(basePrice * Math.Pow(perStep, Math.Max(0, ownedSteps)));
        var titanBase = BerthPrice(prototypes, ShipSizeClass.Titan);
        var cap = titanBase > 0 ? Math.Floor((double) TitanPriceCap * basePrice / titanBase) : int.MaxValue;
        return (int) Math.Min(scaled, Math.Clamp(cap, basePrice, int.MaxValue));
    }

    /// <summary>The berth price for a vessel from its table row, false when the vessel has no row.</summary>
    public static bool TryGetBerthPrice(IPrototypeManager prototypes, ProtoId<VesselPrototype> vesselId, out int price)
    {
        if (TryGetClass(prototypes, vesselId, out var sizeClass))
        {
            price = BerthPrice(prototypes, sizeClass);
            return true;
        }

        price = 0;
        return false;
    }
}
