namespace mage.Warnings;

public class RoomObjectError : RuleError
{
    /// <summary>The object at the time it was validated.</summary>
    public RoomObject Object { get; }

    /// <summary>Index of the object within its own list (door, scroll or enemy list).</summary>
    public int Index { get; }

    public string ObjectName => GetObjectName(Object);

    /// <summary>User-facing name of an object's type ("Door", "Scroll", "Sprite").</summary>
    public static string GetObjectName(RoomObject obj) => obj switch
    {
        Door => "Door",
        Scroll => "Scroll",
        Enemy => "Sprite",
        _ => "Object",
    };

    public override string PositionText => $"{ObjectName} {Hex.ToString(Index)}";

    public RoomObjectError(RoomObject obj, int index, IRoomObjectRule rule, string message)
        : base(obj.TileBounds, rule, message)
    {
        Object = obj;
        Index = index;
    }
}
