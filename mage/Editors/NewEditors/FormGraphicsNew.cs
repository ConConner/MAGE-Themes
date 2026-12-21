using mage.Actions;
using mage.Actions.GraphicsEditor;
using mage.Bookmarks;
using mage.Controls;
using mage.Dialogs;
using mage.Theming;
using mage.Theming.CustomControls;
using mage.Utility;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Design;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Numerics;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;
using static Microsoft.WindowsAPICodePack.Shell.PropertySystem.SystemProperties.System;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace mage.Editors.NewEditors;

public partial class FormGraphicsNew : Form
{
    public static void OpenGraphicsEditor(int gfxOffset, int width, int height, int palOffset)
    {
        if (Program.LegacyEditors) new FormGraphics(FormMain.Instance, gfxOffset, width, height, palOffset).Show();
        else new FormGraphicsNew(FormMain.Instance, gfxOffset, width, height, palOffset).Show();
    }

    private enum Tool
    {
        Select,
        Pen,
        Fill,
        Eyedropper,
        Shape,
    }

    private enum Shape
    {
        Rectangle,
        Ellipse,
        Line,
    }

    [Flags]
    private enum FillRestrictions
    {
        Neighbouring = 1,
        Grid = 2
    }

    private bool init = false;

    // fields
    private FormMain main;
    private GFX loadedGFX;
    private Palette loadedPalette;
    private GenericUndoRedo UndoRedo = new GenericUndoRedo();

    private TileDisplay tileDisplay_palette;
    private DualColorBox colorDisplay;

    private GenericEditorActionGroup? latestActionGroup;

    private Point LastPixel = Point.Empty;
    private Point? SelectionPivot = null;
    private Point? MovingPivot = null;
    private bool MovingSelection = false;
    private bool ReachedMovingThreshold = false;
    private int MovingThreshold
    {
        get
        {
            if (tileDisplay_gfx.Zoom == 4) return 2;
            if (tileDisplay_gfx.Zoom == 3) return 4;
            if (tileDisplay_gfx.Zoom == 2) return 5;
            if (tileDisplay_gfx.Zoom == 1) return 6;
            return 7;
        }
    }
    private int[,]? SelectedPixels = null;

    private Status Status;
    private System.Windows.Forms.ToolTip toolTip_compressed = new();

    private FillRestrictions FillToolRestrictions = FillRestrictions.Neighbouring;

    private const string ClipboardFormat = "MageGraphicsEditor_Pixels";

    // Drawables
    private static float[] DashPattern = new float[] { 2, 3 };
    private Pen DottedPenWhite = new Pen(Color.White, 1) { DashPattern = DashPattern };
    private Pen DottedPenBlack = new Pen(Color.Black, 1) { DashPattern = DashPattern, DashOffset = 2 };
    private Drawable Selection;
    private bool SelectionVisible
    {
        get => Selection.Visible;
        set
        {
            if (Selection.Visible == value) return;
            Selection.Visible = value;

            button_copy.Enabled = value;
            button_flipH.Enabled = value;
            button_flipV.Enabled = value;
            button_rotateCW.Enabled = value;
            button_rotateCCW.Enabled = value;
            button_cut.Enabled = value;
        }
    }


    private Pen ShapePen = new Pen(Color.Aqua, 1) { DashPattern = DashPattern };
    private Drawable ShapeDrawable;
    private int[,]? ShapePixels = null; // Preview buffer of the shape being drawn, located at ShapeDrawable.Location. -1 = untouched pixel
    private int ShapeOutlineColor;
    private int ShapeFillColor;
    private int ShapeOutlineThickness => (int)numericUpDown_outlineThickness.Value;
    private bool ShapeFilled => checkBox_shapeFill.Checked;
    private CheckBox checkBox_shapeFill;
    private const int MaxOutlineThickness = 16;
    private FlatNumericUpDown numericUpDown_outlineThickness;
    private Tool? ActiveStrokeTool; // Tool that received the current mouse down, null if no stroke in progress

    private Pen GridPen = new Pen(Color.White, 1);
    private Pen PixelGridPen = new Pen(Color.Gray, 1);

    #region Properties
    private Tool SelectedTool
    {
        get;
        set
        {
            if (field == value) return;
            field = value;

            UntoggleAllTools();
            switch (value)
            {
                case Tool.Select:
                    button_toolSelect.Checked = true;
                    break;
                case Tool.Pen:
                    button_toolPen.Checked = true;
                    break;
                case Tool.Fill:
                    button_toolFill.Checked = true;
                    panel_fillSettings.Visible = true;
                    break;
                case Tool.Shape:
                    button_toolShape.Checked = true;
                    panel_shapeSettings.Visible = true;
                    break;
                case Tool.Eyedropper:
                    button_eyeDropper.Checked = true;
                    break;
            }

            // Paste selection if still there
            if (SelectedPixels is not null) PasteSelectedPixels();

            // Close any stroke still in progress (e.g. tool switched via hotkey while mouse is held)
            CloseActionGroup();
            FinishToolAction();
        }
    }
    private Shape SelectedShape
    {
        get;
        set
        {
            if (field == value) return;
            field = value;

            button_shapeRectangle.Checked = value == Shape.Rectangle;
            button_shapeEllipse.Checked = value == Shape.Ellipse;
            button_shapeLine.Checked = value == Shape.Line;

            // Lines have no inside to fill
            if (checkBox_shapeFill is not null) checkBox_shapeFill.Enabled = value != Shape.Line;
        }
    }

    private int ColorLeft
    {
        get;
        set
        {
            field = value;
            colorDisplay.ColorLeft = loadedPalette.GetOpaqueColor(0, value);
        }
    }
    private int ColorRight
    {
        get => field;
        set
        {
            field = value;
            colorDisplay.ColorRight = loadedPalette.GetOpaqueColor(0, value);
        }
    }

    private int SelectionDashOffset
    {
        get => (int)DottedPenWhite.DashOffset;
        set
        {
            DottedPenWhite.DashOffset = value;
            ShapePen.DashOffset = value;
            DottedPenBlack.DashOffset = value + 2;
        }
    }

    private int GridSize
    {
        get;
        set
        {
            if (field == value) return;
            field = value;
            tileDisplay_gfx.GridCellHeight = value;
            tileDisplay_gfx.GridCellWidth = value;
        }
    } = 8;
    private bool ShowGrid
    {
        get;
        set
        {
            if (field == value) return;
            field = value;
            HandleShowGrid();
        }
    }
    #endregion

