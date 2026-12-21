using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace mage.Warnings;

/// <summary>
/// Building blocks for fixes of clipdata rules. Offsets are relative to the checked tile.
/// </summary>
public static class ClipdataFixes
{
    public const ushort Air = 0x00;
    public const ushort Solid = 0x10;

    /// <summary>Collects the fixes that apply, skipping the nulls (fixes outside the room).</summary>
    public static List<FixStrategy> List(params FixStrategy?[] fixes) => fixes.OfType<FixStrategy>().ToList();

    /// <summary>
    /// Sets the clipdata of the tile at the given offset, or returns null if it's outside the room.
    /// </summary>
    public static FixStrategy? SetTile(TileContext ctx, int dx, int dy, ushort clipdata, string description, string actionText)
    {
        if (!ctx.InBounds(dx, dy)) return null;
        return FixStrategy.SetClipdata(description, ctx.X + dx, ctx.Y + dy, clipdata, actionText);
    }

    /// <summary>Replaces the tile at the given offset with air.</summary>
    public static FixStrategy? RemoveTile(TileContext ctx, int dx, int dy, string description, string actionText)
        => SetTile(ctx, dx, dy, Air, description, actionText);

    /// <summary>Places a solid block at the given offset.</summary>
    public static FixStrategy? PlaceSolid(TileContext ctx, int dx, int dy, string description)
        => SetTile(ctx, dx, dy, Solid, description, "Place solid block");

    /// <summary>
    /// Replaces the checked slope with air. For a slight slope the matching other half is
    /// removed too, so the fix doesn't leave an unfinished slope behind.
    /// </summary>
    public static FixStrategy RemoveSlope(TileContext ctx)
    {
        var self = ctx.Get(0, 0);
        Rectangle area = new(ctx.X, ctx.Y, 1, 1);

        (int dx, ushort clp)? partner = self.CLP switch
        {
            0x13 => (1, 0x14),
            0x14 => (-1, 0x13),
            0x15 => (1, 0x16),
            0x16 => (-1, 0x15),
            _ => null,
        };
        if (partner is var (pdx, pclp) && ctx.Get(pdx, 0).CLP == pclp)
            area = new Rectangle(ctx.X + System.Math.Min(pdx, 0), ctx.Y, 2, 1);

        return FixStrategy.SetClipdata("Remove the slope", area, Air, "Remove slope");
    }

    /// <summary>
    /// Describes a neighbor's position for use in "the block {where} the slope".
    /// </summary>
    public static string Where(int dx, int dy) => (dx, dy) switch
    {
        (0, < 0) => "above",
        (0, > 0) => "below",
        (< 0, 0) => "left of",
        (> 0, 0) => "right of",
        (< 0, < 0) => "above and left of",
        (> 0, < 0) => "above and right of",
        (< 0, > 0) => "below and left of",
        (> 0, > 0) => "below and right of",
        _ => "at",
    };
}
