using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace mage.Stamps;

[Flags]
public enum StampClipView
{
    None = 0,
    Collision = 1,
    Breakable = 2,
    Values = 4,
}

/// <summary>
/// Draws stamps with the same code the room editor uses for rooms
/// </summary>
public static class StampRenderer
{
    /// <summary>
    /// Draws <paramref name="blocks"/> 1:1 (16 pixels per block).
    /// </summary>
    /// <param name="tileImage">Tileset image as created by <see cref="VramBG"/> (16 blocks per row, ARGB1555)</param>
    /// <param name="viewBG">Which of BG0, BG1 and BG2 are drawn</param>
    /// <param name="bg3Color">Background color as RGB555, or null for a transparent background</param>
    public static Bitmap Render(Block[,] blocks, Bitmap tileImage, bool[] viewBG, StampClipView clipView, ushort? bg3Color)
    {
        int w = blocks.GetLength(0);
        int h = blocks.GetLength(1);
        Bitmap result = new Bitmap(Math.Max(w, 1) * 16, Math.Max(h, 1) * 16, PixelFormat.Format32bppArgb);
        if (w == 0 || h == 0) return result;

        using (Bitmap tiles = RenderTiles(blocks, tileImage, viewBG, bg3Color))
        using (Graphics g = Graphics.FromImage(result))
        {
            g.CompositingMode = CompositingMode.SourceCopy;
            g.DrawImage(tiles, new Rectangle(0, 0, tiles.Width, tiles.Height));
            g.CompositingMode = CompositingMode.SourceOver;

            if (clipView != StampClipView.None) DrawClipdata(g, blocks, clipView);
        }
        return result;
    }

    private static unsafe Bitmap RenderTiles(Block[,] blocks, Bitmap tileImage, bool[] viewBG, ushort? bg3Color)
    {
        int w = blocks.GetLength(0);
        int h = blocks.GetLength(1);
        Bitmap img = new Bitmap(w * 16, h * 16, PixelFormat.Format16bppArgb1555);
        Rectangle imgRect = new Rectangle(0, 0, img.Width, img.Height);
        BitmapData dstData = img.LockBits(imgRect, ImageLockMode.ReadWrite, PixelFormat.Format16bppArgb1555);

        // background
        ushort fill = bg3Color.HasValue ? (ushort)(bg3Color.Value | 0x8000) : (ushort)0;
        for (int y = 0; y < img.Height; y++)
        {
            ushort* row = (ushort*)((byte*)dstData.Scan0 + y * dstData.Stride);
            for (int x = 0; x < img.Width; x++) row[x] = fill;
        }

        BitmapData srcData = tileImage.LockBits(new Rectangle(0, 0, 256, tileImage.Height), ImageLockMode.ReadOnly, tileImage.PixelFormat);
        Rectangle region = new Rectangle(0, 0, w, h);
        for (int bg = 2; bg >= 0; bg--)
        {
            if (!viewBG[bg]) continue;
            new BG(GetLayer(blocks, bg), (Layer)bg).DrawRLE(region, srcData, dstData);
        }
        tileImage.UnlockBits(srcData);
        img.UnlockBits(dstData);
        return img;
    }

    private static void DrawClipdata(Graphics g, Block[,] blocks, StampClipView clipView)
    {
        ClipTypes clipTypes = new ClipTypes(new BG(GetLayer(blocks, 3), Layer.Clip));
        Rectangle all = new Rectangle(0, 0, blocks.GetLength(0) * 16, blocks.GetLength(1) * 16);

        // same order as the room view
        if (clipView.HasFlag(StampClipView.Values)) clipTypes.DrawValues(g, all);
        if (clipView.HasFlag(StampClipView.Breakable)) clipTypes.DrawBreakable(g, all);
        if (clipView.HasFlag(StampClipView.Collision)) clipTypes.DrawCollision(g, all);
    }

    /// <summary>
    /// Copies one layer (0-2 for BG0-BG2, 3 for clipdata) out of <paramref name="blocks"/>
    /// </summary>
    public static ushort[,] GetLayer(Block[,] blocks, int layer)
    {
        int w = blocks.GetLength(0);
        int h = blocks.GetLength(1);
        ushort[,] values = new ushort[w, h];
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                values[x, y] = blocks[x, y][layer];
            }
        }
        return values;
    }

    /// <summary>
    /// Draws a preview of <paramref name="stamp"/> that fits into a square of <paramref name="size"/> pixels
    /// while keeping the stamp's aspect ratio. The background is transparent.
    /// </summary>
    public static Bitmap RenderPreview(Stamp stamp, Bitmap tileImage, int size)
    {
        Bitmap preview = new Bitmap(size, size, PixelFormat.Format32bppArgb);
        if (stamp.IsEmpty) return preview;

        // clipdata only stamps would have an empty preview, show their collision instead
        bool hasTiles = false;
        foreach (Block b in stamp.Blocks)
        {
            if (b.BG0 != 0 || b.BG1 != 0 || b.BG2 != 0) { hasTiles = true; break; }
        }
        StampClipView clip = hasTiles ? StampClipView.None : StampClipView.Collision | StampClipView.Values;

        using Bitmap full = Render(stamp.Blocks, tileImage, new[] { true, true, true }, clip, null);
        using Graphics g = Graphics.FromImage(preview);

        float scale = Math.Min((float)size / full.Width, (float)size / full.Height);
        if (scale >= 1)
        {
            // whole numbers keep the pixels even
            scale = MathF.Floor(scale);
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
        }
        else
        {
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        }
        g.PixelOffsetMode = PixelOffsetMode.Half;

        int dw = Math.Max(1, (int)(full.Width * scale));
        int dh = Math.Max(1, (int)(full.Height * scale));
        Rectangle dst = new Rectangle((size - dw) / 2, (size - dh) / 2, dw, dh);
        using ImageAttributes attributes = new();
        attributes.SetWrapMode(WrapMode.TileFlipXY);   // prevents blurry borders when downscaling
        g.DrawImage(full, dst, 0, 0, full.Width, full.Height, GraphicsUnit.Pixel, attributes);
        return preview;
    }

    public static Color ToColor(ushort rgb555)
    {
        return Color.FromArgb((rgb555 >> 10 & 0x1F) << 3, (rgb555 >> 5 & 0x1F) << 3, (rgb555 & 0x1F) << 3);
    }
}
