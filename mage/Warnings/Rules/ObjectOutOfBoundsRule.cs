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
        return Error(ctx, $"{RoomObjectError.GetObjectName(obj)} lies (partially) outside of the room");
    }
}