    #region Constructor
    public FormGraphicsNew(FormMain main, int gfxOffset, int width, int height, int palOffset)
    {
        InitializeComponent();
        // Theme Switching
        ThemeSwitcher.ChangeTheme(Controls, this);
        ThemeSwitcher.InjectPaintOverrides(Controls);

        this.main = main;

        Status = new Status(statusLabel_changes, button_apply);

        init = true;
        textBox_imageOffset.Text = Hex.ToString(gfxOffset);
        textBox_palOffset.Text = Hex.ToString(palOffset);
        if (height == 0)
        {
            checkBox_compressed.Checked = true;
            // most callers pass 0 or the default of 32 here, compressed graphics only use it for display
            if (width >= numericUpDown_width.Minimum && width <= numericUpDown_width.Maximum) numericUpDown_width.Value = width;
        }
        else
        {
            numericUpDown_width.Value = width;
            numericUpDown_height.Value = height;
        }
        init = false;

        // Callers know whether their graphics are compressed, so only show what detection thinks here
        textBox_imageOffset.TextChanged += textBox_imageOffset_TextChanged;
        UpdateCompressionDetection(applyToCheckbox: false);

        // Intialize Drawables
        Selection = new Drawable(Rectangle.Empty, DottedPenWhite, 1) { Visible = false };
        Selection.DrawPens.Add(DottedPenBlack);
        tileDisplay_gfx.AddDrawable(Selection);
        ShapeDrawable = new Drawable(Rectangle.Empty, ShapePen, 1) { Visible = false };
        ShapeDrawable.DrawPens.Add(DottedPenBlack);
        tileDisplay_gfx.AddDrawable(ShapeDrawable);

        // Selection Animation
        Timer dashAnimationTimer = new Timer { Interval = 100 };
        dashAnimationTimer.Tick += (_, _) =>
        {
            SelectionDashOffset += 1;
            if (SelectionVisible) Selection.InvalidateDrawable(Selection);
            if (ShapeDrawable.Visible) ShapeDrawable.InvalidateDrawable(ShapeDrawable);
        };
        dashAnimationTimer.Start();

        //Populate toolstrip
        AddPaletteDisplay();
        AddShapeSettings();
        SelectedTool = Tool.Pen;

        LoadData();

        ColorLeft = 1;
        ColorRight = 0;
        updateZoom(1);
    }
    #endregion

    #region Base Methods
    private void LoadData()
    {
        if (Status.UnsavedChanges && !CheckUnsaved()) return;
        Status.LoadNew();
        UndoRedo = new();
        setUndoRedoButtons();

        if (!LoadPalette(0)) return;
        if (!LoadNewGFX()) return;
        DrawPalette();
        DrawGFX();
    }

