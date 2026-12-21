using System;
using System.Collections.Generic;
using System.Text;

namespace mage.Warnings.Rules;

public class SlopeConnectionRule : IClipdataRule
{
    public string Name => "Invalid slope connection";
    public string Description => "A slope may not connect into a misaligned slope.";
    public int NeighborhoodRadius => 1;

    public bool MfExclusive { get; } = false;
    public bool ZmExclusive { get; } = false;

    /// <summary>
    /// Slopes that may connect to each slope type on its left / right end.
    /// Null means that end isn't checked (the inner end of a slight slope half).
    /// </summary>
    private static readonly Dictionary<ushort, (ushort[]? left, ushort[]? right)> validConnections = new()
    {
        { 0x11, ([0x11, 0x14], [0x11, 0x13]) },
        { 0x12, ([0x12, 0x16], [0x12, 0x15]) },
        { 0x13, ([0x11, 0x14], null) },
        { 0x14, (null, [0x11, 0x13]) },
        { 0x15, ([0x12, 0x16], null) },
        { 0x16, (null, [0x12, 0x15]) },
    };

    public ClipdataError? Check(TileContext ctx)
    {
        var self = ctx.Get(0, 0);
        if (!self.IsSlope()) return null;

        bool leftFacing = self.IsLeftFacingSlope();
        var (validLeft, validRight) = validConnections[self.CLP];

        // the slope continues diagonally in both directions
        (int dx, int dy, ushort[]? valid)[] ends =
        [
            (-1, leftFacing ? -1 : 1, validLeft),
            (1, leftFacing ? 1 : -1, validRight),
        ];

        var fixes = new List<FixStrategy?>();
        foreach (var (dx, dy, valid) in ends)
        {
            if (valid is null) continue;
            var neighbor = ctx.Get(dx, dy);
            if (!neighbor.IsSlope() || Array.IndexOf(valid, neighbor.CLP) >= 0) continue;

            fixes.Add(ClipdataFixes.RemoveTile(ctx, dx, dy,
                $"Remove the misaligned slope {ClipdataFixes.Where(dx, dy)} this slope", "Remove slope"));
        }
        if (fixes.Count == 0) return null;

        fixes.Add(ClipdataFixes.RemoveSlope(ctx));
        return new ClipdataError(ctx.X, ctx.Y, this, Description)
        {
            Fixes = ClipdataFixes.List(fixes.ToArray())
        };
    }
}
