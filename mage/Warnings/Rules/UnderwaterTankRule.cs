using System;
using System.Collections.Generic;
using System.Text;

namespace mage.Warnings.Rules;

public class UnderwaterTankRule : IClipdataRule
{
    public string Name => "Underwater Tank above water";
    public string Description => "Underwarter Tanks should only be placed inside water.";
    public int NeighborhoodRadius => 1;

    public bool MfExclusive { get; } = false;
    public bool ZmExclusive { get; } = false;

    public ClipdataError? Check(TileContext ctx)
    {
        var self = ctx.Get(0, 0);
        if (!self.IsUnderwaterTank()) return null;

        var left = ctx.Get(-1, 0);
        var right = ctx.Get(1, 0);
        var top = ctx.Get(0, -1);
        var bottom = ctx.Get(0, 1);

        if (!left.IsWater() && !right.IsWater() && !top.IsWater() && !bottom.IsWater())
            return new(ctx.X, ctx.Y, this, Description)
            {
                Fixes = ClipdataFixes.List(
                    self.RegularVariant() is ushort regular
                        ? ClipdataFixes.SetTile(ctx, 0, 0, regular, "Replace with the matching regular tank", "Replace tank")
                        : null,
                    ClipdataFixes.RemoveTile(ctx, 0, 0, "Remove the tank", "Remove tank"))
            };

        return null;
    }
}
