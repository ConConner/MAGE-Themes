using mage.Controls;
using mage.Stamps;
using mage.Theming;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace mage;

/// <summary>
/// Editor for the stamps of a tileset. Works like a small room editor that only edits blocks.
/// The stamp is built on a canvas that grows when blocks get close to its border; the stamp itself is
/// the bounding box of all used blocks on the canvas.
/// </summary>
public partial class FormStampEditor : Form
{
    // free blocks that are kept around the stamp on the canvas
    private const int CanvasMargin = 8;
    private const int MinCanvasWidth = 24;
    private const int MinCanvasHeight = 16;
    private const int MaxCanvasSize = 255;
    private const int MaxZoom = 3;

    private readonly FormMain main;
    private readonly Status status;
    private bool loading;

    // loaded data
    private byte tilesetID;
    private VramBG? vram;
    private StampCollection? working;   // copy of the edited collection, null if the tileset has none
    private int stampIndex = -1;
    private Block[,]? canvas;

    // editing
    private Block[,]? brush;
    private bool brushFromTileset;
    private Point pivot = new(-1, -1);
    private Rectangle selection;
    private Point canvasCursor = new(-1, -1);
    private Point tileCursor = new(-1, -1);
    private bool painting;
    private bool sizeLimitHit;
    private int canvasZoom = 1;

    private readonly Stack<(int index, Stamp stamp)> undoStack = new();
    private readonly Stack<(int index, Stamp stamp)> redoStack = new();

    // drawables
    private readonly Pen cursorPen = new Pen(Color.Red, 1);
    private readonly Pen selectionPenWhite = new Pen(Color.White, 1) { DashPattern = new float[] { 2, 3 } };
    private readonly Pen selectionPenBlack = new Pen(Color.Black, 1) { DashPattern = new float[] { 2, 3 }, DashOffset = 2 };
    private readonly Pen boundsPen = new Pen(Color.Aqua, 1) { DashPattern = new float[] { 4, 2 } };
    private readonly Drawable tileCursorDrawable;
    private readonly Drawable tileSelectionDrawable;
    private readonly Drawable canvasCursorDrawable;
    private readonly Drawable canvasSelectionDrawable;
    private readonly Drawable boundsDrawable;

    private bool EditBG0 => checkBox_editBG0.Checked;
    private bool EditBG1 => checkBox_editBG1.Checked;
    private bool EditBG2 => checkBox_editBG2.Checked;
    private bool EditCLP => checkBox_editCLP.Checked;
    private int EditedBG => EditBG0 ? 0 : EditBG1 ? 1 : EditBG2 ? 2 : -1;
    private ushort Clipdata => (ushort)Math.Max(comboBox_clipdata.SelectedIndex, 0);
    private Stamp? CurrentStamp => working != null && stampIndex >= 0 && stampIndex < working.Stamps.Count ? working.Stamps[stampIndex] : null;

    public FormStampEditor(FormMain main, byte tilesetID, int stampIndex = -1)
    {
        InitializeComponent();
        this.main = main;
        Icon = main.Icon;

        status = new Status(statusLabel_changes, button_apply);

        tileCursorDrawable = new Drawable(Rectangle.Empty, cursorPen, 1) { Visible = false };
        tileSelectionDrawable = new Drawable(Rectangle.Empty, selectionPenWhite, 1) { Visible = false };
        tileSelectionDrawable.DrawPens.Add(selectionPenBlack);
        tileView.AddDrawable(tileCursorDrawable);
        tileView.AddDrawable(tileSelectionDrawable);

        boundsDrawable = new Drawable(Rectangle.Empty, boundsPen, 1) { Visible = false };
        canvasCursorDrawable = new Drawable(Rectangle.Empty, cursorPen, 1) { Visible = false };
        canvasSelectionDrawable = new Drawable(Rectangle.Empty, selectionPenWhite, 1) { Visible = false };
        canvasSelectionDrawable.DrawPens.Add(selectionPenBlack);
        canvasView.AddDrawable(boundsDrawable);
        canvasView.AddDrawable(canvasSelectionDrawable);
        canvasView.AddDrawable(canvasCursorDrawable);
        canvasView.GridPen = new Pen(Color.FromArgb(48, Color.White));
        canvasView.ShowGrid = button_grid.Checked;

        // layers
        loading = true;
        checkBox_viewBG0.Checked = checkBox_viewBG1.Checked = checkBox_viewBG2.Checked = true;
        checkBox_viewCLP.Checked = checkBox_viewBG3.Checked = true;
        checkBox_editBG1.Checked = checkBox_editCLP.Checked = true;

        // clipdata list, same as the room editor's
        comboBox_clipdata.Font = main.MonoFont(8f);
        string[] clipdata = Version.Clipdata;
        for (int i = 0; i < clipdata.Length; i++)
        {
            string line = Hex.ToString(i) + " ";
            string[] sides = clipdata[i].Split(' ', 2);
            if (sides.Length > 1) { line += sides[1]; }
            comboBox_clipdata.Items.Add(line);
        }
        comboBox_clipdata.SelectedIndex = 0;

        for (int i = 0; i < Version.NumOfTilesets; i++) comboBox_tileset.Items.Add(Hex.ToString(i));
        loading = false;

        UpdateZoom(canvasZoom);
        UpdateTilesetZoom(0);

        ThemeSwitcher.ChangeTheme(Controls, this);
        ThemeSwitcher.InjectPaintOverrides(Controls);

        LoadTileset(tilesetID, stampIndex);
    }

