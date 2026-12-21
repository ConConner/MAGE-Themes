using mage.Actions.RoomEditor;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace mage.Warnings.Rules;

public class CeilingSlopeRule : IClipdataRule
{
    public string Name => "Ceiling slope used";
    public string Description => "Ceiling slopes are unused clipdata and should be replaced with air.";
    public int NeighborhoodRadius => 0;

    public bool MfExclusive { get; } = false;
    public bool ZmExclusive { get; } = false;

    public ClipdataError? Check(TileContext ctx)
    {
        var self = ctx.Get(0, 0);
        if (!self.IsCeilingSlope()) return null;
        return new ClipdataError(ctx.X, ctx.Y, this, Description)
        {
            Fixes = GenerateFixes(ctx.X, ctx.Y)
        };
    }

    private List<FixStrategy> GenerateFixes(int x, int y)
    {
        return [new FixStrategy(
            "Replace with Air",
            room => new EditBlocks(room.backgrounds, new Block[1,1], new Point(x,y), -1, 0x00, false, "Replace ceiling slope with air")
        )];
    }
}
