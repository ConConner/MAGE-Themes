using System;
using System.Collections.Generic;
using System.Text;

namespace mage.Warnings.Rules;

public class SlopeUnfinishedRule : IClipdataRule
{
    public string Name => "Unfinished slope";
    public string Description => "A slight slope must have both the lower and upper part.";
    public int NeighborhoodRadius => 1;

    public bool MfExclusive { get; } = false;
    public bool ZmExclusive { get; } = false;

    public ClipdataError? Check(TileContext ctx)
    {
        var self = ctx.Get(0, 0);
        if (!self.IsSlightSlope()) return null;

        // where the other half of the slight slope has to be, which clipdata it needs and which part it is
        (int dx, ushort clp, string part) other = self.CLP switch
        {
            0x13 => (1, (ushort)0x14, "upper"),
            0x14 => (-1, (ushort)0x13, "lower"),
            0x15 => (1, (ushort)0x16, "lower"),
            _ => (-1, (ushort)0x15, "upper"), // 0x16
        };
        if (ctx.Get(other.dx, 0).CLP == other.clp) return null;

        return new ClipdataError(ctx.X, ctx.Y, this, Description)
        {
            Fixes = ClipdataFixes.List(
                ClipdataFixes.SetTile(ctx, other.dx, 0, other.clp,
                    $"Add the missing {other.part} part {ClipdataFixes.Where(other.dx, 0)} the slope", "Finish slope"),
                ClipdataFixes.RemoveSlope(ctx))
        };
    }
}