    private void Save()
    {
        int prevOffset = loadedGFX.Offset;
        loadedGFX.Write(ROM.Stream, false);

        FormMain.UpdateEditors();
        Status.Save();

        numericUpDown_height.Value = Math.Min(loadedGFX.height, 32);

        DrawGFX();

        if (prevOffset != loadedGFX.Offset)
        {
            init = true;
            textBox_imageOffset.Text = Hex.ToString(loadedGFX.Offset);
            init = false;
            if (
                MessageBox.Show(
                    "The graphics need to be repointed.\n\nDo you want to save the new location as a Bookmark?",
                    "Repointing required", MessageBoxButtons.YesNo, MessageBoxIcon.Information
                )
                == DialogResult.Yes
                && BookmarkManager.RepointedDataCreateBookmark(prevOffset, loadedGFX.Offset)
            ) return;

            string message = "Graphics were repointed to " + Hex.ToString(loadedGFX.Offset);
            MessageBox.Show(message, "Repointed Graphics", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    /// <summary>
    /// Prompts the user if they want to save the current changes or cancel.
    /// </summary>
    /// <returns>False if cancelled. True for other options. Saves if yes is clicked</returns>
    private bool CheckUnsaved()
    {
        DialogResult result = MessageBox.Show("Do you want to save changes to Graphics?",
            "Unsaved Changes", MessageBoxButtons.YesNoCancel);
        if (result == DialogResult.Cancel) return false;
        if (result == DialogResult.Yes) Save();
        return true;
    }

    private void AddPaletteDisplay()
    {
        tileDisplay_palette = new() { TileSize = 17 }; // Displays palette
        tileDisplay_palette.TileMouseDown += TileDisplay_palette_TileMouseDown;
        colorDisplay = new(); // Displays selected colors

        var paletteHost = new ToolStripControlHost(tileDisplay_palette)
        {
            AutoSize = false,
            Size = new Size(16 * 16 + 17, 22)
        };
        toolStrip_palette.Items.Insert(toolStrip_palette.Items.IndexOf(button_increasePalette), paletteHost);

        var colorHost = new ToolStripControlHost(colorDisplay);
        toolStrip_palette.Items.Insert(0, colorHost);
    }

    private void AddShapeSettings()
    {
        checkBox_shapeFill = new()
        {
            Text = "Fill",
            AutoSize = true,
            Checked = true,
        };
        ThemeSwitcher.ChangeTheme(checkBox_shapeFill);
        checkBox_shapeFill.Paint += ThemeSwitcher.DrawCheckBox; // InjectPaintOverrides already ran before this control existed

        // The host stretches the checkbox to the strip height minus its margin, and DrawCheckBox paints at the top.
        // Top margin 4 places it at the same height as the checkboxes in panel_fillSettings (Y = 4 in a 25px panel)
        var fillHost = new ToolStripControlHost(checkBox_shapeFill) { Margin = new Padding(3, 4, 0, 2) };
        toolStrip_shape.Items.Insert(toolStrip_shape.Items.IndexOf(label_outlineThickness), fillHost);

        numericUpDown_outlineThickness = new()
        {
            Width = 40,
            Minimum = 0,
            Maximum = MaxOutlineThickness,
            Value = 1,
        };
        ThemeSwitcher.ChangeTheme(numericUpDown_outlineThickness);

        var thicknessHost = new ToolStripControlHost(numericUpDown_outlineThickness) { ToolTipText = "Outline Thickness" };
        toolStrip_shape.Items.Add(thicknessHost);
    }

    private Rectangle GetRectangleFromPoints(Point p1, Point p2, bool alignToGrid = false)
    {
        int left = Math.Min(p1.X, p2.X);
        int top = Math.Min(p1.Y, p2.Y);
        int right = Math.Max(p1.X, p2.X) + 1;
        int bottom = Math.Max(p1.Y, p2.Y) + 1;

        if (alignToGrid)
        {
            const int grid = 8;
            left = MathFunctions.FloorTo(left, grid);
            top = MathFunctions.FloorTo(top, grid);
            right = MathFunctions.CeilTo(right, grid);
            bottom = MathFunctions.CeilTo(bottom, grid);
        }

        return new Rectangle(left, top, right - left, bottom - top);
    }

    private bool IsInSelection(Point p)
    {
        // Return true if no selection, since everything is "in" the selection
        if (!SelectionVisible) return true;
        return Selection.Rectangle.Contains(p);
    }

    private void HandleShowGrid()
    {
        if (!ShowGrid)
        {
            tileDisplay_gfx.ShowGrid = false;
            return;
        }

        if (GridSize == 1 && tileDisplay_gfx.Zoom <= 1) tileDisplay_gfx.ShowGrid = false;
        else tileDisplay_gfx.ShowGrid = true;
    }
    #endregion

    #region General Events
    private void button_load_Click(object sender, EventArgs e) => LoadData();

    private void button_apply_Click(object sender, EventArgs e) => Save();

    private void FormGraphicsNew_KeyDown(object sender, KeyEventArgs e)
    {
        switch (e.KeyCode)
        {
            case Keys.B:
                button_toolPen_Click(this, e);
                break;

            case Keys.S:
                if (ModifierKeys == Keys.Control)
                {
                    Save();
                    break;
                }
                button_toolShape_Click(this, e);
                break;

            case Keys.C:
                if (ModifierKeys == Keys.Control)
                {
                    Copy();
                    break;
                }
                button_eyeDropper_Click(this, e);
                break;

            case Keys.V:
                if (ModifierKeys == Keys.Control)
                {
                    Paste(true);
                    break;
                }
                break;

            case Keys.M:
                button_toolSelect_Click(this, e);
                break;

            case Keys.F:
                button_toolFill_Click(this, e);
                break;

            case Keys.Z:
                if (ModifierKeys == (Keys.Control | Keys.Shift))
                {
                    if (!UndoRedo.CanRedo) break;
                    Redo();
                    break;
                }
                else if (ModifierKeys == Keys.Control)
                {
                    if (!UndoRedo.CanUndo) break;
                    Undo();
                    break;
                }
                break;

            case Keys.X:
                if (ModifierKeys != Keys.Control) break;
                Cut();
                break;

            case Keys.Back:
            case Keys.Delete:
                Delete();
                break;

        }
    }

    private void FormGraphicsNew_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (!Status.UnsavedChanges || CheckUnsaved()) return;
        e.Cancel = true;
    }
    #endregion

    #region Tools
    private void button_toolSelect_Click(object sender, EventArgs e) => SelectedTool = Tool.Select;
    private void button_toolPen_Click(object sender, EventArgs e) => SelectedTool = Tool.Pen;
    private void button_toolFill_Click(object sender, EventArgs e) => SelectedTool = Tool.Fill;
    private void button_toolShape_Click(object sender, EventArgs e) => SelectedTool = Tool.Shape;
    private void button_eyeDropper_Click(object sender, EventArgs e) => SelectedTool = Tool.Eyedropper;

    private void UntoggleAllTools()
    {
        button_toolSelect.Checked = false;
        button_toolPen.Checked = false;
        button_toolFill.Checked = false;
        button_toolShape.Checked = false;
        button_eyeDropper.Checked = false;

        panel_fillSettings.Visible = false;
        panel_shapeSettings.Visible = false;
    }

    // Tool Settings
    private void checkBox_neighbouring_CheckedChanged(object sender, EventArgs e) => SetFillFlags();
    private void checkBox_gridFill_CheckedChanged(object sender, EventArgs e) => SetFillFlags();

    private void SetFillFlags()
    {
        FillToolRestrictions = 0;
        if (checkBox_neighbouring.Checked) FillToolRestrictions |= FillRestrictions.Neighbouring;
        if (checkBox_gridFill.Checked) FillToolRestrictions |= FillRestrictions.Grid;
    }

    private void button_shapeRectangle_Click(object sender, EventArgs e) => SelectedShape = Shape.Rectangle;
    private void button_shapeEllipse_Click(object sender, EventArgs e) => SelectedShape = Shape.Ellipse;
    private void button_shapeLine_Click(object sender, EventArgs e) => SelectedShape = Shape.Line;
    #endregion

    #region Toolbar (other)
    private void button_grid_ButtonClick(object sender, EventArgs e)
    {
        ShowGrid = !ShowGrid;
        HandleShowGrid();
    }

    private void button_pixelGrid_Click(object sender, EventArgs e)
    {
        button_tileGrid.Checked = false;
        button_pixelGrid.Checked = true;
        GridSize = 1;
        tileDisplay_gfx.GridPen = PixelGridPen;
        HandleShowGrid();
    }

    private void button_tileGrid_Click(object sender, EventArgs e)
    {
        button_pixelGrid.Checked = false;
        button_tileGrid.Checked = true;
        GridSize = 8;
        tileDisplay_gfx.GridPen = GridPen;
        HandleShowGrid();
    }
    #endregion

    #region Undo Redo
    public void AddAction(GenericEditorAction a)
    {
        UndoRedo.AddActionWithoutDo(a);
        setUndoRedoButtons();

        Status.ChangeMade();
    }

    private void DiscardSelection()
    {
        if (SelectedPixels is null) return;
        if (latestActionGroup?.ActionCount == 1) latestActionGroup.Undo();
        latestActionGroup = null;
        SelectedPixels = null;
        SelectionVisible = false;
    }

    private void Undo()
    {
        DiscardSelection();
        FinishToolAction();
        UndoRedo.Undo();
        setUndoRedoButtons();
        Status.ChangeMade();
    }

    private void Redo()
    {
        DiscardSelection();
        FinishToolAction();
        UndoRedo.Redo();
        setUndoRedoButtons();
        Status.ChangeMade();
    }

    private void PopulateUndoRedoList(ToolStripSplitButton button, DropOutStack<GenericEditorAction> stack)
    {
        int count = Math.Min(16, stack.Count);
        int lastIndex = stack.Count - 1;

        button.DropDownItems.Clear();
        for (int i = 0; i < count; i++)
        {
            ToolStripMenuItem item = new ToolStripMenuItem();
            item.Tag = i + 1;
            item.Text = stack[lastIndex - i].ActionText;
            button.DropDownItems.Add(item);
        }
    }

    private void setUndoRedoButtons()
    {
        button_undo.Enabled = UndoRedo.CanUndo;
        button_redo.Enabled = UndoRedo.CanRedo;
        if (loadedGFX is not null) DrawGFX();
    }

    private void button_undo_ButtonClick(object sender, EventArgs e) => Undo();

    private void button_redo_ButtonClick(object sender, EventArgs e) => Redo();

    private void button_undo_DropDownOpening(object sender, EventArgs e) => PopulateUndoRedoList(button_undo, UndoRedo.UndoStack);

    private void button_redo_DropDownOpening(object sender, EventArgs e) => PopulateUndoRedoList(button_redo, UndoRedo.RedoStack);

    private void button_undo_DropDownItemClicked(object sender, ToolStripItemClickedEventArgs e)
    {
        int num = (int)e.ClickedItem.Tag;
        for (int i = 0; i < num; i++) Undo();
    }

    private void button_redo_DropDownItemClicked(object sender, ToolStripItemClickedEventArgs e)
    {
        int num = (int)e.ClickedItem.Tag;
        for (int i = 0; i < num; i++) Redo();
    }
    #endregion

    #region GFX
    private bool LoadNewGFX()
    {
        int offset;
        try
        {
            offset = Hex.ToInt(textBox_imageOffset.Text);
        }
        catch (Exception ex)
        {
            MessageBox.Show("The offset entered was not valid.\n\n" + ex.GetType().ToString() + '\n'
                        + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
        int width = (int)numericUpDown_width.Value;

        if (checkBox_compressed.Checked)
        {
            GFX? compressed = GFX.TryLoadCompressed(ROM.Stream, offset, width);
            if (compressed is null)
            {
                MessageBox.Show("There are no compressed graphics at the given offset.",
                    "Compressed graphics error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            loadedGFX = compressed;
        }
        else
        {
            int height = (int)numericUpDown_height.Value;
            loadedGFX = new GFX(ROM.Stream, offset, width, height);
        }

        button_resize.Visible = loadedGFX.Compressed;
        statusLabel_changes.Text = "";
        return true;
    }

    private void button_resize_Click(object sender, EventArgs e)
    {
        if (loadedGFX is null || !loadedGFX.Compressed) return;

        using GraphicsResizeDialog dialog = new(loadedGFX.TileCount, loadedGFX.width);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        if (dialog.TileCount == loadedGFX.TileCount) return;

        // Finish anything in progress, the selection might not fit into the new size
        if (SelectedPixels is not null) PasteSelectedPixels();
        CloseActionGroup();
        FinishToolAction();
        SelectionVisible = false;

        var resizeAction = new ResizeGraphicsAction(loadedGFX, dialog.TileCount);
        resizeAction.Do();
        AddAction(resizeAction);
        DrawGFX();
    }

    private void DrawGFX()
    {
        Bitmap gfxBitmap = loadedGFX.Draw4bpp(loadedPalette, 0, true);
        if (SelectedPixels is not null) Draw.Draw4bppOntoBitmap(gfxBitmap, Selection.Location, SelectedPixels);
        if (ShapePixels is not null) Draw.Draw4bppOntoBitmap(gfxBitmap, ShapeDrawable.Location, ShapePixels);

        tileDisplay_gfx.TileImage = gfxBitmap;
        statusLabel_size.Text = tileDisplay_gfx.TileImage.Width + " x " + tileDisplay_gfx.TileImage.Height;
    }

    private void DoDrawPixel(Point p, int palIndex)
    {
        if (!IsInSelection(p)) return;
        var drawAction = new EditPixelAction(loadedGFX, p, palIndex);
        drawAction.Do();
        if (latestActionGroup != null) latestActionGroup.AddAction(drawAction);
        DrawGFX();
    }

    private void checkBox_compressed_CheckedChanged(object sender, EventArgs e)
    {
        numericUpDown_height.Enabled = !checkBox_compressed.Checked;
    }

    private void textBox_imageOffset_TextChanged(object? sender, EventArgs e)
    {
        if (init) return;
        UpdateCompressionDetection(applyToCheckbox: true);
    }

    /// <summary>
    /// Checks whether the graphics offset points to valid LZ77 compressed graphics and shows the result in the checkbox tooltip.
    /// Uncompressed data can look compressed by chance, so the checkbox stays editable as an override.
    /// </summary>
    /// <param name="applyToCheckbox">Also tick / untick the checkbox to match the detection</param>
    private void UpdateCompressionDetection(bool applyToCheckbox)
    {
        int offset;
        try { offset = Hex.ToInt(textBox_imageOffset.Text); }
        catch
        {
            toolTip_compressed.SetToolTip(checkBox_compressed, "");
            return; // Offset still being typed
        }

        bool detected = GFX.TryLoadCompressed(ROM.Stream, offset) is not null;
        toolTip_compressed.SetToolTip(checkBox_compressed, detected
            ? "Detected as LZ77 compressed graphics"
            : "Not detected as compressed graphics");

        if (applyToCheckbox) checkBox_compressed.Checked = detected;
    }

    // Editing functions
    private void PickColor(TileDisplay.TileDisplayArgs e)
    {
        int pixel = loadedGFX.GetPixel(e.PixelPosition);
        if (pixel == -1) return;
        if (e.Button == MouseButtons.Left) ColorLeft = pixel;
        if (e.Button == MouseButtons.Right) ColorRight = pixel;
    }

    private void HandlePen(TileDisplay.TileDisplayArgs e)
    {
        if (e.Button == MouseButtons.Left) DoDrawPixel(e.PixelPosition, ColorLeft);
        if (e.Button == MouseButtons.Right) DoDrawPixel(e.PixelPosition, ColorRight);
    }

    private void CloseActionGroup()
    {
        // Finalise Action Group
        if (latestActionGroup != null && latestActionGroup.ActionCount > 0) AddAction(latestActionGroup);
        latestActionGroup = null;
    }

    private void FinishToolAction()
    {
        // Clear variables
        SelectionPivot = null;
        MovingPivot = null;
        MovingSelection = false;
        ReachedMovingThreshold = false;
        ActiveStrokeTool = null;
        ShapeDrawable.Visible = false;

        // Remove shape preview if one was still showing
        if (ShapePixels is not null)
        {
            ShapePixels = null;
            if (loadedGFX is not null) DrawGFX();
        }
    }

    /// <summary>
    /// Check whether each pixel is within the selected shape and adds it to the preview buffer.
    /// Pixels within <see cref="ShapeOutlineThickness"/> of the shape's edge get the outline color, the rest the fill color.
    /// Pixels the shape does not touch (or that lie outside the current selection) are -1.
    /// If <see cref="ShapeFilled"/> is off, the fill area is -1 as well so the existing pixels stay untouched.
    /// </summary>
    private int[,] BuildShapePixels(Rectangle bounds, int outlineColor, int fillColor)
    {
        int w = bounds.Width;
        int h = bounds.Height;

        // Mask of all pixels inside the shape
        bool[,] shape = new bool[w, h];
        double rx = w / 2.0; // Radii of the ellipse inscribed in the bounds
        double ry = h / 2.0;
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                switch (SelectedShape)
                {
                    case Shape.Rectangle:
                        shape[x, y] = true;
                        break;
                    case Shape.Ellipse:
                        // Pixel belongs to the ellipse if its center lies inside it
                        double dx = (x + 0.5 - rx) / rx;
                        double dy = (y + 0.5 - ry) / ry;
                        shape[x, y] = dx * dx + dy * dy <= 1.0;
                        break;
                }
            }
        }

        // Erode the shape once per outline pixel; whatever survives is the fill.
        // Eroding with 4-neighbours keeps a thickness of 1 as a thin, 8-connected line.
        bool[,] fill = (bool[,])shape.Clone();
        for (int i = 0; i < ShapeOutlineThickness; i++)
        {
            bool[,] eroded = new bool[w, h];
            for (int y = 1; y < h - 1; y++)
                for (int x = 1; x < w - 1; x++)
                    eroded[x, y] = fill[x, y] && fill[x - 1, y] && fill[x + 1, y] && fill[x, y - 1] && fill[x, y + 1];
            fill = eroded;
        }

        int[,] pixels = new int[w, h];
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                Point p = new(bounds.X + x, bounds.Y + y);
                if (!shape[x, y] || !IsInSelection(p)) pixels[x, y] = -1;
                else if (!fill[x, y]) pixels[x, y] = outlineColor;
                else pixels[x, y] = ShapeFilled ? fillColor : -1;
            }
        }

        return pixels;
    }

    private int LineThickness => Math.Max(1, ShapeOutlineThickness);

    /// <summary>
    /// Gets the range [lo, hi) a line covers on one axis. With <paramref name="snap"/>, an axis the line extends along
    /// is expanded to full tiles. Ranges narrower than the line thickness are widened around the line so it isn't cut off.
    /// </summary>
    private static (int lo, int hi) GetLineAxisRange(int a, int b, bool snap, int thickness)
    {
        int lo = Math.Min(a, b);
        int hi = Math.Max(a, b) + 1;
        if (snap && a != b) // Straight lines stay on their pixel row / column
        {
            lo = MathFunctions.FloorTo(lo, 8);
            hi = MathFunctions.CeilTo(hi, 8);
        }
        if (hi - lo < thickness)
        {
            lo -= (thickness - (hi - lo)) / 2;
            hi = lo + thickness;
        }
        return (lo, hi);
    }

    private Rectangle GetLineBounds(Point start, Point end, bool snap)
    {
        var (left, right) = GetLineAxisRange(start.X, end.X, snap, LineThickness);
        var (top, bottom) = GetLineAxisRange(start.Y, end.Y, snap, LineThickness);
        return new Rectangle(left, top, right - left, bottom - top);
    }

    /// <summary>
    /// Rasterizes a line from the corner of <paramref name="bounds"/> on <paramref name="start"/>'s side to the opposite corner,
    /// with a square brush of <see cref="LineThickness"/>. The brush never leaves the bounds. Untouched pixels are -1.
    /// </summary>
    private int[,] BuildLinePixels(Rectangle bounds, Point start, Point end, int color)
    {
        int brush = LineThickness;
        int[,] pixels = new int[bounds.Width, bounds.Height];
        for (int y = 0; y < bounds.Height; y++)
            for (int x = 0; x < bounds.Width; x++)
                pixels[x, y] = -1;

        // Top left of the brush travels between these, relative to the bounds
        bool right = end.X >= start.X;
        bool down = end.Y >= start.Y;
        Point from = new(right ? 0 : bounds.Width - brush, down ? 0 : bounds.Height - brush);
        Point to = new(right ? bounds.Width - brush : 0, down ? bounds.Height - brush : 0);

        // Bresenham
        int dx = Math.Abs(to.X - from.X);
        int dy = -Math.Abs(to.Y - from.Y);
        int sx = from.X < to.X ? 1 : -1;
        int sy = from.Y < to.Y ? 1 : -1;
        int err = dx + dy;
        Point p = from;
        while (true)
        {
            // Stamp the brush
            for (int by = 0; by < brush; by++)
            {
                for (int bx = 0; bx < brush; bx++)
                {
                    int x = p.X + bx;
                    int y = p.Y + by;
                    if (IsInSelection(new Point(bounds.X + x, bounds.Y + y))) pixels[x, y] = color;
                }
            }

            if (p == to) break;
            int e2 = 2 * err;
            if (e2 >= dy) { err += dy; p.X += sx; }
            if (e2 <= dx) { err += dx; p.Y += sy; }
        }

        return pixels;
    }

    /// <summary>
    /// Snaps <paramref name="end"/> so the line from <paramref name="start"/> is horizontal, vertical or at 45°
    /// </summary>
    private static Point SnapLineEnd(Point start, Point end)
    {
        int dx = end.X - start.X;
        int dy = end.Y - start.Y;
        int adx = Math.Abs(dx);
        int ady = Math.Abs(dy);

        // tan(22.5°) ~ 0.414 is the boundary between snapping straight and snapping diagonal
        if (ady * 1000 <= adx * 414) return new(end.X, start.Y);
        if (adx * 1000 <= ady * 414) return new(start.X, end.Y);

        int length = Math.Max(adx, ady);
        return new(start.X + Math.Sign(dx) * length, start.Y + Math.Sign(dy) * length);
    }

    /// <summary>
    /// Grows the shorter side of <paramref name="r"/> to match the longer one.
    /// The side the shape was started from stays fixed, so the square grows toward <paramref name="end"/>.
    /// </summary>
    private static Rectangle MakeSquare(Rectangle r, Point start, Point end)
    {
        int size = Math.Max(r.Width, r.Height);
        int x = end.X >= start.X ? r.Left : r.Right - size;
        int y = end.Y >= start.Y ? r.Top : r.Bottom - size;
        return new Rectangle(x, y, size, size);
    }

    /// <param name="shift">Snaps shapes to the tile grid</param>
    /// <param name="ctrl">Makes rectangles / ellipses square / circular and snaps lines to 45° steps</param>
    private void UpdateShapePreview(Point start, Point end, bool shift, bool ctrl)
    {
        if (SelectedShape == Shape.Line)
        {
            if (ctrl) end = SnapLineEnd(start, end);
            Rectangle bounds = GetLineBounds(start, end, shift);
            // Grid snapping can make a 45° line's bounds uneven, square them again so the angle holds
            bool diagonal = start.X != end.X && start.Y != end.Y;
            if (ctrl && diagonal) bounds = MakeSquare(bounds, start, end);
            ShapeDrawable.Rectangle = bounds;
            ShapePixels = BuildLinePixels(bounds, start, end, ShapeOutlineColor);
        }
        else
        {
            Rectangle bounds = GetRectangleFromPoints(start, end, shift);
            // Squaring after grid alignment keeps both sides multiples of 8
            if (ctrl) bounds = MakeSquare(bounds, start, end);
            ShapeDrawable.Rectangle = bounds;
            ShapePixels = BuildShapePixels(bounds, ShapeOutlineColor, ShapeFillColor);
        }
        DrawGFX();
    }

    private void HandleFill(TileDisplay.TileDisplayArgs e)
    {
        var FillDictionary = new Dictionary<Point, int>();
        int oldPalIndex = loadedGFX.GetPixel(e.PixelPosition);
        int newPalIndex = e.Button == MouseButtons.Left ? ColorLeft : ColorRight;
        if (oldPalIndex == newPalIndex) return;

        bool neighbouring = FillToolRestrictions.HasFlag(FillRestrictions.Neighbouring);
        RunFloodFill(e.PixelPosition, FillDictionary, oldPalIndex, newPalIndex, neighbouring);

        if (FillDictionary.Count == 0) return;
        var fillAction = new FillAreaAction(loadedGFX, FillDictionary);
        fillAction.Do();
        AddAction(fillAction);
        DrawGFX();
    }

    private bool IsFillablePixel(Point p, Dictionary<Point, int> alreadyFilled, int oldPalIndex, Point tile, bool neighbouring)
    {
        if (p.X < 0 || p.Y < 0 || p.X >= loadedGFX.width * 8 || p.Y >= loadedGFX.height * 8) return false;
        if (!IsInSelection(p)) return false;
        if (alreadyFilled.ContainsKey(p)) return false;

        int currentIndex = loadedGFX.GetPixel(p);
        if (currentIndex == -1) return false;
        if (neighbouring && currentIndex != oldPalIndex) return false;

        if (FillToolRestrictions.HasFlag(FillRestrictions.Grid) && ShowGrid && GridSize == 8)
            if (p.X / 8 != tile.X || p.Y / 8 != tile.Y) return false;
        return true;
    }

    private void RunFloodFill(Point startPixel, Dictionary<Point, int> alreadyFilled, int oldPalIndex, int newPalIndex, bool neighbouring = true)
    {
        Queue<Point> pixels = new Queue<Point>();
        pixels.Enqueue(startPixel);
        Point tile = new(startPixel.X / 8, startPixel.Y / 8);

        while (pixels.Count > 0)
        {
            Point p = pixels.Dequeue();

            if (!IsFillablePixel(p, alreadyFilled, oldPalIndex, tile, neighbouring)) continue;

            // This is all code for a stupid workaround with global fill
            int oldColor = loadedGFX.GetPixel(p);
            if (loadedGFX.GetPixel(p) == oldPalIndex) alreadyFilled[p] = newPalIndex;
            else alreadyFilled[p] = oldColor;

            pixels.Enqueue(new Point(p.X + 1, p.Y));
            pixels.Enqueue(new Point(p.X - 1, p.Y));
            pixels.Enqueue(new Point(p.X, p.Y + 1));
            pixels.Enqueue(new Point(p.X, p.Y - 1));
        }
    }

    private int[,] EjectPixels(Rectangle region)
    {
        DrawAreaAction clearAreaAction = new(loadedGFX, region, 0); // Fills the region with pal0 (placeholder for transparent color)
        clearAreaAction.Do();
        if (latestActionGroup is not null) latestActionGroup.AddAction(clearAreaAction);
        DrawGFX();
        return clearAreaAction.GetOldData(); // The fill replaces the data in the action with the old pixels
    }

    private DrawAreaAction PastePixels(Point point, int[,] pixels)
    {
        DrawAreaAction pasteAreaAction = new(loadedGFX, point, pixels);
        pasteAreaAction.Do();
        if (latestActionGroup is not null) latestActionGroup.AddAction(pasteAreaAction);
        CloseActionGroup();
        DrawGFX();
        return pasteAreaAction;
    }

    private void PasteSelectedPixels()
    {
        if (SelectedPixels is null) return;
        PastePixels(Selection.Location, (int[,])SelectedPixels.Clone());
        SelectedPixels = null;
        //DrawGFX();
    }


    // Editing Events
    private void tileDisplay_gfx_TileMouseDown(object sender, mage.Controls.TileDisplay.TileDisplayArgs e)
    {
        if (e.Button != MouseButtons.Left && e.Button != MouseButtons.Right) return;

        bool shift = ModifierKeys == Keys.Shift;

        // Eyedropper quick pick
        if (ModifierKeys == Keys.Alt)
        {
            PickColor(e);
            return;
        }

        ActiveStrokeTool = SelectedTool;
        switch (SelectedTool)
        {
            case Tool.Pen:

                // Place Pixels
                latestActionGroup = new GenericEditorActionGroup();
                HandlePen(e);
                break;

            case Tool.Select:

                SelectionPivot = shift ? e.TilePixelPosition : e.PixelPosition;

                // Check if pressing in already existing selection to start a move
                if (SelectionVisible && Selection.Rectangle.Contains(e.PixelPosition))
                {
                    MovingSelection = true;
                    MovingPivot = Selection.Location;
                }
                // Clicking outside of existing selection or creating new one
                else
                {
                    // Placing moved selection if moved
                    if (SelectedPixels is not null) PasteSelectedPixels();

                    SelectionVisible = !SelectionVisible; // Deselct Selection or start new
                    Rectangle r = shift ? new(e.TilePixelPosition, new(8, 8)) : new(e.PixelPosition, new(1, 1));
                    Selection.Rectangle = r;
                }
                break;

            case Tool.Fill:
                HandleFill(e);
                break;

            case Tool.Shape:

                SelectionPivot = e.PixelPosition;
                // Primary color outlines, secondary color fills. Right click swaps them
                bool left = e.Button == MouseButtons.Left;
                ShapeOutlineColor = left ? ColorLeft : ColorRight;
                ShapeFillColor = left ? ColorRight : ColorLeft;
                ShapeDrawable.Visible = true;
                UpdateShapePreview(e.PixelPosition, e.PixelPosition, false, false);
                break;
            case Tool.Eyedropper:

                PickColor(e);
                break;
        }
    }

    private void tileDisplay_gfx_TileMouseMove(object sender, mage.Controls.TileDisplay.TileDisplayArgs e)
    {
        // Only Update if moved to a new pixel
        Rectangle bounds = new(0, 0, tileDisplay_gfx.TileImage.Width, tileDisplay_gfx.TileImage.Height);
        if (e.PixelPosition == LastPixel || !bounds.Contains(e.PixelPosition)) return;
        LastPixel = e.PixelPosition;

        // Update coords label
        string coordX = Hex.ToString(e.PixelPosition.X);
        string coordY = Hex.ToString(e.PixelPosition.Y);
        statusLabel_coor.Text = $"({coordX}, {coordY})";

        bool shift = ModifierKeys == Keys.Shift;

        if (e.Button != MouseButtons.Left && e.Button != MouseButtons.Right) return;
        if (ModifierKeys == Keys.Alt) return;

        // Ignore movement that didn't start with a mouse down on the current tool
        if (ActiveStrokeTool != SelectedTool) return;

        switch (SelectedTool)
        {
            case Tool.Pen:
                HandlePen(e);
                break;

            case Tool.Select:
                if (SelectionPivot == null) break;

                // Moving Selection
                if (MovingSelection && MovingPivot is not null)
                {
                    Size movingDiff = new(e.PixelPosition.X - SelectionPivot.Value.X, e.PixelPosition.Y - SelectionPivot.Value.Y);
                    bool pastThreshold = (Math.Abs(movingDiff.Width) > MovingThreshold || Math.Abs(movingDiff.Height) > MovingThreshold);

                    if (!ReachedMovingThreshold && pastThreshold && SelectedPixels is null) // This should ideally only trigger once
                    {
                        ReachedMovingThreshold = true;
                        latestActionGroup = new("Move");
                        SelectedPixels = EjectPixels(Selection.Rectangle);
                    }
                    if (ReachedMovingThreshold || SelectedPixels is not null)
                    {
                        ReachedMovingThreshold = true;

                        // Align to grid if shifting
                        Point moved = MovingPivot.Value + movingDiff;
                        Point final = shift ? new(moved.X / 8 * 8, moved.Y / 8 * 8) : moved;

                        Selection.Rectangle = new(final, Selection.Rectangle.Size);
                        DrawGFX(); // Redrawing to show Preview
                    }
                }
                // Selecting
                else
                {
                    SelectionVisible = true;
                    Selection.Rectangle = GetRectangleFromPoints(SelectionPivot.Value, e.PixelPosition, shift);
                }
                break;

            case Tool.Fill:
                break;

            case Tool.Shape:

                if (SelectionPivot == null) break;
                // Shift and Ctrl can be combined here, so check the flags instead of an exact match
                UpdateShapePreview(SelectionPivot.Value, e.PixelPosition,
                    ModifierKeys.HasFlag(Keys.Shift), ModifierKeys.HasFlag(Keys.Control));
                break;
        }
    }

    private void tileDisplay_gfx_TileMouseUp(object sender, mage.Controls.TileDisplay.TileDisplayArgs e)
    {
        // Only finish an action if the mouse down started it with the current tool.
        // Otherwise (alt-click, tool switched mid-drag, stray mouse up) stale state could be committed.
        if (ActiveStrokeTool != SelectedTool)
        {
            FinishToolAction();
            return;
        }

        switch (SelectedTool)
        {
            case Tool.Pen:
                CloseActionGroup();
                break;
            case Tool.Select:
                // Check if we want to deselect if clicked in selection but not moved
                if (!MovingSelection || ReachedMovingThreshold) break;
                if (SelectedPixels is not null) PasteSelectedPixels();

                SelectionVisible = false;
                break;

            case Tool.Fill:
                break;
            case Tool.Shape:
                if (SelectionPivot is null || ShapePixels is null) break;

                // Commit exactly what the preview shows
                int[,] shapePixels = ShapePixels;
                Point shapeLocation = ShapeDrawable.Location;
                ShapePixels = null;

                bool anyPixel = false;
                foreach (int px in shapePixels) if (px >= 0) { anyPixel = true; break; }
                if (!anyPixel)
                {
                    DrawGFX();
                    break;
                }

                var shapeAction = new DrawAreaAction(loadedGFX, shapeLocation, shapePixels, SelectedShape.ToString());
                AddAction(shapeAction);
                shapeAction.Do();
                DrawGFX();
                break;
        }

        FinishToolAction();
    }
    #endregion

    #region Palette
    private bool LoadPalette(int diff)
    {
        try
        {
            int offset = Hex.ToInt(textBox_palOffset.Text);
            if (diff != 0)
            {
                offset += diff;
                init = true;
                textBox_palOffset.Text = Hex.ToString(offset);
                init = false;
            }

            loadedPalette = new Palette(ROM.Stream, offset, 1);
        }
        catch (Exception ex)
        {
            return false;
        }
        return true;
    }

    private void DrawPalette()
    {
        tileDisplay_palette.TileImage = loadedPalette.Draw(16, 0, 1, gridColorArgb: 0);
        ColorLeft = ColorLeft;
        ColorRight = ColorRight;
    }

    private void textBox_palOffset_TextChanged(object sender, EventArgs e)
    {
        if (init) return;
        if (LoadPalette(0))
        {
            DrawPalette();
            DrawGFX();
        }
    }

    private void TileDisplay_palette_TileMouseDown(object? sender, TileDisplay.TileDisplayArgs e)
    {
        int palIndex = e.TileIndexPosition.X;
        if (e.Button == MouseButtons.Left) ColorLeft = palIndex;
        else if (e.Button == MouseButtons.Right) ColorRight = palIndex;
    }

    private void button_increasePalette_Click(object sender, EventArgs e)
    {
        LoadPalette(32);
        DrawPalette();
        DrawGFX();
    }

    private void button_decreasePalette_Click(object sender, EventArgs e)
    {
        LoadPalette(-32);
        DrawPalette();
        DrawGFX();
    }


    private void button_editPal_Click(object sender, EventArgs e)
    {
        try
        {
            int offset = Hex.ToInt(textBox_palOffset.Text);

            FormPaletteNew.OpenPaletteEditor(offset, 1);
        }
        catch (Exception ex)
        {
            MessageBox.Show("The offset entered was not valid.\n\n" + ex.GetType().ToString() + '\n'
                    + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
    #endregion

    #region Zoom
    const int maxZoom = 4;

    private void button_imageZoomIn_Click(object sender, EventArgs e) => updateZoom(tileDisplay_gfx.Zoom + 1);
    private void button_imageZoomOut_Click(object sender, EventArgs e) => updateZoom(tileDisplay_gfx.Zoom - 1);

    private void tileDisplay_gfx_Scrolled(object sender, MouseEventArgs e)
    {
        if ((ModifierKeys & Keys.Control) == Keys.Control)
        {
            if (e.Delta > 0) updateZoom(tileDisplay_gfx.Zoom + 1);
            if (e.Delta < 0) updateZoom(tileDisplay_gfx.Zoom - 1);
        }
    }

    private void updateZoom(int value)
    {
        tileDisplay_gfx.Zoom = Math.Clamp(value, 0, maxZoom);
        button_imageZoomIn.Enabled = tileDisplay_gfx.Zoom < maxZoom;
        button_imageZoomOut.Enabled = tileDisplay_gfx.Zoom > 0;
        label_imageZoom.Text = $"{1 << tileDisplay_gfx.Zoom}00%";

        // Grid logic
        HandleShowGrid();
    }
    #endregion

    #region Import/Export

    private void ImportPalette(PalFileType type)
    {
        OpenFileDialog import = new OpenFileDialog();
        import.Filter = FormPalette.GetFileFilter(type);
        if (import.ShowDialog() == DialogResult.OK)
        {
            loadedPalette.Import(import.FileName, type);
            loadedPalette.Write(ROM.Stream);
            DrawPalette();
        }
    }

    private void ExportPalette(PalFileType type)
    {
        SaveFileDialog export = new SaveFileDialog();
        export.Filter = FormPalette.GetFileFilter(type);
        if (export.ShowDialog() == DialogResult.OK)
        {
            loadedPalette.Export(export.FileName, type);
        }
    }

    private void button_importGraphicsRaw_Click(object sender, EventArgs e)
    {
        OpenFileDialog openRaw = new OpenFileDialog();
        openRaw.Filter = "GFX files (*.gfx)|*.gfx|All files (*.*)|*.*";
        if (openRaw.ShowDialog() == DialogResult.OK)
        {
            byte[] data = File.ReadAllBytes(openRaw.FileName);

            loadedGFX = new GFX(loadedGFX, data);
            Save();
        }
    }

    private void button_importGraphicsImage_Click(object sender, EventArgs e)
    {
        OpenFileDialog openImg = new OpenFileDialog();
        openImg.Filter = "Bitmaps (*.png, *.bmp, *.gif, *.jpeg, *.jpg, *.tif, *.tiff)|*.png;*.bmp;*.gif;*.jpeg;*.jpg;*.tif;*.tiff";
        if (openImg.ShowDialog() == DialogResult.OK)
        {
            Bitmap inputImg = Draw.BitmapFromFile(openImg.FileName);

            try
            {
                PortImage pi = new PortImage(inputImg);
                pi.GetGfx(loadedPalette, false);
                loadedGFX = new GFX(loadedGFX, pi.gfxData);
                Save();
            }
            catch (FormatException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void button_importPaletteRaw_Click(object sender, EventArgs e) => ImportPalette(PalFileType.Raw);

    private void button_importPaletteTLP_Click(object sender, EventArgs e) => ImportPalette(PalFileType.TLP);

    private void button_importPaletteYYCHR_Click(object sender, EventArgs e) => ImportPalette(PalFileType.YYCHR);

    private void button_exportGraphicsRaw_Click(object sender, EventArgs e)
    {
        SaveFileDialog saveRaw = new SaveFileDialog();
        saveRaw.Filter = "GFX files (*.gfx)|*.gfx|All files (*.*)|*.*";
        if (saveRaw.ShowDialog() == DialogResult.OK)
        {
            File.WriteAllBytes(saveRaw.FileName, loadedGFX.data);
        }
    }

    private void button_exportGraphicsImage_Click(object sender, EventArgs e)
    {
        SaveFileDialog saveImg = new SaveFileDialog();
        saveImg.Filter = "PNG files (*.png)|*.png";
        if (saveImg.ShowDialog() == DialogResult.OK)
        {
            PixelFormat format = PixelFormat.Undefined;
            if (menuItem_4bitIndexed.Checked) { format = PixelFormat.Format4bppIndexed; }
            else if (menuItem_24bitRGB.Checked) { format = PixelFormat.Format24bppRgb; }
            else if (menuItem_32bitARGB.Checked) { format = PixelFormat.Format32bppArgb; }

            Bitmap output = PortImage.Export((Bitmap)tileDisplay_gfx.TileImage, format);
            output.Save(saveImg.FileName);
        }
    }

    private void menuItem_pixelFormat_Click(object sender, EventArgs e)
    {
        menuItem_4bitIndexed.Checked = false;
        menuItem_24bitRGB.Checked = false;
        menuItem_32bitARGB.Checked = false;

        ToolStripMenuItem item = sender as ToolStripMenuItem;
        item.Checked = true;
    }

    private void menuItem_palExport_raw_Click(object sender, EventArgs e) => ExportPalette(PalFileType.Raw);

    private void menuItem_palExport_tlp_Click(object sender, EventArgs e) => ExportPalette(PalFileType.TLP);

    private void menuItem_palExport_yychr_Click(object sender, EventArgs e) => ExportPalette(PalFileType.YYCHR);
    #endregion

    #region Copy/Paste

    internal class FlatIntArray
    {
        public FlatIntArray() { }
        public FlatIntArray(int[,] input)
        {
            Rows = input.GetLength(0);
            Cols = input.GetLength(1);
            Values = new int[Rows * Cols];

            int index = 0;
            for (int r = 0; r < Rows; r++)
                for (int c = 0; c < Cols; c++)
                    Values[index++] = input[r, c];
        }

        public int Rows { get; set; }
        public int Cols { get; set; }
        public int[] Values { get; set; }

        public int[,] Unpack()
        {
            int[,] result = new int[Rows, Cols];
            int index = 0;

            for (int r = 0; r < Rows; r++)
                for (int c = 0; c < Cols; c++)
                    result[r, c] = Values[index++];

            return result;
        }

        public static explicit operator FlatIntArray(int[,] input) => new FlatIntArray(input);
        public static implicit operator int[,](FlatIntArray input) => input.Unpack();
    }

    private int[,] CopyPixels()
    {
        int[,] pixels = new int[Selection.Width, Selection.Height];
        for (int x = 0; x < Selection.Width; x++)
            for (int y = 0; y < Selection.Height; y++)
            {
                pixels[x, y] = loadedGFX.GetPixel(Selection.Location.X + x, Selection.Location.Y + y);
            }
        return pixels;
    }

    private void CopyArrayToClipboard(int[,] pixels)
    {
        try { Clipboard.SetDataAsJson(ClipboardFormat, (FlatIntArray)pixels); }
        catch (ExternalException)
        {
            MessageBox.Show("Clipboard is busy. Please try copying again.");
        }
    }

    private int[,]? PixelsFromClipboard()
    {
        if (!Clipboard.ContainsData(ClipboardFormat)) return null;

        try
        {
            if (Clipboard.TryGetData(ClipboardFormat, out FlatIntArray pastedArray)) return pastedArray;
        }
        catch (ExternalException)
        {
            MessageBox.Show("Clipboard is busy. Please try pasting again.");
        }

        return null;
    }

    private Point FindIdealPasteLocation(bool pressedButton, int width, int height)
    {
        Point mouseToTileDisplay = tileDisplay_gfx.PointToClient(Cursor.Position);

        if (!pressedButton) return new Point((mouseToTileDisplay.X >> tileDisplay_gfx.Zoom) - width / 2, (mouseToTileDisplay.Y >> tileDisplay_gfx.Zoom) - height / 2);

        int xOffset = Math.Abs(panel_imageDisplay.AutoScrollPosition.X >> tileDisplay_gfx.Zoom);
        int yOffset = Math.Abs(panel_imageDisplay.AutoScrollPosition.Y >> tileDisplay_gfx.Zoom);

        return new Point(3 + xOffset, 3 + yOffset);
    }

    private void Copy()
    {
        if (!SelectionVisible) return;
        if (SelectedPixels is not null) PasteSelectedPixels();
        int[,] copiedPixels = CopyPixels();
        CopyArrayToClipboard(copiedPixels);
    }

    private void Paste(bool throughShortcut = false)
    {
        int[,]? pastePixels = PixelsFromClipboard();
        if (pastePixels is null) return;

        if (SelectedPixels is not null) PasteSelectedPixels();

        Point pastePoint = FindIdealPasteLocation(!throughShortcut, pastePixels.GetLength(0), pastePixels.GetLength(1));

        SelectedTool = Tool.Select;
        SelectionVisible = true;
        Selection.Rectangle = new Rectangle(pastePoint.X, pastePoint.Y, pastePixels.GetLength(0), pastePixels.GetLength(1));
        SelectedPixels = pastePixels;
        latestActionGroup = new("Paste");

        DrawGFX();
    }

    private void Cut()
    {
        if (!SelectionVisible) return;
        if (SelectedPixels is not null) PasteSelectedPixels();
        CloseActionGroup();
        latestActionGroup = new("Cut");
        int[,] cutPixels = EjectPixels(Selection.Rectangle);
        CloseActionGroup();
        CopyArrayToClipboard(cutPixels);
    }

    private void Delete()
    {
        if (!SelectionVisible) return;
        if (SelectedPixels is not null)
        {
            DiscardSelection();
            return;
        }
        CloseActionGroup();
        latestActionGroup = new("Delete");
        EjectPixels(Selection.Rectangle);
        CloseActionGroup();
    }

    private void button_copy_Click(object sender, EventArgs e) => Copy();

    private void button_paste_Click(object sender, EventArgs e) => Paste();

    private void button_cut_Click(object sender, EventArgs e) => Cut();
    #endregion

    #region Flipping
    private void FlipH()
    {
        if (!SelectionVisible) return;
        if (SelectedPixels is not null) PasteSelectedPixels();
        FlipGraphicsAction a = new(loadedGFX, Selection.Rectangle, isVertical: false);
        a.Do();
        AddAction(a);
    }

    private void FlipV()
    {
        if (!SelectionVisible) return;
        if (SelectedPixels is not null) PasteSelectedPixels();
        FlipGraphicsAction a = new(loadedGFX, Selection.Rectangle, isVertical: true);
        a.Do();
        AddAction(a);
    }

    private void button_flipH_Click(object sender, EventArgs e) => FlipH();

    private void button_flipV_Click(object sender, EventArgs e) => FlipV();
    #endregion

    #region Rotating
    private void Rotate(bool clockwise)
    {
        if (!SelectionVisible) return;

        // Rotating can change the footprint of the selection, so the pixels are lifted the same way as when moving
        if (SelectedPixels is null)
        {
            CloseActionGroup();
            latestActionGroup = new("Rotate " + (clockwise ? "Clockwise" : "Counter Clockwise"));
            SelectedPixels = EjectPixels(Selection.Rectangle);
        }

        SelectedPixels = RotatePixels(SelectedPixels, clockwise);
        Selection.Rectangle = GetRotatedRectangle(Selection.Rectangle);
        DrawGFX(); // Redrawing to show Preview
    }

    private int[,] RotatePixels(int[,] pixels, bool clockwise)
    {
        int width = pixels.GetLength(0);
        int height = pixels.GetLength(1);

        int[,] rotated = new int[height, width];

        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
            {
                if (clockwise) rotated[height - y - 1, x] = pixels[x, y];
                else rotated[y, width - x - 1] = pixels[x, y];
            }

        return rotated;
    }

    private Rectangle GetRotatedRectangle(Rectangle region)
    {
        // Rotate around the center of the selection
        int x = region.X + (region.Width - region.Height) / 2;
        int y = region.Y + (region.Height - region.Width) / 2;

        return new Rectangle(x, y, region.Height, region.Width);
    }

    private void button_rotateCW_Click(object sender, EventArgs e) => Rotate(clockwise: true);

    private void button_rotateCCW_Click(object sender, EventArgs e) => Rotate(clockwise: false);
    #endregion
}
