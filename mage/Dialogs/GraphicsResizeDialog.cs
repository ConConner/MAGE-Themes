using mage.Theming;
using System;
using System.Windows.Forms;

namespace mage.Dialogs;

/// <summary>
/// Asks for a new size of a graphics asset, either as a tile count or as a height in tile rows.
/// Changing the height updates the tile count (height * width) and the other way round.
/// </summary>
public partial class GraphicsResizeDialog : Form
{
    /// <summary>Upper limit for the tile count. 2048 tiles (0x10000 bytes) fill the entire BG VRAM.</summary>
    public const int MaxTileCount = 2048;

    private readonly int _width;
    private bool _updating = false;

    public int TileCount => (int)numericUpDown_tiles.Value;

    public GraphicsResizeDialog(int currentTileCount, int width)
    {
        InitializeComponent();
        ThemeSwitcher.ChangeTheme(Controls, this);
        ThemeSwitcher.InjectPaintOverrides(Controls);

        _width = Math.Max(width, 1);

        int currentHeight = RowsFor(currentTileCount);
        label_current.Text = $"Current: {currentTileCount} tiles ({_width} x {currentHeight})";

        _updating = true;
        numericUpDown_tiles.Maximum = MaxTileCount;
        numericUpDown_height.Maximum = RowsFor(MaxTileCount);
        numericUpDown_tiles.Value = Math.Clamp(currentTileCount, 1, MaxTileCount);
        numericUpDown_height.Value = Math.Clamp(currentHeight, 1, (int)numericUpDown_height.Maximum);
        _updating = false;

        UpdateInfo();
    }

    private int RowsFor(int tiles) => Math.Max((tiles + _width - 1) / _width, 1);

    private void UpdateInfo()
    {
        int tiles = TileCount;
        string info = $"New size: 0x{tiles * 0x20:X} bytes";
        if (tiles % _width != 0) info += $"\nLast row has {tiles % _width} of {_width} tiles";
        label_info.Text = info;
    }

    private void numericUpDown_tiles_ValueChanged(object sender, EventArgs e)
    {
        if (_updating) return;
        _updating = true;
        numericUpDown_height.Value = Math.Min(RowsFor(TileCount), numericUpDown_height.Maximum);
        _updating = false;
        UpdateInfo();
    }

    private void numericUpDown_height_ValueChanged(object sender, EventArgs e)
    {
        if (_updating) return;
        _updating = true;
        numericUpDown_tiles.Value = Math.Min((int)numericUpDown_height.Value * _width, MaxTileCount);
        _updating = false;
        UpdateInfo();
    }
}
