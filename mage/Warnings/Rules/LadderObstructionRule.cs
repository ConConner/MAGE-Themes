using System;
using System.Collections.Generic;
using System.Text;

namespace mage.Warnings.Rules;

public class LadderObstructionRule : IClipdataRule
{
    public string Name => "Ladder obstructed";
    public string Description => "A ladder must not be blocked on its attachable side";
    public int NeighborhoodRadius => 1;

    public bool MfExclusive { get; } = true;
    public bool ZmExclusive { get; } = false;

    public ClipdataError? Check(TileContext ctx)
    {
        var self = ctx.Get(0, 0);

        // offset of the tile on the ladder's attachable side, and how to name that side
        (int dx, int dy, string side)? attachable =
            self.IsCeilingLadder() ? (0, 1, "below") :
            self.IsRightWallLadder() ? (-1, 0, "left of") :
            self.IsLeftWallLadder() ? (1, 0, "right of") :
            null;
        if (attachable is not var (dx, dy, side)) return null;

        // ctx.Get returns air outside the room, so a solid neighbor is always inside it
        if (!ctx.Get(dx, dy).IsSolid()) return null;

        return new ClipdataError(ctx.X, ctx.Y, this, $"The block {side} this ladder is solid")
        {
            Fixes = GenerateFixes(ctx.X, ctx.Y, ctx.X + dx, ctx.Y + dy, side)
        };
    }

    private static List<FixStrategy> GenerateFixes(int x, int y, int blockX, int blockY, string side) =>
    [
        FixStrategy.SetClipdata($"Replace the block {side} the ladder with air",
            blockX, blockY, 0x00, "Remove ladder obstruction"),
        FixStrategy.SetClipdata("Remove the ladder",
            x, y, 0x00, "Remove ladder"),
    ];
}
