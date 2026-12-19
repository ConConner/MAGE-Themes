using System;
using System.Collections.Generic;
using System.Drawing;

namespace mage.Actions.RoomEditor
{
    /// <summary>
    /// Places a stamp. All layers of the stamp are written, except layers the room can't edit
    /// (missing BG1/BG2 or a BG0 that isn't RLE). With <c>ignoreEmpty</c>, empty tiles (0) and air clipdata
    /// of the stamp keep what the room had there, so e.g. a BG2 only stamp doesn't erase BG1.
    /// </summary>
    public class PlaceStamp : RoomAction
    {
        private Dictionary<Point, Block> blocks = new();
        private readonly Rectangle region;
        private readonly Backgrounds backgrounds;

        public PlaceStamp(Backgrounds backgrounds, Block[,] stamp, Point ptDst, bool ignoreEmpty)
        {
            this.backgrounds = backgrounds;

            int width = Math.Min(stamp.GetLength(0), backgrounds.width - ptDst.X);
            int height = Math.Min(stamp.GetLength(1), backgrounds.height - ptDst.Y);
            region = new Rectangle(ptDst.X * 16, ptDst.Y * 16, width * 16, height * 16);

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    // layers that don't exist are skipped by SetBlock
                    Point p = new Point(ptDst.X + x, ptDst.Y + y);
                    Block src = stamp[x, y];
                    if (ignoreEmpty)
                    {
                        Block dst = backgrounds.GetBlock(p.X, p.Y);
                        for (int layer = 0; layer < 4; layer++)
                        {
                            if (src[layer] == 0) src[layer] = dst[layer];
                        }
                    }
                    blocks.Add(p, src);
                }
            }
        }

        public override void Do(Room room)
        {
            Dictionary<Point, Block> backup = new();
            List<(int x, int y)> changedTiles = new();
            foreach (KeyValuePair<Point, Block> kvp in blocks)
            {
                Point p = kvp.Key;
                changedTiles.Add((p.X, p.Y));
                backup.Add(p, room.backgrounds.GetBlock(p.X, p.Y));
                room.backgrounds.SetBlock(kvp.Value, p.X, p.Y);
            }
            blocks = backup;

            if (backgrounds.bg0.IsRLE) backgrounds.bg0.Edited = true;
            if (backgrounds.bg1.Exists) backgrounds.bg1.Edited = true;
            if (backgrounds.bg2.Exists) backgrounds.bg2.Edited = true;
            backgrounds.clip.Edited = true;
            FormMain.Instance.roomRuleValidator?.OnTilesChanged(changedTiles);
        }

        public override void Undo(Room room)
        {
            Do(room);
        }

        public override Rectangle AffectedRegion => region;

        public override string ActionText => "Place stamp";
    }
}
