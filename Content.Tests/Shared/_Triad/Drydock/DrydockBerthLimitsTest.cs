// SPDX-FileCopyrightText: 2027 Triad Sector
//
// SPDX-License-Identifier: AGPL-3.0-or-later

using System.Linq;
using Content.Shared._Triad.Drydock;
using Content.Shared._Triad.ShipSize;
using NUnit.Framework;

namespace Content.Tests.Shared._Triad.Drydock;

[TestFixture]
[Parallelizable]
[TestOf(typeof(DrydockBerthLimits))]
public sealed class DrydockBerthLimitsTest
{
    [Test]
    public void ZeroTotalAndNoClassCapsAllowUnlimitedBerths()
    {
        var owned = Enumerable.Repeat(ShipSizeClass.Capital.ToString(), 32).ToArray();
        var caps = new DrydockBerthCaps(0, _ => null);

        Assert.That(DrydockBerthLimits.Check(caps, owned, ShipSizeClass.Capital), Is.EqualTo(DrydockBerthLimitHit.None));
    }
}
