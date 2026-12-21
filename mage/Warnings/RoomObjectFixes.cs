using mage.Actions.RoomEditor;

namespace mage.Warnings;

/// <summary>
/// Building blocks for fixes of room object rules.
/// </summary>
public static class RoomObjectFixes
{
    /// <summary>
    /// The object number the room object actions expect. Scrolls are addressed as
    /// index * 6 throughout the room editor (see ScrollList.FindScroll).
    /// </summary>
    private static int ObjectNumber(RoomObject obj, int index) => obj is Scroll ? index * 6 : index;

    /// <summary>
    /// The object as it is in the room now, or null if it's no longer at that index
    /// (the room changed between validation and applying the fix).
    /// </summary>
    private static RoomObject? Current(Room room, RoomObject obj, int index)
    {
        RoomObject? current = obj switch
        {
            Door => index < room.doorList.Count ? room.doorList[index] : null,
            Scroll => index < room.scrollList.Count ? room.scrollList[index] : null,
            Enemy => index < room.enemyList.Count ? room.enemyList[index] : null,
            _ => null,
        };
        return ReferenceEquals(current, obj) ? current : null;
    }

    private static string LowerName(RoomObject obj) => RoomObjectError.GetObjectName(obj).ToLowerInvariant();

    /// <summary>Removes the checked object from the room.</summary>
    public static FixStrategy Remove(RoomObjectContext ctx)
    {
        RoomObject obj = ctx.Object;
        int index = ctx.Index;
        return new FixStrategy($"Remove the {LowerName(obj)}", room =>
            Current(room, obj, index) is { } current
                ? new AddRemoveRoomObject(current, ObjectNumber(current, index))
                : null);
    }

    /// <summary>Replaces the checked object's values with <paramref name="newValue"/>.</summary>
    public static FixStrategy Edit(string description, RoomObjectContext ctx, RoomObject newValue)
    {
        RoomObject obj = ctx.Object;
        int index = ctx.Index;
        return new FixStrategy(description, room =>
            Current(room, obj, index) is { } current
                // EditRoomObject keeps the instance it gets for undo, so hand it a fresh copy
                ? new EditRoomObject(newValue.Copy(), ObjectNumber(current, index), false)
                : null);
    }
}
