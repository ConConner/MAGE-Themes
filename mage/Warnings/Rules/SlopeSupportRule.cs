using System;
using System.Collections.Generic;
using System.Text;

namespace mage.Warnings.Rules;

public class SlopeSupportRule : IClipdataRule
{
    public string Name => "Slope lacking support";
    public string Description => "A slope must have supporting solid blocks or other slopes at the beginning and end of the slope.";
    public int NeighborhoodRadius => 1;

    public bool MfExclusive { get; } = false;
    public bool ZmExclusive { get; } = false;

    private bool isValidSupport(Block b) => b.IsSolid() || b.IsSlope();

    public ClipdataError? Check(TileContext ctx)
    {
        var self = ctx.Get(0, 0);
        if (!self.IsSlope()) return null;

        bool leftFacing = self.IsLeftFacingSlope();

        // where the supports at both ends of the slope have to be
        (int dx, int dy) left = (-1, leftFacing ? 0 : 1);
        (int dx, int dy) right = (1, leftFacing ? 1 : 0);

        // slight slopes are two tiles wide; each half only needs support at its outer end
        bool needsLeft = !self.IsSlightSlope() || self.CLP == 0x13 || self.CLP == 0x15;
        bool needsRight = !self.IsSlightSlope() || self.CLP == 0x14 || self.CLP == 0x16;

        var missing = new List<(int dx, int dy)>();
        if (needsLeft && !isValidSupport(ctx.Get(left.dx, left.dy))) missing.Add(left);
        if (needsRight && !isValidSupport(ctx.Get(right.dx, right.dy))) missing.Add(right);
        if (missing.Count == 0) return null;

        var fixes = new List<FixStrategy?>();
        foreach (var (dx, dy) in missing)
            fixes.Add(ClipdataFixes.PlaceSolid(ctx, dx, dy,
                $"Place a solid block {ClipdataFixes.Where(dx, dy)} the slope"));
        fixes.Add(ClipdataFixes.RemoveSlope(ctx));

        return new ClipdataError(ctx.X, ctx.Y, this, Description)
        {
            Fixes = ClipdataFixes.List(fixes.ToArray())
        };
    }
}
