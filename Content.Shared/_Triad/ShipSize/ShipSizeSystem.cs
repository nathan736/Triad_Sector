// SPDX-FileCopyrightText: 2026 Triad Sector
//
// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Shared._Triad.CCVar;
using Robust.Shared.Configuration;
using Robust.Shared.Map.Components;

namespace Content.Shared._Triad.ShipSize;

/// <summary>
/// Classifies ship hulls into a <see cref="ShipSizeClass"/> based on their built (non-empty) tile count.
/// </summary>
public sealed partial class ShipSizeSystem : EntitySystem
{
    [Dependency] private SharedMapSystem _map = default!;
    [Dependency] private IConfigurationManager _cfg = default!;

    /// <summary>
    /// Returns class boundaries scaled from the configured cutter size. The original size ladder
    /// doubles at each class, keeping every band distinct when server operators raise its size.
    /// </summary>
    public static IReadOnlyList<(ShipSizeClass Class, int MaxTiles)> ClassMaxTiles(int cutterMaxTiles)
    {
        var cutter = Math.Max(1, cutterMaxTiles);
        return new[]
        {
            (ShipSizeClass.Cutter, Scale(cutter, 0)),
            (ShipSizeClass.Corvette, Scale(cutter, 1)),
            (ShipSizeClass.Frigate, Scale(cutter, 2)),
            (ShipSizeClass.Cruiser, Scale(cutter, 3)),
            (ShipSizeClass.Capital, Scale(cutter, 4)),
            (ShipSizeClass.Supercapital, Scale(cutter, 5)),
        };
    }

    private static int Scale(int tiles, int power)
    {
        return (int) Math.Min((long) tiles * (1L << power), int.MaxValue);
    }

    /// <summary>
    /// Maps a built tile count to its <see cref="ShipSizeClass"/> using the configured cutter size.
    /// Breakpoints are inclusive on the upper bound; 0 tiles maps to <see cref="ShipSizeClass.Cutter"/>.
    /// </summary>
    public ShipSizeClass GetClassFromTileCount(int tiles)
    {
        return ClassFromTileCount(tiles, _cfg.GetCVar(TriadCCVars.DrydockCutterMaxTiles));
    }

    /// <summary>Pure classification helper for a caller-supplied cutter boundary.</summary>
    public static ShipSizeClass ClassFromTileCount(int tiles, int cutterMaxTiles)
    {
        foreach (var (sizeClass, maxTiles) in ClassMaxTiles(cutterMaxTiles))
        {
            if (tiles <= maxTiles)
                return sizeClass;
        }

        return ShipSizeClass.Titan;
    }

    /// <summary>
    /// Counts the built (non-empty) tiles on a grid.
    /// </summary>
    public int GetBuiltTileCount(Entity<MapGridComponent> grid)
    {
        return _map.GetFilledTileCount(grid);
    }

    /// <summary>
    /// Determines the <see cref="ShipSizeClass"/> of a grid from its built tile count.
    /// </summary>
    public ShipSizeClass GetSizeClass(Entity<MapGridComponent> grid)
    {
        return GetClassFromTileCount(GetBuiltTileCount(grid));
    }
}
