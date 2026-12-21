using System;
using System.Collections.Generic;
using System.Drawing;

namespace mage.Warnings.Rules;

public class ObjectOutOfBoundsRule : RoomObjectRule<RoomObject>
{
    public override string Name => "Object out of bounds";
    public override string Description => "A door, scroll or sprite lies (partially) outside of the room";

    protected override RoomObjectError? Check(RoomObject obj, RoomObjectContext ctx)
    {
        Rectangle room = new(0, 0, ctx.Room.Width, ctx.Room.Height);
        if (room.Contains(obj.TileBounds)) return null;

        string name = RoomObjectError.GetObjectName(obj);
        var fixes = new List<FixStrategy>();

        Rectangle b = obj.TileBounds;
        if (b.Width > 0 && b.Height > 0)
        {
            // shrink only if the object is larger than the room, then push it inside
            int w = Math.Min(b.Width, room.Width);
            int h = Math.Min(b.Height, room.Height);
            Rectangle target = new(Math.Clamp(b.X, 0, room.Width - w), Math.Clamp(b.Y, 0, room.Height - h), w, h);

            bool resized = w != b.Width || h != b.Height;
            fixes.Add(RoomObjectFixes.Edit(
                resized ? $"Resize the {name.ToLowerInvariant()} to fit the room" : $"Move the {name.ToLowerInvariant()} back into the room",
                ctx, WithTileBounds(obj, target)));
        }
        fixes.Add(RoomObjectFixes.Remove(ctx));

        return new RoomObjectError(obj, ctx.Index, this, $"{name} lies (partially) outside of the room")
        {
            Fixes = fixes
        };
    }

    /// <summary>A copy of the object moved/resized to the given tile bounds.</summary>
    private static RoomObject WithTileBounds(RoomObject obj, Rectangle target)
    {
        RoomObject copy = obj.Copy();
        switch (copy)
        {
            case Door d:
                d.xStart = (byte)target.Left; d.xEnd = (byte)(target.Right - 1);
                d.yStart = (byte)target.Top; d.yEnd = (byte)(target.Bottom - 1);
                break;
            case Scroll s:
                int dx = target.X - s.xStart, dy = target.Y - s.yStart;
                s.xStart = (byte)target.Left; s.xEnd = (byte)(target.Right - 1);
                s.yStart = (byte)target.Top; s.yEnd = (byte)(target.Bottom - 1);
                // the breakable block and the extended bound are absolute positions; move them along
                if (s.xBreak != 0xFF) { s.xBreak = (byte)(s.xBreak + dx); s.yBreak = (byte)(s.yBreak + dy); }
                if (s.replace is 0 or 1) s.newBound = (byte)(s.newBound + dx);
                if (s.replace is 2 or 3) s.newBound = (byte)(s.newBound + dy);
                break;
            case Enemy e:
                e.xPos = (byte)target.X; e.yPos = (byte)target.Y;
                break;
        }
        return copy;
    }
}