    /// <summary>
    /// Switches to another tileset and stamp, used by the room editor's shortcuts
    /// </summary>
    public void Open(byte tilesetID, int stampIndex)
    {
        if (tilesetID != this.tilesetID)
        {
            if (status.UnsavedChanges && !CheckUnsaved()) return;
            LoadTileset(tilesetID, stampIndex);
        }
        else if (stampIndex >= 0 && working != null)
        {
            stampList.SelectedIndex = stampIndex;
        }
    }

    #region loading

    private void LoadTileset(byte id, int selectStamp)
    {
        loading = true;
        tilesetID = id;
        comboBox_tileset.SelectedIndex = Math.Min(id, comboBox_tileset.Items.Count - 1);
        loading = false;

        Tileset tileset = new Tileset(ROM.Stream, id);
        vram = new VramBG(tileset, true);
        tileView.TileImage = vram.Image;

        working = StampManager.Get(id)?.Clone();
        ClearUndo();
        brush = null;
        tileSelectionDrawable.Visible = false;
        canvasSelectionDrawable.Visible = false;
        status.LoadNew();

        RefreshList(selectStamp >= 0 ? selectStamp : 0);
        UpdateCollectionControls();
    }

    private void RefreshList(int select)
    {
        if (working == null)
        {
            stampList.SetStamps(Array.Empty<Stamp>(), null);
            return;
        }
        stampList.SetStamps(working.Stamps, vram?.Image, Math.Min(select, working.Stamps.Count - 1));
    }

    private void UpdateCollectionControls()
    {
        bool exists = working != null;
        button_createCollection.Visible = !exists;
        stampList.Enabled = button_add.Enabled = statusButton_export.Enabled = exists;
        button_delete.Enabled = exists && stampIndex != -1;
        button_clearStamp.Enabled = stampIndex != -1;
        stampList.EmptyText = exists ? "No stamps" : "No collection";

        if (!exists) label_stampCount.Text = "No collection for this tileset";
        else label_stampCount.Text = working!.Stamps.Count == 1 ? "1 stamp" : $"{working.Stamps.Count} stamps";

        CenterCreateButton();
    }

    private void LoadStamp(int index)
    {
        stampIndex = index;
        painting = false;
        sizeLimitHit = false;
        pivot = new Point(-1, -1);
        canvasSelectionDrawable.Visible = false;

        Stamp? stamp = CurrentStamp;
        if (stamp == null)
        {
            canvas = null;
            canvasView.Visible = false;
            boundsDrawable.Visible = false;
            canvasCursorDrawable.Visible = false;
            UpdateCollectionControls();
            UpdateSizeLabel();
            return;
        }

        int w = Math.Min(Math.Max(stamp.Width + 2 * CanvasMargin, MinCanvasWidth), MaxCanvasSize);
        int h = Math.Min(Math.Max(stamp.Height + 2 * CanvasMargin, MinCanvasHeight), MaxCanvasSize);
        int offsetX = Math.Min(CanvasMargin, w - stamp.Width);
        int offsetY = Math.Min(CanvasMargin, h - stamp.Height);
        canvas = new Block[w, h];
        for (int y = 0; y < stamp.Height; y++)
        {
            for (int x = 0; x < stamp.Width; x++)
            {
                canvas[offsetX + x, offsetY + y] = stamp.Blocks[x, y];
            }
        }

        canvasView.Visible = true;
        RenderCanvas();
        panel_canvas.AutoScrollPosition = Point.Empty;
        UpdateCollectionControls();
        UpdateSizeLabel();
    }

