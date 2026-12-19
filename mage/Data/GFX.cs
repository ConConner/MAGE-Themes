using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Numerics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace mage
{
    public class GFX
    {
        // properties
        public int Offset { get { return addr; } }
        public bool Compressed => compressed;
        public int TileCount => data.Length / 0x20;

        // fields
        public byte[] data;
        public int origLen;
        public int width;
        public int height;

        private int addr;
        private bool compressed;

        // constructor (uncompressed)
        public GFX(ByteStream bs, int offset, int width, int height)
        {
            this.addr = offset;
            this.width = width;
            this.height = height;
            this.compressed = false;

            GetData(bs);
        }

        // constructor (compressed)
        public GFX(ByteStream bs, int offset, int width = 32)
        {
            this.addr = offset;
            this.width = width;
            this.compressed = true;

            GetData(bs);
        }

        /// <summary>Largest decompressed size accepted as compressed graphics (0x10000 = all of BG VRAM).</summary>
        public const int MaxCompressedSize = 0x10000;

        /// <summary>
        /// Loads LZ77 compressed graphics at <paramref name="offset"/>, or returns null if the data there isn't valid compressed graphics.
        /// Besides decoding without errors (back references and reads stay in bounds), the decompressed size
        /// must be a whole number of tiles and at most <see cref="MaxCompressedSize"/>.
        /// Uncompressed data can still pass this by chance, so treat the result as a guess.
        /// </summary>
        public static GFX TryLoadCompressed(ByteStream bs, int offset, int width = 32)
        {
            if (offset < 0 || offset + 4 > bs.Length) return null;
            if (bs.Read8(offset) != 0x10) return null;

            int size = (int)((uint)bs.Read32(offset) >> 8);
            if (size == 0 || size % 0x20 != 0 || size > MaxCompressedSize) return null;

            try
            {
                GFX gfx = new GFX(bs, offset, width);
                return gfx.origLen == 0 ? null : gfx;
            }
            catch
            {
                return null;
            }
        }

        // constructor (blank)
        public GFX(byte[] data, int width)
        {
            this.data = data;
            this.width = width;
            double h = (double)data.Length / (width * 0x20);
            height = (int)Math.Ceiling(h);
        }

        // constructor (replace)
        public GFX(GFX prev, byte[] data)
        {
            this.addr = prev.addr;
            this.compressed = prev.compressed;
            this.origLen = prev.origLen;
            this.width = prev.width;
            this.height = Math.Max(data.Length / (width * 0x20), 1);

            this.data = data;
        }

        private void GetData(ByteStream src)
        {
            if (compressed)
            {
                if (src.Read8(addr) != 0x10)
                {
                    throw new FormatException();
                }
                int size = src.Read32(addr) >> 8;
                double h = (double)size / (width * 0x20);
                height = (int)Math.Ceiling(h);

                try
                {
                    src.Seek(addr);
                    ByteStream decomp = new ByteStream(size);
                    origLen = Compress.DecompLZ77(src, decomp);
                    data = new byte[size];
                    decomp.CopyToArray(0, data, 0, size);
                }
                catch
                {
                    data = new byte[0];
                    origLen = 0;
                }
            }
            else
            {
                data = new byte[width * height * 0x20];
                src.CopyToArray(addr, data, 0, data.Length);
                origLen = data.Length;
            }
        }

        public unsafe Bitmap Draw15bpp(Palette pal, int row, bool opaque)
        {
            int w = width * 8;
            int h = height * 8;
            Bitmap img;
            if (opaque)
            {
                img = new Bitmap(w, h, PixelFormat.Format16bppRgb555);
            }
            else
            {
                img = new Bitmap(w, h, PixelFormat.Format16bppArgb1555);
            }

            Rectangle rect = new Rectangle(0, 0, w, h);
            BitmapData imgData = img.LockBits(rect, ImageLockMode.WriteOnly, img.PixelFormat);

            ushort[,] palette = pal.ARGBs;
            if (opaque)
            {
                palette[row, 0] |= 0x8000;
            }

            int tileNum = 0;
            int numTiles = data.Length / 0x20;
            int index = 0;
            ushort* imgPtr = (ushort*)imgData.Scan0;

            for (int y = 0; y < height; y++)  // for each tile down
            {
                for (int x = 0; x < width; x++)  // for each tile across
                {
                    if (tileNum >= numTiles) { goto End; }
                    tileNum++;

                    for (int r = 0; r < 8; r++)  // for each row in tile
                    {
                        for (int pp = 0; pp < 4; pp++)  // for each pixel pair
                        {
                            byte val = data[index++];
                            *imgPtr++ = palette[row, val & 0xF];
                            *imgPtr++ = palette[row, val >> 4];
                        }
                        imgPtr += (w - 8);
                    }
                    imgPtr -= (w * 8 - 8);
                }
                imgPtr += (w * 7);
            }

        End:
            if (opaque)
            {
                palette[row, 0] &= 0x7FFF;
            }

            img.UnlockBits(imgData);
            return img;
        }

        public unsafe Bitmap Draw4bpp(Palette pal, int row, bool opaque)
        {
            int w = width * 8;
            int h = height * 8;
            Bitmap img = new Bitmap(w, h, PixelFormat.Format4bppIndexed);
            pal.SetBitmapPalette(img, row, 1);

            if (!opaque)
            {
                ColorPalette cp = img.Palette;
                cp.Entries[0] = Color.Transparent;
                img.Palette = cp;
            }

            Rectangle rect = new Rectangle(0, 0, w, h);
            BitmapData imgData = img.LockBits(rect, ImageLockMode.WriteOnly, img.PixelFormat);

            w /= 2;
            int tileNum = 0;
            int numTiles = data.Length / 0x20;
            int index = 0;
            byte* imgPtr = (byte*)imgData.Scan0;

            for (int y = 0; y < height; y++)  // for each tile down
            {
                for (int x = 0; x < width; x++)  // for each tile across
                {
                    if (tileNum >= numTiles) { goto End; }
                    tileNum++;

                    for (int r = 0; r < 8; r++)  // for each row in tile
                    {
                        for (int pp = 0; pp < 4; pp++)  // for each pixel pair
                        {
                            byte val = data[index++];
                            *imgPtr++ = (byte)(((val & 0xF) << 4) | (val >> 4));
                        }
                        imgPtr += (w - 4);
                    }
                    imgPtr -= (w * 8 - 4);
                }
                imgPtr += (w * 7);
            }

        End:
            img.UnlockBits(imgData);
            return img;
        }

        public unsafe Bitmap Draw4bppSpriteset(Palette pal, int row, int drawHeight)
        {
            int w = width * 8;
            int h = drawHeight * 8;
            Bitmap img = new Bitmap(w, h, PixelFormat.Format4bppIndexed);
            pal.SetBitmapPalette(img, row, 1);

            Rectangle rect = new Rectangle(0, 0, w, h);
            BitmapData imgData = img.LockBits(rect, ImageLockMode.WriteOnly, img.PixelFormat);

            w /= 2;
            int tileNum = 0;
            int numTiles = data.Length / 0x20;
            int index = row * 0x800;
            byte* imgPtr = (byte*)imgData.Scan0;

            for (int y = 0; y < drawHeight; y++)  // for each tile down
            {
                for (int x = 0; x < width; x++)  // for each tile across
                {
                    if (tileNum >= numTiles) { goto End; }
                    tileNum++;

                    for (int r = 0; r < 8; r++)  // for each row in tile
                    {
                        for (int pp = 0; pp < 4; pp++)  // for each pixel pair
                        {
                            byte val = data[index++];
                            *imgPtr++ = (byte)(((val & 0xF) << 4) | (val >> 4));
                        }
                        imgPtr += (w - 4);
                    }
                    imgPtr -= (w * 8 - 4);
                }
                imgPtr += (w * 7);
            }

        End:
            img.UnlockBits(imgData);
            return img;
        }

        public unsafe Bitmap DrawSpriteRegion(Palette pal, int row, Rectangle region)
        {
            int w = region.Width * 8;
            int h = region.Height * 8;
            Bitmap img = new Bitmap(w, h, PixelFormat.Format16bppArgb1555);

            Rectangle rect = new Rectangle(0, 0, w, h);
            BitmapData imgData = img.LockBits(rect, ImageLockMode.WriteOnly, img.PixelFormat);

            int xEnd = region.X + region.Width;
            int yEnd = region.Y + region.Height;
            ushort[,] palette = pal.ARGBs;

            ushort* imgPtr = (ushort*)imgData.Scan0;

            for (int y = region.Y; y < yEnd; y++)  // for each tile down
            {
                for (int x = region.X; x < xEnd; x++)  // for each tile across
                {
                    int index = y * 0x400 + x * 0x20;

                    for (int r = 0; r < 8; r++)  // for each row in tile
                    {
                        for (int pp = 0; pp < 4; pp++)  // for each pixel pair
                        {
                            byte val = data[index++];
                            *imgPtr++ = palette[row, val & 0xF];
                            *imgPtr++ = palette[row, val >> 4];
                        }
                        imgPtr += (w - 8);
                    }
                    imgPtr -= (w * 8 - 8);
                }
                imgPtr += (w * 7);
            }

            img.UnlockBits(imgData);
            return img;
        }

        /// <summary>
        /// Gets the palette index (0-15) of the pixel at the specified coordinates.
        /// </summary>
        /// <returns>-1 if it cannot find any pixel at that location</returns>
        public int GetPixel(Point point) => GetPixel(point.X, point.Y);

        /// <summary>
        /// Gets the palette index (0-15) of the pixel at the specified coordinates.
        /// </summary>
        /// <returns>-1 if it cannot find any pixel at that location</returns>
        public int GetPixel(int x, int y)
        {
            if (x < 0 || x >= width * 8 || y < 0 || y >= height * 8) return -1;

            // Calculate Array Offset
            int tileX = x / 8;
            int tileY = y / 8;
            int localX = x % 8;
            int localY = y % 8;

            int tileIndex = (tileY * width) + tileX;
            int tileStartOffset = tileIndex * 0x20;
            int byteOffsetInTile = (localY * 4) + (localX / 2);
            int finalIndex = tileStartOffset + byteOffsetInTile;

            if (finalIndex >= data.Length) return -1;

            // Extract Nibble
            byte b = data[finalIndex];
            if (localX % 2 == 0) return (byte)(b & 0xF);
            else return (byte)((b >> 4) & 0xF);
        }

        public void SetPixel(Point point, int palIndex) => SetPixel(point.X, point.Y, palIndex);

        public void SetPixel(int x, int y, int palIndex)
        {
            if (x < 0 || x >= width * 8 || y < 0 || y >= height * 8) return;
            if (palIndex < 0) return; // -1 (no pixel here) from GetPixel; ignore rather than writing garbage
            palIndex = palIndex % 16;

            // Calculate Array Offset
            int tileX = x / 8;
            int tileY = y / 8;
            int localX = x % 8;
            int localY = y % 8;

            int tileIndex = (tileY * width) + tileX;
            int tileStartOffset = tileIndex * 0x20;
            int byteOffsetInTile = (localY * 4) + (localX / 2);
            int finalIndex = tileStartOffset + byteOffsetInTile;

            if (finalIndex >= data.Length) return;

            // Set Nibble
            byte b = data[finalIndex];
            if (localX % 2 == 0) b = (byte)((b & 0xF0) | (palIndex & 0x0F));
            else b = (byte)((b & 0x0F) | ((palIndex & 0x0F) << 4));
            data[finalIndex] = b;
        }

        /// <summary>
        /// Replaces the graphics data in place and recomputes the height from the new length.
        /// The object is kept (not recreated) so editor actions referencing it stay valid.
        /// <see cref="origLen"/> and the address are untouched, so <see cref="Write"/> still knows the old footprint and repoints if needed.
        /// </summary>
        public void SetData(byte[] newData)
        {
            data = newData;
            height = Math.Max((int)Math.Ceiling((double)data.Length / (width * 0x20)), 1);
        }

        public void Write(ByteStream dst, bool export)
        {
            int newLen;
            ByteStream dataToWrite;
            ByteStream uncomp = new ByteStream(data);

            if (compressed)
            {
                int size = data.Length;
                dataToWrite = new ByteStream();
                newLen = Compress.CompLZ77(uncomp, size, dataToWrite);
            }
            else
            {
                newLen = data.Length;
                dataToWrite = uncomp;
            }

            // write
            if (export)
            {
                dst.Write(dataToWrite);
            }
            else if (!compressed && newLen < origLen)
            {
                // uncompressed graphics are commonly partially replaced: only overwrite the
                // rows provided and leave the rest of the existing data (origLen) untouched
                dst.CopyFromArray(data, 0, addr, newLen);
            }
            else
            {
                dst.Write2(dataToWrite, origLen, ref addr, true);
                origLen = newLen;
            }
        }


    }
}
