using mage.Dialogs;
using mage.Editors.NewEditors;
using mage.Theming;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace mage
{
    public partial class FormAdd : Form
    {
        // fields
        private FormMain main;
        private ByteStream romStream;

        // constructor
        public FormAdd(FormMain main, int tab)
        {
            InitializeComponent();

            ThemeSwitcher.ChangeTheme(Controls, this);
            ThemeSwitcher.InjectPaintOverrides(Controls);

            this.main = main;
            this.romStream = ROM.Stream;

            foreach (TabPage page in tabControl.TabPages)
            {
                page.Tag = false;
            }

            // attached here because the designer resets OnTextChanged
            textBox_gfxName.TextChanged += (s, e) => UpdateGfxInfo();
            textBox_palName.TextChanged += (s, e) => UpdatePalInfo();

            tabControl.SelectedIndex = tab;
            InitializeTab();
        }

        private void tabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            InitializeTab();
        }

        private void InitializeTab()
        {
            int tab = tabControl.SelectedIndex;

            // check to enable add button
            switch (tab)
            {
                case 0:  // background
                    button_add.Enabled = radioButton_bgBlank.Checked || radioButton_bgCopy.Checked;
                    break;
                case 1:  // room sprites
                    button_add.Enabled = radioButton_enemyBlank.Checked || radioButton_enemyCopy.Checked;
                    break;
                case 2:  // room
                    button_add.Enabled = radioButton_roomBlank.Checked || radioButton_roomCopy.Checked;
                    break;
                case 3:  // tileset
                    button_add.Enabled = radioButton_tilesetBlank.Checked || radioButton_tilesetCopy.Checked;
                    break;
                case 4:  // spriteset
                    button_add.Enabled = radioButton_spritesetBlank.Checked || radioButton_spritesetCopy.Checked;
                    break;
                case 5:  // animation
                    button_add.Enabled = radioButton_animBlank.Checked || radioButton_animCopy.Checked;
                    break;
                case 6:  // graphics
                    UpdateGfxInfo();
                    break;
                case 7:  // palette
                    UpdatePalInfo();
                    break;
            }

            if ((bool)tabControl.TabPages[tab].Tag) { return; }

            switch (tab)
            {
                case 0:  // background
                    comboBox_bg.SelectedIndex = 0;
                    break;
                case 1:  // room sprites
                    comboBox_enemySet.SelectedIndex = 0;
                    break;
                case 2:  // room
                    comboBox_roomArea.Items.AddRange(Version.AreaNames);
                    comboBox_roomArea.SelectedIndex = 0;
                    comboBox_roomCopyArea.Items.AddRange(Version.AreaNames);
                    comboBox_roomCopyArea.SelectedIndex = 0;
                    break;
                case 3:  // tileset
                    AdjustNumOfItems(comboBox_tileset, Version.NumOfTilesets);
                    break;
                case 4:  // spriteset
                    AdjustNumOfItems(comboBox_spriteset, Version.NumOfSpritesets);
                    break;
                case 5:  // animation
                    radioButton_animTileset.Checked = true;
                    break;
                case 6:  // graphics
                    UpdateGfxLimits();
                    break;
                case 7:  // palette
                    comboBox_palFormat.SelectedIndex = 0;
                    break;
            }

            tabControl.TabPages[tab].Tag = true;
        }

        // background
        private void comboBox_bg_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboBox_bg.SelectedIndex)
            {
                case 1:
                case 2:
                case 4:
                    radioButton_bgRLE.Enabled = true;
                    radioButton_bgLZ77.Enabled = false;
                    radioButton_bgRLE.Checked = true;
                    break;
                case 0:
                    radioButton_bgRLE.Enabled = true;
                    radioButton_bgLZ77.Enabled = true;
                    radioButton_bgRLE.Checked = true;
                    break;
                case 3:
                    radioButton_bgRLE.Enabled = false;
                    radioButton_bgLZ77.Enabled = true;
                    radioButton_bgLZ77.Checked = true;
                    break;
            }
        }

        private void AddBackground()
        {
            Room room = main.Room;
            bool rle = radioButton_bgRLE.Checked;

            int offset;
            if (radioButton_bgBlank.Checked)
            {
                // blank data
                if (rle)
                {
                    offset = Add.BlankBgRLE(room.Width, room.Height);
                }
                else
                {
                    offset = Add.BlankBgLZ77();
                }
            }
            else
            {
                // copy
                try
                {
                    offset = Hex.ToInt(textBox_bgOffset.Text);
                }
                catch (Exception ex)
                {
                    DisplayError(ex.Message);
                    return;
                }
                if (rle)
                {
                    offset = Add.BgRleCopy(offset);
                }
            }

            // fix property
            Header.FixBgProp(room.AreaID, room.RoomID, comboBox_bg.SelectedIndex, rle);

            // get background pointer
            int ptr = Header.GetBgPointer(room.AreaID, room.RoomID, comboBox_bg.SelectedIndex);

            romStream.WritePtr(ptr, offset);

            if (rle)
            {
                Layer layer = (Layer)comboBox_bg.SelectedIndex;
                ROM.RemoveBG(room.AreaID, room.RoomID, layer);
            }

            main.ReloadRoom(true);
        }

        // room sprites
        private void AddRoomSprites()
        {
            Room room = main.Room;

            int offset;
            if (radioButton_enemyBlank.Checked)
            {
                // blank
                offset = Add.BlankEnemySet();
            }
            else
            {
                // copy
                try
                {
                    offset = Hex.ToInt(textBox_enemyOffset.Text);
                }
                catch (Exception ex)
                {
                    DisplayError(ex.Message);
                    return;
                }
                offset = Add.EnemySetCopy(offset);
            }

            // get enemyset pointer
            int ptr = romStream.ReadPtr(Version.AreaHeaderOffset + room.AreaID * 4) + (room.RoomID * 0x3C);
            ptr += (0x20 + comboBox_enemySet.SelectedIndex * 8);

            romStream.WritePtr(ptr, offset);
            main.ReloadRoom(true);
        }

        // room
        private void comboBox_roomCopyArea_SelectedIndexChanged(object sender, EventArgs e)
        {
            int area = comboBox_roomCopyArea.SelectedIndex;
            int numOfRooms = Version.RoomsPerArea[area];
            AdjustNumOfItems(comboBox_roomCopyRoom, numOfRooms);
        }

        private void AddRoom()
        {
            byte area = (byte)comboBox_roomArea.SelectedIndex;
            byte numRooms = Version.RoomsPerArea[area];
            if (numRooms >= 0xFF)
            {
                DisplayLimitError(Version.AreaNames[area] + " room");
                return;
            }

            if (radioButton_roomBlank.Checked)
            {
                byte width, height;
                bool inScreens = chb_screens.Checked;
                try
                {
                    // get width and height
                    width = Hex.ToByte(textBox_roomWidth.Text);
                    height = Hex.ToByte(textBox_roomHeight.Text);
                    if (inScreens)
                    {
                        width = (byte)(width * 15 + 4);
                        height = (byte)(height * 10 + 4);
                    }
                    // check if valid
                    Room.CheckValidSize(width, height);
                }
                catch (Exception ex)
                {
                    DisplayError(ex.Message);
                    return;
                }

                Add.BlankRoom(area, width, height);
            }
            else if (radioButton_roomCopy.Checked)
            {
                byte copyArea = (byte)comboBox_roomCopyArea.SelectedIndex;
                byte copyRoom = (byte)comboBox_roomCopyRoom.SelectedIndex;
                Add.RoomCopy(area, copyArea, copyRoom);
            }

            main.LoadAddedRoom(area);
            main.Focus();
        }

        // tileset
        private void AddTileset()
        {
            byte numTilesets = Version.NumOfTilesets;
            if (numTilesets >= 0xFF)
            {
                DisplayLimitError("Tileset");
                return;
            }

            if (radioButton_tilesetBlank.Checked)
            {
                Add.BlankTileset();
            }
            else if (radioButton_tilesetCopy.Checked)
            {
                byte tsNum = (byte)comboBox_tileset.SelectedIndex;
                Add.TilesetCopy(tsNum);
            }

            FormMain.FindOpenForm(typeof(FormTileset), true);
            FormTileset form = new FormTileset(main, numTilesets);
            form.Show();
        }

        // spriteset
        private void AddSpriteset()
        {
            byte numSpritesets = Version.NumOfSpritesets;
            if (numSpritesets >= 0xFF)
            {
                DisplayLimitError("Spriteset");
                return;
            }

            if (radioButton_spritesetBlank.Checked)
            {
                Add.BlankSpriteset();
            }
            else if (radioButton_spritesetCopy.Checked)
            {
                byte ssNum = (byte)comboBox_spriteset.SelectedIndex;
                Add.SpritesetCopy(ssNum);
            }

            FormMain.FindOpenForm(typeof(FormSpriteset), true);
            FormSpriteset form = new FormSpriteset(main, numSpritesets);
            form.Show();
        }

        // animation
        private void radioButton_animation_CheckedChanged(object sender, EventArgs e)
        {
            bool hasStates = !radioButton_animCopy.Checked && !radioButton_animTileset.Checked;
            label_animationStates.Visible = textBox_animationState.Visible = hasStates;
            textBox_animationState.Text = "1";

            if (radioButton_animTileset.Checked)
            {
                AdjustNumOfItems(comboBox_animNum, Version.NumOfAnimTilesets);
            }
            else if (radioButton_animGfx.Checked)
            {
                AdjustNumOfItems(comboBox_animNum, Version.NumOfAnimGfx);
            }
            else if (radioButton_animPalette.Checked)
            {
                AdjustNumOfItems(comboBox_animNum, Version.NumOfAnimPalettes);
            }
        }

        private void AddAnimation()
        {
            byte animNum = (byte)comboBox_animNum.SelectedIndex;
            int window = 0;
            int number = 0;

            if (radioButton_animTileset.Checked)
            {
                window = 0;
                number = Version.NumOfAnimTilesets;
                if (number >= 0xFF)
                {
                    DisplayLimitError("Animated tileset");
                    return;
                }

                if (radioButton_animBlank.Checked)
                {
                    Add.BlankAnimTileset();
                }
                else if (radioButton_animCopy.Checked)
                {
                    Add.AnimTilesetCopy(animNum);
                }
            }
            else if (radioButton_animGfx.Checked)
            {
                window = 1;
                number = Version.NumOfAnimGfx;
                if (number >= 0xFF)
                {
                    DisplayLimitError("Animated graphics");
                    return;
                }

                if (radioButton_animBlank.Checked)
                {
                    byte states = 1;
                    try
                    {
                        states = Hex.ToByte(textBox_animationState.Text);
                        states = Math.Max(Math.Min(states, (byte)0xFF), (byte)1);
                    }
                    catch
                    {
                        DisplayError("Input number of states is invalid.");
                        return;
                    }

                    Add.BlankAnimGfx(states);
                }
                else if (radioButton_animCopy.Checked)
                {
                    Add.AnimGfxCopy(animNum);
                }
            }
            else if (radioButton_animPalette.Checked)
            {
                window = 2;
                number = Version.NumOfAnimPalettes;
                if (number >= 0xFF)
                {
                    DisplayLimitError("Animated palette");
                    return;
                }

                if (radioButton_animBlank.Checked)
                {
                    byte states = 1;
                    try
                    {
                        states = Hex.ToByte(textBox_animationState.Text);
                        states = Math.Max(Math.Min(states, (byte)0xF), (byte)1);
                    }
                    catch
                    {
                        DisplayError("Input number of states is invalid.");
                        return;
                    }

                    Add.BlankAnimPalette(states);
                }
                else if (radioButton_animCopy.Checked)
                {
                    Add.AnimPaletteCopy(animNum);
                }
            }

            FormMain.FindOpenForm(typeof(FormAnimation), true);
            FormAnimation form = new FormAnimation(main, window, number);
            form.Show();
        }

        // graphics
        /// <summary>Uncompressed graphics have no size info, the graphics editor can only open up to this many rows of them.</summary>
        private const int MaxUncompressedRows = 32;

        private byte[] gfxImportData;
        private bool gfxUpdating;

        private int GfxWidth => (int)numericUpDown_gfxWidth.Value;
        private bool GfxCompressed => radioButton_gfxLZ77.Checked;

        private static int RowsFor(int tiles, int width) => Math.Max((tiles + width - 1) / width, 1);

        /// <summary>
        /// Applies the limits of the selected format. Compressed graphics can be any number of tiles (like the resize dialog),
        /// uncompressed ones are always whole rows, so their tile count follows width * height.
        /// </summary>
        private void UpdateGfxLimits()
        {
            gfxUpdating = true;
            int width = GfxWidth;
            if (GfxCompressed)
            {
                numericUpDown_gfxTiles.Enabled = true;
                numericUpDown_gfxTiles.Maximum = GraphicsResizeDialog.MaxTileCount;
                numericUpDown_gfxHeight.Maximum = RowsFor(GraphicsResizeDialog.MaxTileCount, width);
                numericUpDown_gfxHeight.Value = Math.Min(RowsFor((int)numericUpDown_gfxTiles.Value, width), numericUpDown_gfxHeight.Maximum);
            }
            else
            {
                numericUpDown_gfxTiles.Enabled = false;
                numericUpDown_gfxHeight.Maximum = MaxUncompressedRows;
                numericUpDown_gfxTiles.Maximum = width * MaxUncompressedRows;
                numericUpDown_gfxTiles.Value = (int)numericUpDown_gfxHeight.Value * width;
            }
            gfxUpdating = false;
            UpdateGfxInfo();
        }

        private void radioButton_gfxFormat_CheckedChanged(object sender, EventArgs e)
        {
            // fires for both radio buttons, only react once
            if (!((RadioButton)sender).Checked) return;
            UpdateGfxLimits();
        }

        private void numericUpDown_gfxWidth_ValueChanged(object sender, EventArgs e) => UpdateGfxLimits();

        private void numericUpDown_gfxHeight_ValueChanged(object sender, EventArgs e)
        {
            if (gfxUpdating) return;
            gfxUpdating = true;
            numericUpDown_gfxTiles.Value = Math.Min((int)numericUpDown_gfxHeight.Value * GfxWidth, numericUpDown_gfxTiles.Maximum);
            gfxUpdating = false;
            UpdateGfxInfo();
        }

        private void numericUpDown_gfxTiles_ValueChanged(object sender, EventArgs e)
        {
            if (gfxUpdating) return;
            gfxUpdating = true;
            numericUpDown_gfxHeight.Value = Math.Min(RowsFor((int)numericUpDown_gfxTiles.Value, GfxWidth), numericUpDown_gfxHeight.Maximum);
            gfxUpdating = false;
            UpdateGfxInfo();
        }

        private void radioButton_gfxOption_CheckedChanged(object sender, EventArgs e)
        {
            radioButton_option_CheckedChanged(sender, e);
            UpdateGfxInfo();
        }

        private void button_gfxBrowse_Click(object sender, EventArgs e)
        {
            using OpenFileDialog open = new OpenFileDialog();
            open.Filter = "GFX files (*.gfx)|*.gfx|All files (*.*)|*.*";
            if (open.ShowDialog() != DialogResult.OK) return;

            byte[] data;
            try
            {
                data = File.ReadAllBytes(open.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string error = ValidateGfxFile(data);
            if (error != null)
            {
                MessageBox.Show(error + "\n\nOnly raw graphics, as exported by the graphics editor, can be imported.",
                    "Invalid graphics file", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            gfxImportData = data;
            textBox_gfxFile.Text = Path.GetFileName(open.FileName);
            radioButton_gfxImport.Checked = true;
            UpdateGfxInfo();
        }

        /// <summary>
        /// Checks that <paramref name="data"/> looks like a raw graphics export of the graphics editor
        /// (uncompressed 4bpp tiles). Returns an error message, or null if it's fine.
        /// </summary>
        private static string ValidateGfxFile(byte[] data)
        {
            if (data.Length == 0) return "The file is empty.";
            if (data.Length % 0x20 != 0)
                return $"The file size (0x{data.Length:X} bytes) is not a whole number of tiles (multiples of 0x20 bytes).";
            if (data.Length > GraphicsResizeDialog.MaxTileCount * 0x20)
                return $"The file has {data.Length / 0x20} tiles, at most {GraphicsResizeDialog.MaxTileCount} are supported.";

            // raw exports are always decompressed, a file that is exactly one LZ77 stream was most likely not exported by MAGE
            GFX compressed = GFX.TryLoadCompressed(new ByteStream(data), 0);
            if (compressed != null && data.Length - compressed.origLen < 4)
                return "The file appears to be LZ77 compressed. Decompress it first.";

            return null;
        }

        /// <summary>
        /// Builds the raw tile data that will be added, or returns null and sets <paramref name="error"/>.
        /// Uncompressed graphics are padded with blank tiles to whole rows, so the graphics editor shows exactly this data.
        /// </summary>
        private byte[] GetGfxData(out string error)
        {
            error = null;
            int width = GfxWidth;

            if (!radioButton_gfxImport.Checked)
            {
                int tiles = GfxCompressed ? (int)numericUpDown_gfxTiles.Value : (int)numericUpDown_gfxHeight.Value * width;
                return new byte[tiles * 0x20];
            }

            if (gfxImportData == null)
            {
                error = "Select a file to import.";
                return null;
            }
            if (GfxCompressed) return gfxImportData;

            int rows = RowsFor(gfxImportData.Length / 0x20, width);
            if (rows > MaxUncompressedRows)
            {
                error = $"Too big for uncompressed: {rows} rows at width {width}, the graphics editor supports {MaxUncompressedRows}.";
                return null;
            }

            byte[] padded = new byte[rows * width * 0x20];
            Array.Copy(gfxImportData, padded, gfxImportData.Length);
            return padded;
        }

        /// <summary>Project collection new graphics are bookmarked in when their name has no slashes.</summary>
        private const string GfxBookmarkCollection = "GFX Data";

        /// <summary>
        /// Graphics aren't indexed anywhere, so the bookmark is the only way to find them again.
        /// Returns the bookmark path parts, or null and sets <paramref name="error"/>.
        /// </summary>
        private string[] GetGfxBookmark(out string error) => GetNewBookmark(textBox_gfxName.Text, GfxBookmarkCollection, out error);

        /// <summary>
        /// Parses a bookmark name for added data that isn't indexed anywhere. A plain name goes to <paramref name="defaultCollection"/>.
        /// Returns the bookmark path parts, or null and sets <paramref name="error"/> if the name is invalid or already taken.
        /// </summary>
        private static string[] GetNewBookmark(string name, string defaultCollection, out string error)
        {
            string[] parts = Bookmarks.BookmarkManager.ParseBookmarkPath(name, defaultCollection, out error);
            if (parts == null) return null;

            if (Bookmarks.BookmarkManager.FindProjectBookmark(parts) != null)
            {
                error = $"A bookmark named \"{string.Join("/", parts)}\" already exists.";
                return null;
            }
            return parts;
        }

        private void UpdateGfxInfo()
        {
            string[] bookmark = GetGfxBookmark(out string bookmarkError);
            label_gfxBookmark.Text = bookmark != null ? "Bookmark: " + string.Join("/", bookmark) : bookmarkError;

            byte[] data = GetGfxData(out string error);
            if (data == null)
            {
                label_gfxSize.Text = error;
            }
            else
            {
                int width = GfxWidth;
                int tiles = data.Length / 0x20;
                string info = $"0x{data.Length:X} bytes, {width} x {RowsFor(tiles, width)} tiles";
                if (radioButton_gfxImport.Checked && data.Length != gfxImportData.Length) info += " (padded)";
                label_gfxSize.Text = info;
            }

            if (tabControl.SelectedIndex == 6)
            {
                bool optionPicked = radioButton_gfxBlank.Checked || radioButton_gfxImport.Checked;
                button_add.Enabled = optionPicked && data != null && bookmark != null;
            }
        }

        private void AddGraphics()
        {
            string[] bookmark = GetGfxBookmark(out string error);
            byte[] data = bookmark != null ? GetGfxData(out error) : null;
            if (data == null)
            {
                MessageBox.Show(error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            bool compressed = GfxCompressed;
            int width = GfxWidth;
            int offset = Add.NewGraphics(data, compressed);

            string source = radioButton_gfxImport.Checked ? $"imported from {textBox_gfxFile.Text}" : "blank";
            string format = compressed ? "LZ77 compressed" : "uncompressed";
            Bookmarks.BookmarkManager.AddProjectBookmark(bookmark, offset,
                $"Graphics added by MAGE ({source}), {format}, {data.Length / 0x20} tiles, width {width}");
            UpdateGfxInfo();

            // nothing points to the new graphics yet, so the editor is the only place the offset shows up
            int height = compressed ? 0 : data.Length / (width * 0x20);
            int palOffset = main.Room != null ? main.Room.tileset.palette.Offset + 0x20 : 0;
            FormGraphicsNew.OpenGraphicsEditor(offset, width, height, palOffset);
        }

        // palette
        /// <summary>The palette editor can show at most this many rows.</summary>
        private const int MaxPaletteRows = 16;

        /// <summary>Project collection new palettes are bookmarked in when their name has no slashes.</summary>
        private const string PalBookmarkCollection = "PAL Data";

        private byte[] palImportFile;

        /// <summary>Same order as the items of comboBox_palFormat.</summary>
        private static readonly PalFileType[] PalFormats = { PalFileType.Raw, PalFileType.TLP, PalFileType.YYCHR };

        private PalFileType PalFormat => PalFormats[Math.Max(comboBox_palFormat.SelectedIndex, 0)];

        private void radioButton_palOption_CheckedChanged(object sender, EventArgs e)
        {
            radioButton_option_CheckedChanged(sender, e);
            UpdatePalInfo();
        }

        private void numericUpDown_palRows_ValueChanged(object sender, EventArgs e) => UpdatePalInfo();

        private void comboBox_palFormat_SelectedIndexChanged(object sender, EventArgs e) => UpdatePalInfo();

        private void button_palBrowse_Click(object sender, EventArgs e)
        {
            using OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Palette files (*.pal;*.tpl;*.bin)|*.pal;*.tpl;*.bin|All files (*.*)|*.*";
            if (open.ShowDialog() != DialogResult.OK) return;

            byte[] data;
            try
            {
                data = File.ReadAllBytes(open.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            palImportFile = data;
            textBox_palFile.Text = Path.GetFileName(open.FileName);
            comboBox_palFormat.SelectedIndex = Array.IndexOf(PalFormats, GuessPalFormat(data, open.FileName));
            radioButton_palImport.Checked = true;
            UpdatePalInfo();
        }

        /// <summary>
        /// Picks the format the file was most likely saved in, matching the palette editor's exports:
        /// TPL files start with "TPL", YY-CHR palettes use .pal, raw exports have no fixed extension.
        /// The user can still change it.
        /// </summary>
        private static PalFileType GuessPalFormat(byte[] data, string path)
        {
            if (data.Length >= 4 && data[0] == 'T' && data[1] == 'P' && data[2] == 'L') return PalFileType.TLP;
            if (Path.GetExtension(path).Equals(".pal", StringComparison.OrdinalIgnoreCase) && data.Length % 48 == 0) return PalFileType.YYCHR;
            return PalFileType.Raw;
        }

        /// <summary>
        /// Converts a palette file to raw GBA colors (15 bit BGR, 0x20 bytes per row).
        /// Returns null and sets <paramref name="error"/> if the file doesn't fit the format.
        /// </summary>
        private static byte[] ConvertPaletteFile(byte[] file, PalFileType type, out string error)
        {
            error = null;
            int start = 0;
            bool rgb = type == PalFileType.YYCHR;

            if (type == PalFileType.TLP)
            {
                if (file.Length < 4 || file[0] != 'T' || file[1] != 'P' || file[2] != 'L')
                {
                    error = "Not a Tile Layer Pro palette (missing \"TPL\" header).";
                    return null;
                }
                // format byte: 0 = 24 bit RGB, 1 = NES, 2 = 15 bit BGR (what MAGE exports)
                if (file[3] == 1)
                {
                    error = "NES Tile Layer Pro palettes are not supported.";
                    return null;
                }
                rgb = file[3] == 0;
                start = 4;
            }

            int bytesPerColor = rgb ? 3 : 2;
            int bytesPerRow = 16 * bytesPerColor;
            int length = file.Length - start;
            if (length <= 0)
            {
                error = "The file contains no colors.";
                return null;
            }
            if (length % bytesPerRow != 0)
            {
                error = $"The file is not a whole number of palette rows (0x{bytesPerRow:X} bytes each). Check the format.";
                return null;
            }
            int rows = length / bytesPerRow;
            if (rows > MaxPaletteRows)
            {
                error = $"The file has {rows} rows, at most {MaxPaletteRows} are supported. Check the format.";
                return null;
            }

            byte[] pal = new byte[rows * 0x20];
            for (int i = 0; i < rows * 16; i++)
            {
                int src = start + i * bytesPerColor;
                ushort color;
                if (rgb)
                {
                    color = (ushort)((file[src] >> 3) | ((file[src + 1] >> 3) << 5) | ((file[src + 2] >> 3) << 10));
                }
                else
                {
                    // bit 15 is unused by the GBA, clear it like the palette editor's import does
                    color = (ushort)((file[src] | (file[src + 1] << 8)) & 0x7FFF);
                }
                pal[i * 2] = (byte)color;
                pal[i * 2 + 1] = (byte)(color >> 8);
            }
            return pal;
        }

        /// <summary>Builds the raw palette data that will be added, or returns null and sets <paramref name="error"/>.</summary>
        private byte[] GetPalData(out string error)
        {
            error = null;
            if (!radioButton_palImport.Checked) return new byte[(int)numericUpDown_palRows.Value * 0x20];

            if (palImportFile == null)
            {
                error = "Select a file to import.";
                return null;
            }
            return ConvertPaletteFile(palImportFile, PalFormat, out error);
        }

        private string[] GetPalBookmark(out string error) => GetNewBookmark(textBox_palName.Text, PalBookmarkCollection, out error);

        private void UpdatePalInfo()
        {
            string[] bookmark = GetPalBookmark(out string bookmarkError);
            label_palBookmark.Text = bookmark != null ? "Bookmark: " + string.Join("/", bookmark) : bookmarkError;

            // the format only matters for imported files
            label_palFormat.Enabled = comboBox_palFormat.Enabled = radioButton_palImport.Checked;

            byte[] data = GetPalData(out string error);
            label_palSize.Text = data == null ? error : $"0x{data.Length:X} bytes, {data.Length / 0x20} row(s)";

            if (tabControl.SelectedIndex == 7)
            {
                bool optionPicked = radioButton_palBlank.Checked || radioButton_palImport.Checked;
                button_add.Enabled = optionPicked && data != null && bookmark != null;
            }
        }

        private void AddPalette()
        {
            string[] bookmark = GetPalBookmark(out string error);
            byte[] data = bookmark != null ? GetPalData(out error) : null;
            if (data == null)
            {
                MessageBox.Show(error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int rows = data.Length / 0x20;
            int offset = Add.NewPalette(data);

            string source = radioButton_palImport.Checked ? $"imported from {textBox_palFile.Text}" : "blank";
            Bookmarks.BookmarkManager.AddProjectBookmark(bookmark, offset, $"Palette added by MAGE ({source}), {rows} row(s)");
            UpdatePalInfo();

            // nothing points to the new palette yet, so the editor is the only place the offset shows up
            FormPaletteNew.OpenPaletteEditor(offset, rows);
        }

        private void AdjustNumOfItems(ComboBox comboBox, int newNum)
        {
            int currNum = comboBox.Items.Count;
            if (newNum > currNum)
            {
                for (int i = currNum; i < newNum; i++)
                {
                    comboBox.Items.Add(Hex.ToString(i));
                }
            }
            else if (newNum < currNum)
            {
                for (int i = currNum - 1; i >= newNum; i--)
                {
                    comboBox.Items.RemoveAt(i);
                }
            }

            comboBox.SelectedIndex = 0;
        }

        private void radioButton_option_CheckedChanged(object sender, EventArgs e)
        {
            button_add.Enabled = true;

            bool hasStates = !radioButton_animCopy.Checked && !radioButton_animTileset.Checked;
            label_animationStates.Visible = textBox_animationState.Visible = hasStates;
        }

        private void DisplayError(string message)
        {
            MessageBox.Show("One of the values entered was not valid.\n\n" + message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void DisplayLimitError(string dataType)
        {
            string text = dataType + " limit reached. No more can be added.";
            MessageBox.Show(text, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void button_add_Click(object sender, EventArgs e)
        {
            switch (tabControl.SelectedIndex)
            {
                case 0:
                    AddBackground();
                    break;
                case 1:
                    AddRoomSprites();
                    break;
                case 2:
                    AddRoom();
                    break;
                case 3:
                    AddTileset();
                    break;
                case 4:
                    AddSpriteset();
                    break;
                case 5:
                    AddAnimation();
                    break;
                case 6:
                    AddGraphics();
                    break;
                case 7:
                    AddPalette();
                    break;
            }
        }

        private void button_close_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