    #endregion

    #region canvas

    private void RenderCanvas()
    {
        if (canvas == null || vram == null) return;

        bool[] viewBG = { checkBox_viewBG0.Checked, checkBox_viewBG1.Checked, checkBox_viewBG2.Checked };
        StampClipView clipView = StampClipView.None;
        if (checkBox_viewCLP.Checked)
        {
            if (main.ViewCollision) clipView |= StampClipView.Collision;
            if (main.ViewBreakable) clipView |= StampClipView.Breakable;
            if (main.ViewValues) clipView |= StampClipView.Values;
            // the room editor might have every clipdata view disabled, the values are always useful
            if (clipView == StampClipView.None) clipView = StampClipView.Values;
        }
        ushort? bg3 = checkBox_viewBG3.Checked ? main.Bg3Color : null;

        canvasView.TileImage = StampRenderer.Render(canvas, vram.Image, viewBG, clipView, bg3);
        canvasView.Invalidate();
        UpdateBoundsDrawable();
    }

    private void UpdateBoundsDrawable()
    {
        if (canvas == null) return;
        Rectangle bounds = Stamp.GetBounds(canvas);
        boundsDrawable.Visible = !bounds.IsEmpty;
        if (!bounds.IsEmpty) boundsDrawable.Rectangle = new Rectangle(bounds.X * 16, bounds.Y * 16, bounds.Width * 16, bounds.Height * 16);
    }

    private void UpdateSizeLabel()
    {
        Stamp? stamp = CurrentStamp;
        statusLabel_size.Text = stamp == null ? "" : stamp.IsEmpty ? "Empty stamp" : $"Size: {stamp.Width} x {stamp.Height}";
        if (sizeLimitHit) statusLabel_size.Text += " (max room size reached)";
    }

    /// <summary>
    /// Writes the canvas back into the stamp after an edit
    /// </summary>
    private void CommitCanvas()
    {
        if (canvas == null || working == null || stampIndex == -1 || vram == null) return;

        Stamp stamp = Stamp.FromCanvas(canvas);
        working.Stamps[stampIndex] = stamp;
        stampList.UpdatePreview(stampIndex, stamp, vram.Image);
        status.ChangeMade();
        UpdateSizeLabel();
        EnsureCanvasMargin();
    }

