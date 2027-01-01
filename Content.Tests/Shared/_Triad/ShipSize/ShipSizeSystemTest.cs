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
    [TestCase(96, ExpectedResult = ShipSizeClass.Cutter)]
    [TestCase(97, ExpectedResult = ShipSizeClass.Corvette)]
    [TestCase(192, ExpectedResult = ShipSizeClass.Corvette)]
    [TestCase(193, ExpectedResult = ShipSizeClass.Frigate)]
    [TestCase(384, ExpectedResult = ShipSizeClass.Frigate)]
    [TestCase(385, ExpectedResult = ShipSizeClass.Cruiser)]
    [TestCase(768, ExpectedResult = ShipSizeClass.Cruiser)]
    [TestCase(769, ExpectedResult = ShipSizeClass.Capital)]
    [TestCase(1536, ExpectedResult = ShipSizeClass.Capital)]
    [TestCase(1537, ExpectedResult = ShipSizeClass.Supercapital)]
    [TestCase(3072, ExpectedResult = ShipSizeClass.Supercapital)]
    [TestCase(3073, ExpectedResult = ShipSizeClass.Titan)]
    [TestCase(4000, ExpectedResult = ShipSizeClass.Titan)]
    public ShipSizeClass TestClassFromTileCount(int tiles)
    {
        return ShipSizeSystem.ClassFromTileCount(tiles, 96);
    }

    [Test]
    public void CutterBoundaryScalesEveryClassBand()
    {
        var bands = ShipSizeSystem.ClassMaxTiles(256);

        Assert.That(bands.Select(b => b.MaxTiles), Is.EqualTo(new[] { 256, 512, 1024, 2048, 4096, 8192 }));
    }
}
