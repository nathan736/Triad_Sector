// SPDX-FileCopyrightText: 2026 Triad Sector
//
// SPDX-License-Identifier: AGPL-3.0-or-later

using System.Linq;
using Content.Shared._Triad.ShipSize;
using NUnit.Framework;

namespace Content.Tests.Shared._Triad.ShipSize;

[Parallelizable]
[TestFixture]
[TestOf(typeof(ShipSizeSystem))]
public sealed class ShipSizeSystemTest
{
    [Parallelizable]
    [Test]
    [TestCase(0, ExpectedResult = ShipSizeClass.Cutter)]
    [TestCase(1, ExpectedResult = ShipSizeClass.Cutter)]
    [TestCase(192, ExpectedResult = ShipSizeClass.Cutter)]
    [TestCase(193, ExpectedResult = ShipSizeClass.Corvette)]
    [TestCase(384, ExpectedResult = ShipSizeClass.Corvette)]
    [TestCase(385, ExpectedResult = ShipSizeClass.Frigate)]
    [TestCase(768, ExpectedResult = ShipSizeClass.Frigate)]
    [TestCase(769, ExpectedResult = ShipSizeClass.Cruiser)]
    [TestCase(1536, ExpectedResult = ShipSizeClass.Cruiser)]
    [TestCase(1537, ExpectedResult = ShipSizeClass.Capital)]
    [TestCase(3072, ExpectedResult = ShipSizeClass.Capital)]
    [TestCase(3073, ExpectedResult = ShipSizeClass.Supercapital)]
    [TestCase(6144, ExpectedResult = ShipSizeClass.Supercapital)]
    [TestCase(6145, ExpectedResult = ShipSizeClass.Titan)]
    public ShipSizeClass TestClassFromTileCount(int tiles)
    {
        return ShipSizeSystem.ClassFromTileCount(tiles, 192);
    }

    [Test]
    public void CutterBoundaryScalesEveryClassBand()
    {
        var bands = ShipSizeSystem.ClassMaxTiles(256);

        Assert.That(bands.Select(b => b.MaxTiles), Is.EqualTo(new[] { 256, 512, 1024, 2048, 4096, 8192 }));
    }
}
