using System;
using System.Collections.Generic;
using System.Text;

namespace mage.Warnings;

public readonly struct TileContext
{
    public int X { get; init; }
    public int Y { get; init; }
    public Backgrounds Grid { get; init; }

    public Block Get(int dx, int dy)
    {
        Block? b = Grid.GetBlockClamped(X + dx, Y + dy);
        return b ?? new();
    }

    /// <summary>Whether the tile at the given offset lies inside the room.</summary>
    public bool InBounds(int dx, int dy)
    {
        int x = X + dx, y = Y + dy;
        return x >= 0 && y >= 0 && x < Grid.width && y < Grid.height;
    }
}
