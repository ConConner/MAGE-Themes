using System;
using System.Drawing;

namespace mage.Stamps;

/// <summary>
/// A pre-built rectangle of blocks that can be placed in rooms with the room editor's stamp placing mode.
/// Every block holds a tile for BG0, BG1 and BG2 plus a clipdata value. Empty parts are tile 0 and air clipdata,
/// they are part of the stamp and overwrite the room when placed.
/// </summary>
public class Stamp
{
    public Block[,] Blocks { get; private set; }
    public int Width => Blocks.GetLength(0);
    public int Height => Blocks.GetLength(1);
    public bool IsEmpty => Width == 0 || Height == 0;

    public Stamp() : this(new Block[0, 0]) { }

    public Stamp(Block[,] blocks)
    {
        Blocks = blocks;
    }

    /// <summary>
    /// Rooms can have at most this many blocks (width times height), so stamps can't be bigger either
    /// </summary>
    public const int MaxBlocks = 0x1800;
    public const int MaxSide = 0xFF;

    public static bool IsValidSize(int width, int height)
    {
        return width <= MaxSide && height <= MaxSide && width * height <= MaxBlocks;
    }

    public Stamp Clone() => new Stamp((Block[,])Blocks.Clone());

    /// <summary>
    /// True if a block contains anything, i.e. a tile on any background or non air clipdata
    /// </summary>
    public static bool IsUsed(Block b) => b.BG0 != 0 || b.BG1 != 0 || b.BG2 != 0 || b.CLP != 0;

    /// <summary>
    /// Returns the bounds of all used blocks in <paramref name="blocks"/>, or an empty rectangle if no block is used
    /// </summary>
    public static Rectangle GetBounds(Block[,] blocks)
    {
        int w = blocks.GetLength(0);
        int h = blocks.GetLength(1);
        int minX = int.MaxValue, minY = int.MaxValue, maxX = -1, maxY = -1;
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                if (!IsUsed(blocks[x, y])) continue;
                minX = Math.Min(minX, x);
                minY = Math.Min(minY, y);
                maxX = Math.Max(maxX, x);
                maxY = Math.Max(maxY, y);
            }
        }
        if (maxX == -1) return Rectangle.Empty;
        return new Rectangle(minX, minY, maxX - minX + 1, maxY - minY + 1);
    }

    /// <summary>
    /// Creates a stamp out of the used part of <paramref name="blocks"/>
    /// </summary>
    public static Stamp FromCanvas(Block[,] blocks)
    {
        Rectangle bounds = GetBounds(blocks);
        Block[,] cropped = new Block[bounds.Width, bounds.Height];
        for (int y = 0; y < bounds.Height; y++)
        {
            for (int x = 0; x < bounds.Width; x++)
            {
                cropped[x, y] = blocks[bounds.X + x, bounds.Y + y];
            }
        }
        return new Stamp(cropped);
    }
}