    /// <summary>
    /// Grows the canvas so there are always <see cref="CanvasMargin"/> free blocks around the stamp
    /// </summary>
    private void EnsureCanvasMargin()
    {
        if (canvas == null) return;
        Rectangle bounds = Stamp.GetBounds(canvas);
        if (bounds.IsEmpty) return;

        int w = canvas.GetLength(0);
        int h = canvas.GetLength(1);
        int left = Math.Max(0, CanvasMargin - bounds.X);
        int top = Math.Max(0, CanvasMargin - bounds.Y);
        int right = Math.Max(0, bounds.Right + CanvasMargin - w);
        int bottom = Math.Max(0, bounds.Bottom + CanvasMargin - h);
        if (left + top + right + bottom == 0) return;

        // never cut off blocks when the canvas reaches its maximum size
        int newW = Math.Min(w + left + right, MaxCanvasSize);
        int newH = Math.Min(h + top + bottom, MaxCanvasSize);
        left = Math.Min(left, newW - w);
        top = Math.Min(top, newH - h);
        if (newW == w && newH == h) return;

        Block[,] grown = new Block[newW, newH];
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                grown[x + left, y + top] = canvas[x, y];
            }
        }
        canvas = grown;

        // keep the view where it was
        Point scroll = panel_canvas.AutoScrollPosition;
        int shift = 4 + canvasZoom;
        RenderCanvas();
        panel_canvas.AutoScrollPosition = new Point(-scroll.X + (left << shift), -scroll.Y + (top << shift));

        if (canvasSelectionDrawable.Visible)
        {
            selection.Offset(left, top);
            canvasSelectionDrawable.Rectangle = ToPixels(selection);
        }
        canvasCursor = new Point(-1, -1);
        canvasCursorDrawable.Visible = false;
    }

    private void PushUndo()
    {
        Stamp? stamp = CurrentStamp;
        if (stamp == null) return;
        undoStack.Push((stampIndex, stamp.Clone()));
        redoStack.Clear();
        UpdateUndoButtons();
    }

    private void ClearUndo()
    {
        undoStack.Clear();
        redoStack.Clear();
        UpdateUndoButtons();
    }

    private void UpdateUndoButtons()
    {
        button_undo.Enabled = undoStack.Count > 0;
        button_redo.Enabled = redoStack.Count > 0;
    }

    private void button_undo_Click(object sender, EventArgs e) => Undo();
    private void button_redo_Click(object sender, EventArgs e) => Redo();

    private void Undo() => Restore(undoStack, redoStack);
    private void Redo() => Restore(redoStack, undoStack);

    private void Restore(Stack<(int index, Stamp stamp)> from, Stack<(int index, Stamp stamp)> to)
    {
        if (working == null || from.Count == 0 || painting) return;
        (int index, Stamp stamp) = from.Pop();
        UpdateUndoButtons();
        if (index >= working.Stamps.Count) return;

        to.Push((index, working.Stamps[index].Clone()));
        UpdateUndoButtons();
        working.Stamps[index] = stamp;
        if (vram != null) stampList.UpdatePreview(index, stamp, vram.Image);
        status.ChangeMade();

        if (stampList.SelectedIndex == index) LoadStamp(index);
        else stampList.SelectedIndex = index;
    }

    private void PaintAt(Point p)
    {
        if (canvas == null) return;
        Block[,] before = (Block[,])canvas.Clone();
        int w = canvas.GetLength(0);
        int h = canvas.GetLength(1);
        int bg = EditedBG;

        if (brush == null)
        {
            // like the room editor, clipdata can be placed without selecting any blocks
            if (!EditCLP || bg != -1) return;
            canvas[p.X, p.Y].CLP = Clipdata;
        }
        else
        {
            for (int y = 0; y < brush.GetLength(1); y++)
            {
                for (int x = 0; x < brush.GetLength(0); x++)
                {
                    int u = p.X + x;
                    int v = p.Y + y;
                    if (u >= w || v >= h) continue;

                    Block src = brush[x, y];
                    if (bg != -1) canvas[u, v][bg] = src[bg];
                    if (EditCLP) canvas[u, v].CLP = brushFromTileset ? Clipdata : src.CLP;
                }
            }
        }

        // a stamp can't be bigger than a room
        Rectangle bounds = Stamp.GetBounds(canvas);
        if (!Stamp.IsValidSize(bounds.Width, bounds.Height))
        {
            canvas = before;
            sizeLimitHit = true;
            UpdateSizeLabel();
            return;
        }
        RenderCanvas();
    }

    /// <summary>
    /// Clears the edited layers in <paramref name="rect"/>
    /// </summary>
    private void ClearBlocks(Rectangle rect)
    {
        if (canvas == null) return;
        int bg = EditedBG;
        if (bg == -1 && !EditCLP) return;

        PushUndo();
        for (int y = rect.Top; y < rect.Bottom; y++)
        {
            for (int x = rect.Left; x < rect.Right; x++)
            {
                if (bg != -1) canvas[x, y][bg] = 0;
                if (EditCLP) canvas[x, y].CLP = 0;
            }
        }
        RenderCanvas();
        CommitCanvas();
    }

    private static Rectangle ToPixels(Rectangle blocks) => new Rectangle(blocks.X * 16, blocks.Y * 16, blocks.Width * 16, blocks.Height * 16);

    private void UpdateCanvasCursor()
    {
        if (canvasCursor.X == -1 || canvas == null)
        {
            canvasCursorDrawable.Visible = false;
            return;
        }
        int w = 1, h = 1;
        if (brush != null && pivot.X == -1)
        {
            w = brush.GetLength(0);
            h = brush.GetLength(1);
        }
        canvasCursorDrawable.Rectangle = ToPixels(new Rectangle(canvasCursor.X, canvasCursor.Y, w, h));
        canvasCursorDrawable.Visible = true;
    }

    private static Rectangle SelectionRect(Point a, Point b)
    {
        return new Rectangle(Math.Min(a.X, b.X), Math.Min(a.Y, b.Y), Math.Abs(a.X - b.X) + 1, Math.Abs(a.Y - b.Y) + 1);
    }

    private void canvasView_TileMouseDown(object sender, TileDisplay.TileDisplayArgs e)
    {
        if (canvas == null) return;
        Point p = e.TileIndexPosition;
        if (p.X < 0 || p.Y < 0 || p.X >= canvas.GetLength(0) || p.Y >= canvas.GetLength(1)) return;
        canvasCursor = p;

        if (e.Button == MouseButtons.Left && pivot.X == -1)
        {
            bool canPaint = brush != null ? (EditedBG != -1 || EditCLP) : (EditCLP && EditedBG == -1);
            if (!canPaint) return;
            PushUndo();
            painting = true;
            sizeLimitHit = false;
            PaintAt(p);
        }
        else if (e.Button == MouseButtons.Right && !painting)
        {
            // select blocks of the stamp
            pivot = p;
            selection = new Rectangle(p.X, p.Y, 1, 1);
            tileSelectionDrawable.Visible = false;
            canvasSelectionDrawable.Rectangle = ToPixels(selection);
            canvasSelectionDrawable.Visible = true;
            UpdateCanvasCursor();
        }
    }

    private void canvasView_TileMouseMove(object sender, TileDisplay.TileDisplayArgs e)
    {
        if (canvas == null) return;
        Point p = e.TileIndexPosition;
        if (p.X < 0 || p.Y < 0 || p.X >= canvas.GetLength(0) || p.Y >= canvas.GetLength(1)) return;
        if (p == canvasCursor) return;
        canvasCursor = p;

        if (painting && e.Button == MouseButtons.Left)
        {
            PaintAt(p);
        }
        else if (pivot.X != -1 && e.Button == MouseButtons.Right)
        {
            selection = SelectionRect(pivot, p);
            canvasSelectionDrawable.Rectangle = ToPixels(selection);
        }
        UpdateCanvasCursor();
    }

    private void canvasView_TileMouseUp(object sender, TileDisplay.TileDisplayArgs e)
    {
        if (canvas == null) return;

        if (e.Button == MouseButtons.Left && painting)
        {
            painting = false;
            CommitCanvas();
        }
        else if (e.Button == MouseButtons.Right && pivot.X != -1)
        {
            // copy the selected blocks
            brush = new Block[selection.Width, selection.Height];
            for (int y = 0; y < selection.Height; y++)
            {
                for (int x = 0; x < selection.Width; x++)
                {
                    brush[x, y] = canvas[selection.X + x, selection.Y + y];
                }
            }
            brushFromTileset = false;
            pivot = new Point(-1, -1);
            UpdateCanvasCursor();
        }
    }

    private void canvasView_MouseLeave(object sender, EventArgs e)
    {
        canvasCursor = new Point(-1, -1);
        canvasCursorDrawable.Visible = false;
    }

    private void canvasView_Scrolled(object sender, MouseEventArgs e)
    {
        if ((ModifierKeys & Keys.Control) != Keys.Control) return;
        if (e.Delta > 0) UpdateZoom(canvasZoom + 1);
        if (e.Delta < 0) UpdateZoom(canvasZoom - 1);
    }

    private void UpdateZoom(int value)
    {
        canvasZoom = Math.Clamp(value, 0, MaxZoom);
        canvasView.Zoom = canvasZoom;
        button_zoomIn.Enabled = canvasZoom < MaxZoom;
        button_zoomOut.Enabled = canvasZoom > 0;
        label_zoom.Text = $"{1 << canvasZoom}00%";
        canvasView.Invalidate();
    }

    private void button_zoomIn_Click(object sender, EventArgs e) => UpdateZoom(canvasZoom + 1);
    private void button_zoomOut_Click(object sender, EventArgs e) => UpdateZoom(canvasZoom - 1);

    private void button_grid_Click(object sender, EventArgs e)
    {
        button_grid.Checked = !button_grid.Checked;
        canvasView.ShowGrid = button_grid.Checked;
    }

    private void button_clearStamp_Click(object sender, EventArgs e)
    {
        if (canvas == null) return;
        ClearBlocks(new Rectangle(0, 0, canvas.GetLength(0), canvas.GetLength(1)));
    }

    private void panel_canvas_Resize(object sender, EventArgs e) => CenterCreateButton();

    private void CenterCreateButton()
    {
        button_createCollection.Location = new Point(
            Math.Max(0, (panel_canvas.ClientSize.Width - button_createCollection.Width) / 2),
            Math.Max(0, (panel_canvas.ClientSize.Height - button_createCollection.Height) / 2));
    }

    #endregion

    #region tileset

    private void tileView_TileMouseDown(object sender, TileDisplay.TileDisplayArgs e)
    {
        if (e.Button != MouseButtons.Left && e.Button != MouseButtons.Right) return;
        Point p = e.TileIndexPosition;
        if (!IsTilesetBlock(p)) return;

        pivot = p;
        tileCursor = p;
        selection = new Rectangle(p.X, p.Y, 1, 1);
        canvasSelectionDrawable.Visible = false;
        tileSelectionDrawable.Rectangle = ToPixels(selection);
        tileSelectionDrawable.Visible = true;
    }

    private void tileView_TileMouseMove(object sender, TileDisplay.TileDisplayArgs e)
    {
        Point p = e.TileIndexPosition;
        if (!IsTilesetBlock(p) || p == tileCursor) return;
        tileCursor = p;

        if ((e.Button == MouseButtons.Left || e.Button == MouseButtons.Right) && pivot.X != -1 && tileSelectionDrawable.Visible)
        {
            selection = SelectionRect(pivot, p);
            tileSelectionDrawable.Rectangle = ToPixels(selection);
        }
        tileCursorDrawable.Rectangle = ToPixels(new Rectangle(p.X, p.Y, 1, 1));
        tileCursorDrawable.Visible = true;
    }

    private void tileView_TileMouseUp(object sender, TileDisplay.TileDisplayArgs e)
    {
        if ((e.Button != MouseButtons.Left && e.Button != MouseButtons.Right) || pivot.X == -1 || !tileSelectionDrawable.Visible) return;

        brush = new Block[selection.Width, selection.Height];
        for (int y = 0; y < selection.Height; y++)
        {
            for (int x = 0; x < selection.Width; x++)
            {
                ushort tile = (ushort)((selection.Y + y) * 16 + selection.X + x);
                brush[x, y] = new Block { BG0 = tile, BG1 = tile, BG2 = tile, CLP = 0 };
            }
        }
        brushFromTileset = true;
        pivot = new Point(-1, -1);
    }

    private void tileView_MouseLeave(object sender, EventArgs e)
    {
        tileCursor = new Point(-1, -1);
        tileCursorDrawable.Visible = false;
    }

    private void tileView_Scrolled(object sender, MouseEventArgs e)
    {
        if ((ModifierKeys & Keys.Control) != Keys.Control) return;
        if (e.Delta > 0) UpdateTilesetZoom(tileView.Zoom + 1);
        if (e.Delta < 0) UpdateTilesetZoom(tileView.Zoom - 1);
    }

    private void UpdateTilesetZoom(int value)
    {
        tileView.Zoom = Math.Clamp(value, 0, MaxZoom);
        button_tilesZoomIn.Enabled = tileView.Zoom < MaxZoom;
        button_tilesZoomOut.Enabled = tileView.Zoom > 0;
        label_tilesZoom.Text = $"{1 << tileView.Zoom}00%";
        tileView.Invalidate();
    }

    private void button_tilesZoomIn_Click(object sender, EventArgs e) => UpdateTilesetZoom(tileView.Zoom + 1);
    private void button_tilesZoomOut_Click(object sender, EventArgs e) => UpdateTilesetZoom(tileView.Zoom - 1);

    private bool IsTilesetBlock(Point p)
    {
        return vram != null && p.X >= 0 && p.Y >= 0 && p.X < 16 && p.Y < vram.Image.Height / 16;
    }

    #endregion

    #region layers

    private void checkBox_editBG_CheckedChanged(object sender, EventArgs e)
    {
        // only one background is edited at a time, like in the room editor
        CheckBox changed = (CheckBox)sender;
        if (!changed.Checked) return;

        foreach (CheckBox cb in new[] { checkBox_editBG0, checkBox_editBG1, checkBox_editBG2 })
        {
            if (cb != changed) cb.Checked = false;
        }
        if (changed == checkBox_editBG0) checkBox_viewBG0.Checked = true;
        if (changed == checkBox_editBG1) checkBox_viewBG1.Checked = true;
        if (changed == checkBox_editBG2) checkBox_viewBG2.Checked = true;
    }

    private void checkBox_editCLP_CheckedChanged(object sender, EventArgs e)
    {
        if (checkBox_editCLP.Checked) checkBox_viewCLP.Checked = true;
    }

    private void checkBox_view_CheckedChanged(object sender, EventArgs e)
    {
        if (loading) return;
        RenderCanvas();
    }

    #endregion

    #region collection and stamps

    private void comboBox_tileset_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (loading) return;
        byte id = (byte)comboBox_tileset.SelectedIndex;
        if (id == tilesetID) return;

        if (status.UnsavedChanges && !CheckUnsaved())
        {
            loading = true;
            comboBox_tileset.SelectedIndex = tilesetID;
            loading = false;
            return;
        }
        LoadTileset(id, 0);
    }

    private void button_createCollection_Click(object sender, EventArgs e)
    {
        StampManager.CreateCollection(tilesetID);
        working = StampManager.Get(tilesetID)!.Clone();
        working.Stamps.Add(new Stamp());
        status.ChangeMade();
        RefreshList(0);
        UpdateCollectionControls();
    }

    private void stampList_SelectedIndexChanged(object sender, EventArgs e)
    {
        LoadStamp(stampList.SelectedIndex);
    }

    private void button_add_Click(object sender, EventArgs e)
    {
        if (working == null) return;
        working.Stamps.Add(new Stamp());
        ClearUndo();
        status.ChangeMade();
        RefreshList(working.Stamps.Count - 1);
        UpdateCollectionControls();
    }

    private void button_delete_Click(object sender, EventArgs e)
    {
        if (working == null || stampIndex == -1) return;
        if (!CurrentStamp!.IsEmpty)
        {
            var result = MessageBox.Show("Delete the selected stamp?", "Delete stamp", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;
        }

        int index = stampIndex;
        working.Stamps.RemoveAt(index);
        ClearUndo();
        status.ChangeMade();
        RefreshList(Math.Min(index, working.Stamps.Count - 1));
        UpdateCollectionControls();
    }

    #endregion

    #region import and export

    private void statusButton_export_DropDownOpening(object sender, EventArgs e)
    {
        button_exportCollection.Enabled = working != null && working.Stamps.Any(s => !s.IsEmpty);
        button_exportStamp.Enabled = CurrentStamp is { IsEmpty: false };
    }

    private void button_exportCollection_Click(object sender, EventArgs e)
    {
        if (working == null) return;
        using SaveFileDialog dialog = new()
        {
            Filter = StampFile.CollectionFilter,
            FileName = $"Tileset {Hex.ToString(tilesetID)} stamps{StampFile.CollectionExtension}",
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            StampFile.ExportCollection(dialog.FileName, working.Stamps, tilesetID);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Export failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void button_exportStamp_Click(object sender, EventArgs e)
    {
        Stamp? stamp = CurrentStamp;
        if (stamp == null || stamp.IsEmpty) return;
        using SaveFileDialog dialog = new()
        {
            Filter = StampFile.StampFilter,
            FileName = $"Tileset {Hex.ToString(tilesetID)} stamp {stampIndex + 1}{StampFile.StampExtension}",
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            StampFile.ExportStamp(dialog.FileName, stamp, tilesetID);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Export failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // both entries accept either file type, the file type decides how it is imported
    private void button_importCollection_Click(object sender, EventArgs e) => ShowImportDialog(StampFile.CollectionImportFilter);
    private void button_importStamp_Click(object sender, EventArgs e) => ShowImportDialog(StampFile.StampImportFilter);

    private void ShowImportDialog(string filter)
    {
        using OpenFileDialog dialog = new()
        {
            Filter = filter,
            Multiselect = true,
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        ImportFiles(dialog.FileNames);
    }

    /// <summary>
    /// Imports stamp and collection files, the file type decides how. Single stamps are added to the collection.
    /// Collections replace the existing stamps unless the user decides to add them instead.
    /// </summary>
    private void ImportFiles(string[] paths)
    {
        (List<Stamp> stamps, bool anyCollection, List<string> errors) = ReadImportFiles(paths);

        if (errors.Count > 0)
        {
            string text = "These files could not be imported:\n\n" + string.Join("\n", errors);
            MessageBox.Show(text, "Import failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        if (stamps.Count == 0)
        {
            if (errors.Count == 0) MessageBox.Show("The selected files don't contain any stamps.", "Import", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        // a collection overwrites the existing stamps by default
        bool replace = anyCollection;
        if (anyCollection && working != null && working.Stamps.Any(s => !s.IsEmpty))
        {
            bool? answer = AskReplaceCollection();
            if (answer == null) return;
            replace = answer.Value;
        }
        AddImportedStamps(stamps, replace);
    }

    private static (List<Stamp> stamps, bool anyCollection, List<string> errors) ReadImportFiles(IEnumerable<string> paths)
    {
        List<Stamp> stamps = new();
        List<string> errors = new();
        bool anyCollection = false;
        foreach (string path in paths)
        {
            try
            {
                if (StampFile.IsCollectionFile(path))
                {
                    stamps.AddRange(StampFile.ImportCollection(path).Where(s => !s.IsEmpty));
                    anyCollection = true;
                }
                else
                {
                    Stamp stamp = StampFile.ImportStamp(path);
                    if (!stamp.IsEmpty) stamps.Add(stamp);
                }
            }
            catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException or System.Text.Json.JsonException)
            {
                string reason = ex is System.Text.Json.JsonException ? "The file is not a valid MAGE stamp." : ex.Message;
                errors.Add($"{Path.GetFileName(path)}: {reason}");
            }
        }
        return (stamps, anyCollection, errors);
    }

    /// <summary>
    /// Asks what to do with the existing stamps. Returns true to replace them, false to keep them, null to cancel.
    /// </summary>
    private bool? AskReplaceCollection()
    {
        int count = working!.Stamps.Count(s => !s.IsEmpty);
        TaskDialogCommandLinkButton replace = new("Import as new collection", $"Replaces the {count} existing stamp{(count == 1 ? "" : "s")} of this tileset.");
        TaskDialogCommandLinkButton add = new("Add to existing collection", "Keeps the existing stamps and adds the imported ones after them.");
        TaskDialogPage page = new()
        {
            Caption = "Import stamp collection",
            Heading = $"Tileset {Hex.ToString(tilesetID)} already has a stamp collection",
            Icon = TaskDialogIcon.Information,
            AllowCancel = true,
            Buttons = { replace, add, TaskDialogButton.Cancel },
            DefaultButton = replace,
        };
        TaskDialogButton result = TaskDialog.ShowDialog(this, page);
        if (result == replace) return true;
        if (result == add) return false;
        return null;
    }

    private void AddImportedStamps(List<Stamp> stamps, bool replace)
    {
        if (working == null)
        {
            StampManager.CreateCollection(tilesetID);
            working = StampManager.Get(tilesetID)!.Clone();
        }

        if (replace) working.Stamps.Clear();
        int first = working.Stamps.Count;
        working.Stamps.AddRange(stamps);

        ClearUndo();
        status.ChangeMade();
        RefreshList(first);
        UpdateCollectionControls();
    }

    #endregion

    #region saving

    private void Save()
    {
        if (working == null) return;
        StampManager.Apply(working);
        status.Save();
    }

    private void button_apply_Click(object sender, EventArgs e) => Save();

    private bool CheckUnsaved()
    {
        var result = MessageBox.Show("Do you want to apply changes to the stamps?", "Unsaved Changes", MessageBoxButtons.YesNoCancel);
        if (result == DialogResult.Cancel) return false;
        if (result == DialogResult.Yes) Save();
        return true;
    }

    private void FormStampEditor_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (status.UnsavedChanges && !CheckUnsaved()) e.Cancel = true;
    }

    private void FormStampEditor_KeyDown(object sender, KeyEventArgs e)
    {
        if (ActiveControl is ComboBox) return;

        if (e.Control && e.KeyCode == Keys.Z) { Undo(); e.Handled = true; }
        else if (e.Control && e.KeyCode == Keys.Y) { Redo(); e.Handled = true; }
        else if (e.Control && e.KeyCode == Keys.S) { Save(); e.Handled = true; }
        else if (e.KeyCode == Keys.Delete && canvasSelectionDrawable.Visible && canvas != null)
        {
            ClearBlocks(selection);
            e.Handled = true;
        }
    }

    #endregion
}
