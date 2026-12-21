namespace mage.Warnings;

public readonly struct RoomObjectContext
{
    /// <summary>The object being checked.</summary>
    public RoomObject Object { get; init; }

    /// <summary>Index of the object within its own list (door, scroll or enemy list).</summary>
    public int Index { get; init; }

    public Room Room { get; init; }

    public Backgrounds Grid => Room.backgrounds;

    /// <summary>Block at an absolute tile position, or an empty block if out of bounds.</summary>
    public Block GetBlock(int x, int y)
    {
        Block? b = Grid.GetBlockClamped(x, y);
        return b ?? new();
    }
}
