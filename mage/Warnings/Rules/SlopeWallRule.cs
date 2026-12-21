using System;
using System.Collections.Generic;
using System.Text;

namespace mage.Warnings.Rules;

public class SlopeWallRule : IClipdataRule
{
    public string Name => "Slope leads into wall";
    public string Description => "A slope must not lead directly into a wall.";
    public int NeighborhoodRadius => 1;

    public bool MfExclusive { get; } = false;
    public bool ZmExclusive { get; } = false;

    public ClipdataError? Check(TileContext ctx)
    {
        var self = ctx.Get(0, 0);
        if (!self.IsSlope()) return null;

        bool leftFacing = self.IsLeftFacingSlope();
        (int dx, int dy)[] wallPositions =
        [
            (-1, leftFacing ? -1 : 0),
            (1, leftFacing ? 0 : -1),
        ];

        var fixes = new List<FixStrategy?>();
        foreach (var (dx, dy) in wallPositions)
        {
            if (!ctx.Get(dx, dy).IsSolid()) continue;
            fixes.Add(ClipdataFixes.RemoveTile(ctx, dx, dy,
                $"Replace the wall {ClipdataFixes.Where(dx, dy)} the slope with air", "Remove wall"));
        }
        if (fixes.Count == 0) return null;

        fixes.Add(ClipdataFixes.RemoveSlope(ctx));
        return new ClipdataError(ctx.X, ctx.Y, this, Description)
        {
            Fixes = ClipdataFixes.List(fixes.ToArray())
        };
    }
}
