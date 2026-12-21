namespace mage
{
    partial class FormAdd
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAdd));
            tabControl = new mage.Theming.CustomControls.ListTabControl();
            tabPage_bg = new System.Windows.Forms.TabPage();
            groupBox_bgOptions = new System.Windows.Forms.GroupBox();
            radioButton_bgBlank = new System.Windows.Forms.RadioButton();
            radioButton_bgCopy = new System.Windows.Forms.RadioButton();
            textBox_bgOffset = new mage.Theming.CustomControls.FlatTextBox();
            groupBox_bgSelect = new System.Windows.Forms.GroupBox();
            comboBox_bg = new mage.Theming.CustomControls.FlatComboBox();
            radioButton_bgRLE = new System.Windows.Forms.RadioButton();
            radioButton_bgLZ77 = new System.Windows.Forms.RadioButton();
            tabPage_roomSprites = new System.Windows.Forms.TabPage();
            groupBox_enemyOptions = new System.Windows.Forms.GroupBox();
            radioButton_enemyBlank = new System.Windows.Forms.RadioButton();
            radioButton_enemyCopy = new System.Windows.Forms.RadioButton();
            textBox_enemyOffset = new mage.Theming.CustomControls.FlatTextBox();
            groupBox_enemySelect = new System.Windows.Forms.GroupBox();
            comboBox_enemySet = new mage.Theming.CustomControls.FlatComboBox();
            tabPage_room = new System.Windows.Forms.TabPage();
            groupBox_roomOptions = new System.Windows.Forms.GroupBox();
            radioButton_roomBlank = new System.Windows.Forms.RadioButton();
            label_roomWidth = new System.Windows.Forms.Label();
            textBox_roomWidth = new mage.Theming.CustomControls.FlatTextBox();
            label_roomHeight = new System.Windows.Forms.Label();
            textBox_roomHeight = new mage.Theming.CustomControls.FlatTextBox();
            chb_screens = new System.Windows.Forms.CheckBox();
            radioButton_roomCopy = new System.Windows.Forms.RadioButton();
            comboBox_roomCopyArea = new mage.Theming.CustomControls.FlatComboBox();
            comboBox_roomCopyRoom = new mage.Theming.CustomControls.FlatComboBox();
            groupBox_roomSelect = new System.Windows.Forms.GroupBox();
            comboBox_roomArea = new mage.Theming.CustomControls.FlatComboBox();
            tabPage_tileset = new System.Windows.Forms.TabPage();
            groupBox_tilesetOptions = new System.Windows.Forms.GroupBox();
            radioButton_tilesetBlank = new System.Windows.Forms.RadioButton();
            radioButton_tilesetCopy = new System.Windows.Forms.RadioButton();
            comboBox_tileset = new mage.Theming.CustomControls.FlatComboBox();
            tabPage_spriteset = new System.Windows.Forms.TabPage();
            groupBox_spritesetOptions = new System.Windows.Forms.GroupBox();
            radioButton_spritesetBlank = new System.Windows.Forms.RadioButton();
            radioButton_spritesetCopy = new System.Windows.Forms.RadioButton();
            comboBox_spriteset = new mage.Theming.CustomControls.FlatComboBox();
            tabPage_anim = new System.Windows.Forms.TabPage();
            groupBox_animOptions = new System.Windows.Forms.GroupBox();
            radioButton_animBlank = new System.Windows.Forms.RadioButton();
            radioButton_animCopy = new System.Windows.Forms.RadioButton();
            comboBox_animNum = new mage.Theming.CustomControls.FlatComboBox();
            label_animationStates = new System.Windows.Forms.Label();
            textBox_animationState = new mage.Theming.CustomControls.FlatTextBox();
            groupBox_animSelect = new System.Windows.Forms.GroupBox();
            radioButton_animTileset = new System.Windows.Forms.RadioButton();
            radioButton_animGfx = new System.Windows.Forms.RadioButton();
            radioButton_animPalette = new System.Windows.Forms.RadioButton();
            tabPage_gfx = new System.Windows.Forms.TabPage();
            groupBox_gfxOptions = new System.Windows.Forms.GroupBox();
            label_gfxName = new System.Windows.Forms.Label();
            textBox_gfxName = new mage.Theming.CustomControls.FlatTextBox();
            label_gfxBookmark = new System.Windows.Forms.Label();
            radioButton_gfxBlank = new System.Windows.Forms.RadioButton();
            label_gfxHeight = new System.Windows.Forms.Label();
            numericUpDown_gfxHeight = new mage.Theming.CustomControls.FlatNumericUpDown();
            label_gfxTiles = new System.Windows.Forms.Label();
            numericUpDown_gfxTiles = new mage.Theming.CustomControls.FlatNumericUpDown();
            label_gfxSize = new System.Windows.Forms.Label();
            radioButton_gfxImport = new System.Windows.Forms.RadioButton();
            textBox_gfxFile = new mage.Theming.CustomControls.FlatTextBox();
            button_gfxBrowse = new System.Windows.Forms.Button();
            groupBox_gfxFormat = new System.Windows.Forms.GroupBox();
            radioButton_gfxLZ77 = new System.Windows.Forms.RadioButton();
            radioButton_gfxUncomp = new System.Windows.Forms.RadioButton();
            label_gfxWidth = new System.Windows.Forms.Label();
            numericUpDown_gfxWidth = new mage.Theming.CustomControls.FlatNumericUpDown();
            tabPage_pal = new System.Windows.Forms.TabPage();
            groupBox_palOptions = new System.Windows.Forms.GroupBox();
            label_palName = new System.Windows.Forms.Label();
            textBox_palName = new mage.Theming.CustomControls.FlatTextBox();
            label_palBookmark = new System.Windows.Forms.Label();
            radioButton_palBlank = new System.Windows.Forms.RadioButton();
            label_palRows = new System.Windows.Forms.Label();
            numericUpDown_palRows = new mage.Theming.CustomControls.FlatNumericUpDown();
            radioButton_palImport = new System.Windows.Forms.RadioButton();
            textBox_palFile = new mage.Theming.CustomControls.FlatTextBox();
            button_palBrowse = new System.Windows.Forms.Button();
            label_palFormat = new System.Windows.Forms.Label();
            comboBox_palFormat = new mage.Theming.CustomControls.FlatComboBox();
            label_palSize = new System.Windows.Forms.Label();
            button_add = new System.Windows.Forms.Button();
            button_close = new System.Windows.Forms.Button();
            panel_addClose = new System.Windows.Forms.Panel();
            panel_close = new System.Windows.Forms.Panel();
            tabControl.SuspendLayout();
            tabPage_bg.SuspendLayout();
            groupBox_bgOptions.SuspendLayout();
            groupBox_bgSelect.SuspendLayout();
            tabPage_roomSprites.SuspendLayout();
            groupBox_enemyOptions.SuspendLayout();
            groupBox_enemySelect.SuspendLayout();
            tabPage_room.SuspendLayout();
            groupBox_roomOptions.SuspendLayout();
            groupBox_roomSelect.SuspendLayout();
            tabPage_tileset.SuspendLayout();
            groupBox_tilesetOptions.SuspendLayout();
            tabPage_spriteset.SuspendLayout();
            groupBox_spritesetOptions.SuspendLayout();
            tabPage_anim.SuspendLayout();
            groupBox_animOptions.SuspendLayout();
            groupBox_animSelect.SuspendLayout();
            tabPage_gfx.SuspendLayout();
            groupBox_gfxOptions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_gfxHeight).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_gfxTiles).BeginInit();
            groupBox_gfxFormat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_gfxWidth).BeginInit();
            tabPage_pal.SuspendLayout();
            groupBox_palOptions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_palRows).BeginInit();
            panel_addClose.SuspendLayout();
            panel_close.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl
            // 
            tabControl.BottomBorder = true;
            tabControl.Controls.Add(tabPage_bg);
            tabControl.Controls.Add(tabPage_roomSprites);
            tabControl.Controls.Add(tabPage_room);
            tabControl.Controls.Add(tabPage_tileset);
            tabControl.Controls.Add(tabPage_spriteset);
            tabControl.Controls.Add(tabPage_anim);
            tabControl.Controls.Add(tabPage_gfx);
            tabControl.Controls.Add(tabPage_pal);
            tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            tabControl.Location = new System.Drawing.Point(6, 3);
            tabControl.Margin = new System.Windows.Forms.Padding(0);
            tabControl.Name = "tabControl";
            tabControl.Padding = new System.Drawing.Point(0, 0);
            tabControl.SelectedIndex = 0;
            tabControl.Size = new System.Drawing.Size(512, 304);
            tabControl.TabIndex = 0;
            tabControl.SelectedIndexChanged += tabControl_SelectedIndexChanged;
            // 
            // tabPage_bg
            // 
            tabPage_bg.Controls.Add(groupBox_bgOptions);
            tabPage_bg.Controls.Add(groupBox_bgSelect);
            tabPage_bg.Location = new System.Drawing.Point(110, 0);
            tabPage_bg.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tabPage_bg.Name = "tabPage_bg";
            tabPage_bg.Padding = new System.Windows.Forms.Padding(6, 0, 0, 3);
            tabPage_bg.Size = new System.Drawing.Size(402, 303);
            tabPage_bg.TabIndex = 0;
            tabPage_bg.Text = "Background";
            // 
            // groupBox_bgOptions
            // 
            groupBox_bgOptions.Controls.Add(radioButton_bgBlank);
            groupBox_bgOptions.Controls.Add(radioButton_bgCopy);
            groupBox_bgOptions.Controls.Add(textBox_bgOffset);
            groupBox_bgOptions.Dock = System.Windows.Forms.DockStyle.Fill;
            groupBox_bgOptions.Location = new System.Drawing.Point(6, 56);
            groupBox_bgOptions.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox_bgOptions.Name = "groupBox_bgOptions";
            groupBox_bgOptions.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox_bgOptions.Size = new System.Drawing.Size(396, 244);
            groupBox_bgOptions.TabIndex = 1;
            groupBox_bgOptions.TabStop = false;
            groupBox_bgOptions.Text = "Options";
            // 
            // radioButton_bgBlank
            // 
            radioButton_bgBlank.AutoSize = true;
            radioButton_bgBlank.Location = new System.Drawing.Point(10, 26);
            radioButton_bgBlank.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            radioButton_bgBlank.Name = "radioButton_bgBlank";
            radioButton_bgBlank.Size = new System.Drawing.Size(54, 19);
            radioButton_bgBlank.TabIndex = 0;
            radioButton_bgBlank.Text = "Blank";
            radioButton_bgBlank.UseVisualStyleBackColor = true;
            radioButton_bgBlank.CheckedChanged += radioButton_option_CheckedChanged;
            // 
            // radioButton_bgCopy
            // 
            radioButton_bgCopy.AutoSize = true;
            radioButton_bgCopy.Location = new System.Drawing.Point(10, 56);
            radioButton_bgCopy.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            radioButton_bgCopy.Name = "radioButton_bgCopy";
            radioButton_bgCopy.Size = new System.Drawing.Size(53, 19);
            radioButton_bgCopy.TabIndex = 1;
            radioButton_bgCopy.Text = "Copy";
            radioButton_bgCopy.UseVisualStyleBackColor = true;
            radioButton_bgCopy.CheckedChanged += radioButton_option_CheckedChanged;
            // 
            // textBox_bgOffset
            // 
            textBox_bgOffset.BorderColor = System.Drawing.Color.Black;
            textBox_bgOffset.DisplayBorder = true;
            textBox_bgOffset.HexSanitized = false;
            textBox_bgOffset.HexSanitizedMaxValue = -1;
            textBox_bgOffset.Location = new System.Drawing.Point(71, 54);
            textBox_bgOffset.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            textBox_bgOffset.MaxLength = 32767;
            textBox_bgOffset.Multiline = false;
            textBox_bgOffset.Name = "textBox_bgOffset";
            textBox_bgOffset.OnTextChanged = null;
            textBox_bgOffset.Padding = new System.Windows.Forms.Padding(4, 3, 1, 2);
            textBox_bgOffset.PlaceholderText = "";
            textBox_bgOffset.ReadOnly = false;
            textBox_bgOffset.ScrollBars = System.Windows.Forms.ScrollBars.None;
            textBox_bgOffset.SelectionStart = 0;
            textBox_bgOffset.Size = new System.Drawing.Size(100, 23);
            textBox_bgOffset.TabIndex = 2;
            textBox_bgOffset.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            textBox_bgOffset.ValueBox = true;
            textBox_bgOffset.WordWrap = true;
            // 
            // groupBox_bgSelect
            // 
            groupBox_bgSelect.Controls.Add(comboBox_bg);
            groupBox_bgSelect.Controls.Add(radioButton_bgRLE);
            groupBox_bgSelect.Controls.Add(radioButton_bgLZ77);
            groupBox_bgSelect.Dock = System.Windows.Forms.DockStyle.Top;
            groupBox_bgSelect.Location = new System.Drawing.Point(6, 0);
            groupBox_bgSelect.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox_bgSelect.Name = "groupBox_bgSelect";
            groupBox_bgSelect.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox_bgSelect.Size = new System.Drawing.Size(396, 56);
            groupBox_bgSelect.TabIndex = 0;
            groupBox_bgSelect.TabStop = false;
            groupBox_bgSelect.Text = "Select";
            // 
            // comboBox_bg
            // 
            comboBox_bg.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBox_bg.FormattingEnabled = true;
            comboBox_bg.Items.AddRange(new object[] { "BG 0", "BG 1", "BG 2", "BG 3", "Clipdata" });
            comboBox_bg.Location = new System.Drawing.Point(10, 21);
            comboBox_bg.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            comboBox_bg.Name = "comboBox_bg";
            comboBox_bg.Size = new System.Drawing.Size(100, 23);
            comboBox_bg.TabIndex = 0;
            comboBox_bg.SelectedIndexChanged += comboBox_bg_SelectedIndexChanged;
            // 
            // radioButton_bgRLE
            // 
            radioButton_bgRLE.AutoSize = true;
            radioButton_bgRLE.Location = new System.Drawing.Point(118, 23);
            radioButton_bgRLE.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            radioButton_bgRLE.Name = "radioButton_bgRLE";
            radioButton_bgRLE.Size = new System.Drawing.Size(44, 19);
            radioButton_bgRLE.TabIndex = 1;
            radioButton_bgRLE.TabStop = true;
            radioButton_bgRLE.Text = "RLE";
            radioButton_bgRLE.UseVisualStyleBackColor = true;
            // 
            // radioButton_bgLZ77
            // 
            radioButton_bgLZ77.AutoSize = true;
            radioButton_bgLZ77.Location = new System.Drawing.Point(170, 23);
            radioButton_bgLZ77.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            radioButton_bgLZ77.Name = "radioButton_bgLZ77";
            radioButton_bgLZ77.Size = new System.Drawing.Size(50, 19);
            radioButton_bgLZ77.TabIndex = 2;
            radioButton_bgLZ77.TabStop = true;
            radioButton_bgLZ77.Text = "LZ77";
            radioButton_bgLZ77.UseVisualStyleBackColor = true;
            // 
            // tabPage_roomSprites
            // 
            tabPage_roomSprites.BackColor = System.Drawing.SystemColors.Control;
            tabPage_roomSprites.Controls.Add(groupBox_enemyOptions);
            tabPage_roomSprites.Controls.Add(groupBox_enemySelect);
            tabPage_roomSprites.Location = new System.Drawing.Point(110, 0);
            tabPage_roomSprites.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tabPage_roomSprites.Name = "tabPage_roomSprites";
            tabPage_roomSprites.Padding = new System.Windows.Forms.Padding(6, 0, 0, 3);
            tabPage_roomSprites.Size = new System.Drawing.Size(402, 303);
            tabPage_roomSprites.TabIndex = 5;
            tabPage_roomSprites.Text = "Room Sprites";
            // 
            // groupBox_enemyOptions
            // 
            groupBox_enemyOptions.Controls.Add(radioButton_enemyBlank);
            groupBox_enemyOptions.Controls.Add(radioButton_enemyCopy);
            groupBox_enemyOptions.Controls.Add(textBox_enemyOffset);
            groupBox_enemyOptions.Dock = System.Windows.Forms.DockStyle.Fill;
            groupBox_enemyOptions.Location = new System.Drawing.Point(6, 56);
            groupBox_enemyOptions.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox_enemyOptions.Name = "groupBox_enemyOptions";
            groupBox_enemyOptions.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox_enemyOptions.Size = new System.Drawing.Size(396, 244);
            groupBox_enemyOptions.TabIndex = 1;
            groupBox_enemyOptions.TabStop = false;
            groupBox_enemyOptions.Text = "Options";
            // 
            // radioButton_enemyBlank
            // 
            radioButton_enemyBlank.AutoSize = true;
            radioButton_enemyBlank.Location = new System.Drawing.Point(10, 26);
            radioButton_enemyBlank.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            radioButton_enemyBlank.Name = "radioButton_enemyBlank";
            radioButton_enemyBlank.Size = new System.Drawing.Size(54, 19);
            radioButton_enemyBlank.TabIndex = 0;
            radioButton_enemyBlank.Text = "Blank";
            radioButton_enemyBlank.UseVisualStyleBackColor = true;
            radioButton_enemyBlank.CheckedChanged += radioButton_option_CheckedChanged;
            // 
            // radioButton_enemyCopy
            // 
            radioButton_enemyCopy.AutoSize = true;
            radioButton_enemyCopy.Location = new System.Drawing.Point(10, 56);
            radioButton_enemyCopy.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            radioButton_enemyCopy.Name = "radioButton_enemyCopy";
            radioButton_enemyCopy.Size = new System.Drawing.Size(53, 19);
            radioButton_enemyCopy.TabIndex = 1;
            radioButton_enemyCopy.Text = "Copy";
            radioButton_enemyCopy.UseVisualStyleBackColor = true;
            radioButton_enemyCopy.CheckedChanged += radioButton_option_CheckedChanged;
            // 
            // textBox_enemyOffset
            // 
            textBox_enemyOffset.BorderColor = System.Drawing.Color.Black;
            textBox_enemyOffset.DisplayBorder = true;
            textBox_enemyOffset.HexSanitized = false;
            textBox_enemyOffset.HexSanitizedMaxValue = -1;
            textBox_enemyOffset.Location = new System.Drawing.Point(71, 54);
            textBox_enemyOffset.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            textBox_enemyOffset.MaxLength = 32767;
            textBox_enemyOffset.Multiline = false;
            textBox_enemyOffset.Name = "textBox_enemyOffset";
            textBox_enemyOffset.OnTextChanged = null;
            textBox_enemyOffset.Padding = new System.Windows.Forms.Padding(4, 3, 1, 2);
            textBox_enemyOffset.PlaceholderText = "";
            textBox_enemyOffset.ReadOnly = false;
            textBox_enemyOffset.ScrollBars = System.Windows.Forms.ScrollBars.None;
            textBox_enemyOffset.SelectionStart = 0;
            textBox_enemyOffset.Size = new System.Drawing.Size(100, 23);
            textBox_enemyOffset.TabIndex = 2;
            textBox_enemyOffset.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            textBox_enemyOffset.ValueBox = true;
            textBox_enemyOffset.WordWrap = true;
            // 
            // groupBox_enemySelect
            // 
            groupBox_enemySelect.Controls.Add(comboBox_enemySet);
            groupBox_enemySelect.Dock = System.Windows.Forms.DockStyle.Top;
            groupBox_enemySelect.Location = new System.Drawing.Point(6, 0);
            groupBox_enemySelect.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox_enemySelect.Name = "groupBox_enemySelect";
            groupBox_enemySelect.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox_enemySelect.Size = new System.Drawing.Size(396, 56);
            groupBox_enemySelect.TabIndex = 0;
            groupBox_enemySelect.TabStop = false;
            groupBox_enemySelect.Text = "Spriteset";
            // 
            // comboBox_enemySet
            // 
            comboBox_enemySet.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBox_enemySet.FormattingEnabled = true;
            comboBox_enemySet.Items.AddRange(new object[] { "Default", "First", "Second" });
            comboBox_enemySet.Location = new System.Drawing.Point(10, 21);
            comboBox_enemySet.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            comboBox_enemySet.Name = "comboBox_enemySet";
            comboBox_enemySet.Size = new System.Drawing.Size(100, 23);
            comboBox_enemySet.TabIndex = 0;
            // 
            // tabPage_room
            // 
            tabPage_room.BackColor = System.Drawing.SystemColors.Control;
            tabPage_room.Controls.Add(groupBox_roomOptions);
            tabPage_room.Controls.Add(groupBox_roomSelect);
            tabPage_room.Location = new System.Drawing.Point(110, 0);
            tabPage_room.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tabPage_room.Name = "tabPage_room";
            tabPage_room.Padding = new System.Windows.Forms.Padding(6, 0, 0, 3);
            tabPage_room.Size = new System.Drawing.Size(402, 303);
            tabPage_room.TabIndex = 1;
            tabPage_room.Text = "Room";
            // 
            // groupBox_roomOptions
            // 
            groupBox_roomOptions.Controls.Add(radioButton_roomBlank);
            groupBox_roomOptions.Controls.Add(label_roomWidth);
            groupBox_roomOptions.Controls.Add(textBox_roomWidth);
            groupBox_roomOptions.Controls.Add(label_roomHeight);
            groupBox_roomOptions.Controls.Add(textBox_roomHeight);
            groupBox_roomOptions.Controls.Add(chb_screens);
            groupBox_roomOptions.Controls.Add(radioButton_roomCopy);
            groupBox_roomOptions.Controls.Add(comboBox_roomCopyArea);
            groupBox_roomOptions.Controls.Add(comboBox_roomCopyRoom);
            groupBox_roomOptions.Dock = System.Windows.Forms.DockStyle.Fill;
            groupBox_roomOptions.Location = new System.Drawing.Point(6, 56);
            groupBox_roomOptions.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox_roomOptions.Name = "groupBox_roomOptions";
            groupBox_roomOptions.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox_roomOptions.Size = new System.Drawing.Size(396, 244);
            groupBox_roomOptions.TabIndex = 1;
            groupBox_roomOptions.TabStop = false;
            groupBox_roomOptions.Text = "Options";
            // 
            // radioButton_roomBlank
            // 
            radioButton_roomBlank.AutoSize = true;
            radioButton_roomBlank.Location = new System.Drawing.Point(10, 26);
            radioButton_roomBlank.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            radioButton_roomBlank.Name = "radioButton_roomBlank";
            radioButton_roomBlank.Size = new System.Drawing.Size(54, 19);
            radioButton_roomBlank.TabIndex = 0;
            radioButton_roomBlank.Text = "Blank";
            radioButton_roomBlank.UseVisualStyleBackColor = true;
            radioButton_roomBlank.CheckedChanged += radioButton_option_CheckedChanged;
            // 
            // label_roomWidth
            // 
            label_roomWidth.AutoSize = true;
            label_roomWidth.Location = new System.Drawing.Point(68, 28);
            label_roomWidth.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label_roomWidth.Name = "label_roomWidth";
            label_roomWidth.Size = new System.Drawing.Size(42, 15);
            label_roomWidth.TabIndex = 1;
            label_roomWidth.Text = "Width:";
            // 
            // textBox_roomWidth
            // 
            textBox_roomWidth.BorderColor = System.Drawing.Color.Black;
            textBox_roomWidth.DisplayBorder = true;
            textBox_roomWidth.HexSanitized = false;
            textBox_roomWidth.HexSanitizedMaxValue = -1;
            textBox_roomWidth.Location = new System.Drawing.Point(118, 24);
            textBox_roomWidth.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            textBox_roomWidth.MaxLength = 32767;
            textBox_roomWidth.Multiline = false;
            textBox_roomWidth.Name = "textBox_roomWidth";
            textBox_roomWidth.OnTextChanged = null;
            textBox_roomWidth.Padding = new System.Windows.Forms.Padding(4, 3, 1, 2);
            textBox_roomWidth.PlaceholderText = "";
            textBox_roomWidth.ReadOnly = false;
            textBox_roomWidth.ScrollBars = System.Windows.Forms.ScrollBars.None;
            textBox_roomWidth.SelectionStart = 0;
            textBox_roomWidth.Size = new System.Drawing.Size(40, 23);
            textBox_roomWidth.TabIndex = 2;
            textBox_roomWidth.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            textBox_roomWidth.ValueBox = false;
            textBox_roomWidth.WordWrap = true;
            // 
            // label_roomHeight
            // 
            label_roomHeight.AutoSize = true;
            label_roomHeight.Location = new System.Drawing.Point(166, 28);
            label_roomHeight.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label_roomHeight.Name = "label_roomHeight";
            label_roomHeight.Size = new System.Drawing.Size(46, 15);
            label_roomHeight.TabIndex = 3;
            label_roomHeight.Text = "Height:";
            // 
            // textBox_roomHeight
            // 
            textBox_roomHeight.BorderColor = System.Drawing.Color.Black;
            textBox_roomHeight.DisplayBorder = true;
            textBox_roomHeight.HexSanitized = false;
            textBox_roomHeight.HexSanitizedMaxValue = -1;
            textBox_roomHeight.Location = new System.Drawing.Point(220, 24);
            textBox_roomHeight.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            textBox_roomHeight.MaxLength = 32767;
            textBox_roomHeight.Multiline = false;
            textBox_roomHeight.Name = "textBox_roomHeight";
            textBox_roomHeight.OnTextChanged = null;
            textBox_roomHeight.Padding = new System.Windows.Forms.Padding(4, 3, 1, 2);
            textBox_roomHeight.PlaceholderText = "";
            textBox_roomHeight.ReadOnly = false;
            textBox_roomHeight.ScrollBars = System.Windows.Forms.ScrollBars.None;
            textBox_roomHeight.SelectionStart = 0;
            textBox_roomHeight.Size = new System.Drawing.Size(40, 23);
            textBox_roomHeight.TabIndex = 4;
            textBox_roomHeight.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            textBox_roomHeight.ValueBox = false;
            textBox_roomHeight.WordWrap = true;
            // 
            // chb_screens
            // 
            chb_screens.AutoSize = true;
            chb_screens.Checked = true;
            chb_screens.CheckState = System.Windows.Forms.CheckState.Checked;
            chb_screens.Location = new System.Drawing.Point(68, 53);
            chb_screens.Name = "chb_screens";
            chb_screens.Size = new System.Drawing.Size(80, 19);
            chb_screens.TabIndex = 5;
            chb_screens.Text = "as Screens";
            chb_screens.UseVisualStyleBackColor = true;
            // 
            // radioButton_roomCopy
            // 
            radioButton_roomCopy.AutoSize = true;
            radioButton_roomCopy.Location = new System.Drawing.Point(10, 86);
            radioButton_roomCopy.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            radioButton_roomCopy.Name = "radioButton_roomCopy";
            radioButton_roomCopy.Size = new System.Drawing.Size(53, 19);
            radioButton_roomCopy.TabIndex = 6;
            radioButton_roomCopy.Text = "Copy";
            radioButton_roomCopy.UseVisualStyleBackColor = true;
            radioButton_roomCopy.CheckedChanged += radioButton_option_CheckedChanged;
            // 
            // comboBox_roomCopyArea
            // 
            comboBox_roomCopyArea.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBox_roomCopyArea.FormattingEnabled = true;
            comboBox_roomCopyArea.Location = new System.Drawing.Point(71, 84);
            comboBox_roomCopyArea.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            comboBox_roomCopyArea.Name = "comboBox_roomCopyArea";
            comboBox_roomCopyArea.Size = new System.Drawing.Size(100, 23);
            comboBox_roomCopyArea.TabIndex = 7;
            comboBox_roomCopyArea.SelectedIndexChanged += comboBox_roomCopyArea_SelectedIndexChanged;
            // 
            // comboBox_roomCopyRoom
            // 
            comboBox_roomCopyRoom.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            comboBox_roomCopyRoom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBox_roomCopyRoom.FormattingEnabled = true;
            comboBox_roomCopyRoom.Location = new System.Drawing.Point(179, 84);
            comboBox_roomCopyRoom.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            comboBox_roomCopyRoom.Name = "comboBox_roomCopyRoom";
            comboBox_roomCopyRoom.Size = new System.Drawing.Size(209, 23);
            comboBox_roomCopyRoom.TabIndex = 8;
            // 
            // groupBox_roomSelect
            // 
            groupBox_roomSelect.Controls.Add(comboBox_roomArea);
            groupBox_roomSelect.Dock = System.Windows.Forms.DockStyle.Top;
            groupBox_roomSelect.Location = new System.Drawing.Point(6, 0);
            groupBox_roomSelect.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox_roomSelect.Name = "groupBox_roomSelect";
            groupBox_roomSelect.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox_roomSelect.Size = new System.Drawing.Size(396, 56);
            groupBox_roomSelect.TabIndex = 0;
            groupBox_roomSelect.TabStop = false;
            groupBox_roomSelect.Text = "Area";
            // 
            // comboBox_roomArea
            // 
            comboBox_roomArea.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBox_roomArea.FormattingEnabled = true;
            comboBox_roomArea.Location = new System.Drawing.Point(10, 21);
            comboBox_roomArea.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            comboBox_roomArea.Name = "comboBox_roomArea";
            comboBox_roomArea.Size = new System.Drawing.Size(100, 23);
            comboBox_roomArea.TabIndex = 0;
            // 
            // tabPage_tileset
            // 
            tabPage_tileset.BackColor = System.Drawing.SystemColors.Control;
            tabPage_tileset.Controls.Add(groupBox_tilesetOptions);
            tabPage_tileset.Location = new System.Drawing.Point(110, 0);
            tabPage_tileset.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tabPage_tileset.Name = "tabPage_tileset";
            tabPage_tileset.Padding = new System.Windows.Forms.Padding(6, 0, 0, 3);
            tabPage_tileset.Size = new System.Drawing.Size(402, 303);
            tabPage_tileset.TabIndex = 2;
            tabPage_tileset.Text = "Tileset";
            // 
            // groupBox_tilesetOptions
            // 
            groupBox_tilesetOptions.Controls.Add(radioButton_tilesetBlank);
            groupBox_tilesetOptions.Controls.Add(radioButton_tilesetCopy);
            groupBox_tilesetOptions.Controls.Add(comboBox_tileset);
            groupBox_tilesetOptions.Dock = System.Windows.Forms.DockStyle.Fill;
            groupBox_tilesetOptions.Location = new System.Drawing.Point(6, 0);
            groupBox_tilesetOptions.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox_tilesetOptions.Name = "groupBox_tilesetOptions";
            groupBox_tilesetOptions.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox_tilesetOptions.Size = new System.Drawing.Size(396, 300);
            groupBox_tilesetOptions.TabIndex = 0;
            groupBox_tilesetOptions.TabStop = false;
            groupBox_tilesetOptions.Text = "Options";
            // 
            // radioButton_tilesetBlank
            // 
            radioButton_tilesetBlank.AutoSize = true;
            radioButton_tilesetBlank.Location = new System.Drawing.Point(10, 26);
            radioButton_tilesetBlank.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            radioButton_tilesetBlank.Name = "radioButton_tilesetBlank";
            radioButton_tilesetBlank.Size = new System.Drawing.Size(54, 19);
            radioButton_tilesetBlank.TabIndex = 0;
            radioButton_tilesetBlank.Text = "Blank";
            radioButton_tilesetBlank.UseVisualStyleBackColor = true;
            radioButton_tilesetBlank.CheckedChanged += radioButton_option_CheckedChanged;
            // 
            // radioButton_tilesetCopy
            // 
            radioButton_tilesetCopy.AutoSize = true;
            radioButton_tilesetCopy.Location = new System.Drawing.Point(10, 56);
            radioButton_tilesetCopy.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            radioButton_tilesetCopy.Name = "radioButton_tilesetCopy";
            radioButton_tilesetCopy.Size = new System.Drawing.Size(53, 19);
            radioButton_tilesetCopy.TabIndex = 1;
            radioButton_tilesetCopy.Text = "Copy";
            radioButton_tilesetCopy.UseVisualStyleBackColor = true;
            radioButton_tilesetCopy.CheckedChanged += radioButton_option_CheckedChanged;
            // 
            // comboBox_tileset
            // 
            comboBox_tileset.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            comboBox_tileset.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBox_tileset.FormattingEnabled = true;
            comboBox_tileset.Location = new System.Drawing.Point(71, 55);
            comboBox_tileset.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            comboBox_tileset.Name = "comboBox_tileset";
            comboBox_tileset.Size = new System.Drawing.Size(317, 23);
            comboBox_tileset.TabIndex = 2;
            // 
            // tabPage_spriteset
            // 
            tabPage_spriteset.BackColor = System.Drawing.SystemColors.Control;
            tabPage_spriteset.Controls.Add(groupBox_spritesetOptions);
            tabPage_spriteset.Location = new System.Drawing.Point(110, 0);
            tabPage_spriteset.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tabPage_spriteset.Name = "tabPage_spriteset";
            tabPage_spriteset.Padding = new System.Windows.Forms.Padding(6, 0, 0, 3);
            tabPage_spriteset.Size = new System.Drawing.Size(402, 303);
            tabPage_spriteset.TabIndex = 3;
            tabPage_spriteset.Text = "Spriteset";
            // 
            // groupBox_spritesetOptions
            // 
            groupBox_spritesetOptions.Controls.Add(radioButton_spritesetBlank);
            groupBox_spritesetOptions.Controls.Add(radioButton_spritesetCopy);
            groupBox_spritesetOptions.Controls.Add(comboBox_spriteset);
            groupBox_spritesetOptions.Dock = System.Windows.Forms.DockStyle.Fill;
            groupBox_spritesetOptions.Location = new System.Drawing.Point(6, 0);
            groupBox_spritesetOptions.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox_spritesetOptions.Name = "groupBox_spritesetOptions";
            groupBox_spritesetOptions.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox_spritesetOptions.Size = new System.Drawing.Size(396, 300);
            groupBox_spritesetOptions.TabIndex = 0;
            groupBox_spritesetOptions.TabStop = false;
            groupBox_spritesetOptions.Text = "Options";
            // 
            // radioButton_spritesetBlank
            // 
            radioButton_spritesetBlank.AutoSize = true;
            radioButton_spritesetBlank.Location = new System.Drawing.Point(10, 26);
            radioButton_spritesetBlank.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            radioButton_spritesetBlank.Name = "radioButton_spritesetBlank";
            radioButton_spritesetBlank.Size = new System.Drawing.Size(54, 19);
            radioButton_spritesetBlank.TabIndex = 0;
            radioButton_spritesetBlank.Text = "Blank";
            radioButton_spritesetBlank.UseVisualStyleBackColor = true;
            radioButton_spritesetBlank.CheckedChanged += radioButton_option_CheckedChanged;
            // 
            // radioButton_spritesetCopy
            // 
            radioButton_spritesetCopy.AutoSize = true;
            radioButton_spritesetCopy.Location = new System.Drawing.Point(10, 56);
            radioButton_spritesetCopy.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            radioButton_spritesetCopy.Name = "radioButton_spritesetCopy";
            radioButton_spritesetCopy.Size = new System.Drawing.Size(53, 19);
            radioButton_spritesetCopy.TabIndex = 1;
            radioButton_spritesetCopy.Text = "Copy";
            radioButton_spritesetCopy.UseVisualStyleBackColor = true;
            radioButton_spritesetCopy.CheckedChanged += radioButton_option_CheckedChanged;
            // 
            // comboBox_spriteset
            // 
            comboBox_spriteset.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            comboBox_spriteset.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBox_spriteset.FormattingEnabled = true;
            comboBox_spriteset.Location = new System.Drawing.Point(71, 55);
            comboBox_spriteset.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            comboBox_spriteset.Name = "comboBox_spriteset";
            comboBox_spriteset.Size = new System.Drawing.Size(317, 23);
            comboBox_spriteset.TabIndex = 2;
            // 
            // tabPage_anim
            // 
            tabPage_anim.BackColor = System.Drawing.SystemColors.Control;
            tabPage_anim.Controls.Add(groupBox_animOptions);
            tabPage_anim.Controls.Add(groupBox_animSelect);
            tabPage_anim.Location = new System.Drawing.Point(110, 0);
            tabPage_anim.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tabPage_anim.Name = "tabPage_anim";
            tabPage_anim.Padding = new System.Windows.Forms.Padding(6, 0, 0, 3);
            tabPage_anim.Size = new System.Drawing.Size(402, 303);
            tabPage_anim.TabIndex = 4;
            tabPage_anim.Text = "Animation";
            // 
            // groupBox_animOptions
            // 
            groupBox_animOptions.Controls.Add(radioButton_animBlank);
            groupBox_animOptions.Controls.Add(radioButton_animCopy);
            groupBox_animOptions.Controls.Add(comboBox_animNum);
            groupBox_animOptions.Controls.Add(label_animationStates);
            groupBox_animOptions.Controls.Add(textBox_animationState);
            groupBox_animOptions.Dock = System.Windows.Forms.DockStyle.Fill;
            groupBox_animOptions.Location = new System.Drawing.Point(6, 56);
            groupBox_animOptions.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox_animOptions.Name = "groupBox_animOptions";
            groupBox_animOptions.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox_animOptions.Size = new System.Drawing.Size(396, 244);
            groupBox_animOptions.TabIndex = 1;
            groupBox_animOptions.TabStop = false;
            groupBox_animOptions.Text = "Options";
            // 
            // radioButton_animBlank
            // 
            radioButton_animBlank.AutoSize = true;
            radioButton_animBlank.Location = new System.Drawing.Point(10, 26);
            radioButton_animBlank.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            radioButton_animBlank.Name = "radioButton_animBlank";
            radioButton_animBlank.Size = new System.Drawing.Size(54, 19);
            radioButton_animBlank.TabIndex = 0;
            radioButton_animBlank.Text = "Blank";
            radioButton_animBlank.UseVisualStyleBackColor = true;
            radioButton_animBlank.CheckedChanged += radioButton_option_CheckedChanged;
            // 
            // radioButton_animCopy
            // 
            radioButton_animCopy.AutoSize = true;
            radioButton_animCopy.Location = new System.Drawing.Point(10, 56);
            radioButton_animCopy.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            radioButton_animCopy.Name = "radioButton_animCopy";
            radioButton_animCopy.Size = new System.Drawing.Size(53, 19);
            radioButton_animCopy.TabIndex = 1;
            radioButton_animCopy.Text = "Copy";
            radioButton_animCopy.UseVisualStyleBackColor = true;
            radioButton_animCopy.CheckedChanged += radioButton_option_CheckedChanged;
            // 
            // comboBox_animNum
            // 
            comboBox_animNum.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            comboBox_animNum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBox_animNum.FormattingEnabled = true;
            comboBox_animNum.Location = new System.Drawing.Point(71, 55);
            comboBox_animNum.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            comboBox_animNum.Name = "comboBox_animNum";
            comboBox_animNum.Size = new System.Drawing.Size(317, 23);
            comboBox_animNum.TabIndex = 2;
            // 
            // label_animationStates
            // 
            label_animationStates.AutoSize = true;
            label_animationStates.Location = new System.Drawing.Point(10, 88);
            label_animationStates.Name = "label_animationStates";
            label_animationStates.Size = new System.Drawing.Size(41, 15);
            label_animationStates.TabIndex = 3;
            label_animationStates.Text = "States:";
            // 
            // textBox_animationState
            // 
            textBox_animationState.BorderColor = System.Drawing.Color.Black;
            textBox_animationState.DisplayBorder = true;
            textBox_animationState.HexSanitized = false;
            textBox_animationState.HexSanitizedMaxValue = -1;
            textBox_animationState.Location = new System.Drawing.Point(71, 84);
            textBox_animationState.MaxLength = 32767;
            textBox_animationState.Multiline = false;
            textBox_animationState.Name = "textBox_animationState";
            textBox_animationState.OnTextChanged = null;
            textBox_animationState.Padding = new System.Windows.Forms.Padding(3, 3, 1, 2);
            textBox_animationState.PlaceholderText = "";
            textBox_animationState.ReadOnly = false;
            textBox_animationState.ScrollBars = System.Windows.Forms.ScrollBars.None;
            textBox_animationState.SelectionStart = 0;
            textBox_animationState.Size = new System.Drawing.Size(38, 23);
            textBox_animationState.TabIndex = 4;
            textBox_animationState.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            textBox_animationState.ValueBox = false;
            textBox_animationState.Visible = false;
            textBox_animationState.WordWrap = true;
            // 
            // groupBox_animSelect
            // 
            groupBox_animSelect.Controls.Add(radioButton_animTileset);
            groupBox_animSelect.Controls.Add(radioButton_animGfx);
            groupBox_animSelect.Controls.Add(radioButton_animPalette);
            groupBox_animSelect.Dock = System.Windows.Forms.DockStyle.Top;
            groupBox_animSelect.Location = new System.Drawing.Point(6, 0);
            groupBox_animSelect.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox_animSelect.Name = "groupBox_animSelect";
            groupBox_animSelect.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox_animSelect.Size = new System.Drawing.Size(396, 56);
            groupBox_animSelect.TabIndex = 0;
            groupBox_animSelect.TabStop = false;
            groupBox_animSelect.Text = "Select";
            // 
            // radioButton_animTileset
            // 
            radioButton_animTileset.AutoSize = true;
            radioButton_animTileset.Location = new System.Drawing.Point(10, 26);
            radioButton_animTileset.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            radioButton_animTileset.Name = "radioButton_animTileset";
            radioButton_animTileset.Size = new System.Drawing.Size(59, 19);
            radioButton_animTileset.TabIndex = 0;
            radioButton_animTileset.TabStop = true;
            radioButton_animTileset.Text = "Tileset";
            radioButton_animTileset.UseVisualStyleBackColor = true;
            radioButton_animTileset.CheckedChanged += radioButton_animation_CheckedChanged;
            // 
            // radioButton_animGfx
            // 
            radioButton_animGfx.AutoSize = true;
            radioButton_animGfx.Location = new System.Drawing.Point(77, 26);
            radioButton_animGfx.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            radioButton_animGfx.Name = "radioButton_animGfx";
            radioButton_animGfx.Size = new System.Drawing.Size(71, 19);
            radioButton_animGfx.TabIndex = 1;
            radioButton_animGfx.TabStop = true;
            radioButton_animGfx.Text = "Graphics";
            radioButton_animGfx.UseVisualStyleBackColor = true;
            radioButton_animGfx.CheckedChanged += radioButton_animation_CheckedChanged;
            // 
            // radioButton_animPalette
            // 
            radioButton_animPalette.AutoSize = true;
            radioButton_animPalette.Location = new System.Drawing.Point(156, 26);
            radioButton_animPalette.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            radioButton_animPalette.Name = "radioButton_animPalette";
            radioButton_animPalette.Size = new System.Drawing.Size(61, 19);
            radioButton_animPalette.TabIndex = 2;
            radioButton_animPalette.TabStop = true;
            radioButton_animPalette.Text = "Palette";
            radioButton_animPalette.UseVisualStyleBackColor = true;
            radioButton_animPalette.CheckedChanged += radioButton_animation_CheckedChanged;
            // 
            // tabPage_gfx
            // 
            tabPage_gfx.BackColor = System.Drawing.SystemColors.Control;
            tabPage_gfx.Controls.Add(groupBox_gfxOptions);
            tabPage_gfx.Controls.Add(groupBox_gfxFormat);
            tabPage_gfx.Location = new System.Drawing.Point(110, 0);
            tabPage_gfx.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tabPage_gfx.Name = "tabPage_gfx";
            tabPage_gfx.Padding = new System.Windows.Forms.Padding(6, 0, 0, 3);
            tabPage_gfx.Size = new System.Drawing.Size(402, 303);
            tabPage_gfx.TabIndex = 6;
            tabPage_gfx.Text = "Graphics";
            // 
            // groupBox_gfxOptions
            // 
            groupBox_gfxOptions.Controls.Add(label_gfxName);
            groupBox_gfxOptions.Controls.Add(textBox_gfxName);
            groupBox_gfxOptions.Controls.Add(label_gfxBookmark);
            groupBox_gfxOptions.Controls.Add(radioButton_gfxBlank);
            groupBox_gfxOptions.Controls.Add(label_gfxHeight);
            groupBox_gfxOptions.Controls.Add(numericUpDown_gfxHeight);
            groupBox_gfxOptions.Controls.Add(label_gfxTiles);
            groupBox_gfxOptions.Controls.Add(numericUpDown_gfxTiles);
            groupBox_gfxOptions.Controls.Add(label_gfxSize);
            groupBox_gfxOptions.Controls.Add(radioButton_gfxImport);
            groupBox_gfxOptions.Controls.Add(textBox_gfxFile);
            groupBox_gfxOptions.Controls.Add(button_gfxBrowse);
            groupBox_gfxOptions.Dock = System.Windows.Forms.DockStyle.Fill;
            groupBox_gfxOptions.Location = new System.Drawing.Point(6, 56);
            groupBox_gfxOptions.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox_gfxOptions.Name = "groupBox_gfxOptions";
            groupBox_gfxOptions.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox_gfxOptions.Size = new System.Drawing.Size(396, 244);
            groupBox_gfxOptions.TabIndex = 1;
            groupBox_gfxOptions.TabStop = false;
            groupBox_gfxOptions.Text = "Options";
            // 
            // label_gfxName
            // 
            label_gfxName.AutoSize = true;
            label_gfxName.Location = new System.Drawing.Point(10, 26);
            label_gfxName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label_gfxName.Name = "label_gfxName";
            label_gfxName.Size = new System.Drawing.Size(42, 15);
            label_gfxName.TabIndex = 0;
            label_gfxName.Text = "Name:";
            // 
            // textBox_gfxName
            // 
            textBox_gfxName.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            textBox_gfxName.BorderColor = System.Drawing.Color.Black;
            textBox_gfxName.DisplayBorder = true;
            textBox_gfxName.HexSanitized = false;
            textBox_gfxName.HexSanitizedMaxValue = -1;
            textBox_gfxName.Location = new System.Drawing.Point(80, 22);
            textBox_gfxName.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            textBox_gfxName.MaxLength = 32767;
            textBox_gfxName.Multiline = false;
            textBox_gfxName.Name = "textBox_gfxName";
            textBox_gfxName.OnTextChanged = null;
            textBox_gfxName.Padding = new System.Windows.Forms.Padding(4, 3, 1, 2);
            textBox_gfxName.PlaceholderText = "Name or Collection/Folder/Name";
            textBox_gfxName.ReadOnly = false;
            textBox_gfxName.ScrollBars = System.Windows.Forms.ScrollBars.None;
            textBox_gfxName.SelectionStart = 0;
            textBox_gfxName.Size = new System.Drawing.Size(308, 23);
            textBox_gfxName.TabIndex = 1;
            textBox_gfxName.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            textBox_gfxName.ValueBox = false;
            textBox_gfxName.WordWrap = true;
            // 
            // label_gfxBookmark
            // 
            label_gfxBookmark.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            label_gfxBookmark.AutoEllipsis = true;
            label_gfxBookmark.Location = new System.Drawing.Point(80, 52);
            label_gfxBookmark.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label_gfxBookmark.Name = "label_gfxBookmark";
            label_gfxBookmark.Size = new System.Drawing.Size(306, 23);
            label_gfxBookmark.TabIndex = 2;
            label_gfxBookmark.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // radioButton_gfxBlank
            // 
            radioButton_gfxBlank.AutoSize = true;
            radioButton_gfxBlank.Location = new System.Drawing.Point(10, 86);
            radioButton_gfxBlank.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            radioButton_gfxBlank.Name = "radioButton_gfxBlank";
            radioButton_gfxBlank.Size = new System.Drawing.Size(54, 19);
            radioButton_gfxBlank.TabIndex = 3;
            radioButton_gfxBlank.Text = "Blank";
            radioButton_gfxBlank.UseVisualStyleBackColor = true;
            radioButton_gfxBlank.CheckedChanged += radioButton_gfxOption_CheckedChanged;
            // 
            // label_gfxHeight
            // 
            label_gfxHeight.AutoSize = true;
            label_gfxHeight.Location = new System.Drawing.Point(80, 86);
            label_gfxHeight.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label_gfxHeight.Name = "label_gfxHeight";
            label_gfxHeight.Size = new System.Drawing.Size(46, 15);
            label_gfxHeight.TabIndex = 4;
            label_gfxHeight.Text = "Height:";
            // 
            // numericUpDown_gfxHeight
            // 
            numericUpDown_gfxHeight.Location = new System.Drawing.Point(133, 84);
            numericUpDown_gfxHeight.Maximum = new decimal(new int[] { 32, 0, 0, 0 });
            numericUpDown_gfxHeight.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDown_gfxHeight.Name = "numericUpDown_gfxHeight";
            numericUpDown_gfxHeight.Size = new System.Drawing.Size(55, 23);
            numericUpDown_gfxHeight.TabIndex = 5;
            numericUpDown_gfxHeight.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDown_gfxHeight.ValueChanged += numericUpDown_gfxHeight_ValueChanged;
            // 
            // label_gfxTiles
            // 
            label_gfxTiles.AutoSize = true;
            label_gfxTiles.Location = new System.Drawing.Point(195, 86);
            label_gfxTiles.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label_gfxTiles.Name = "label_gfxTiles";
            label_gfxTiles.Size = new System.Drawing.Size(34, 15);
            label_gfxTiles.TabIndex = 6;
            label_gfxTiles.Text = "Tiles:";
            // 
            // numericUpDown_gfxTiles
            // 
            numericUpDown_gfxTiles.Location = new System.Drawing.Point(236, 84);
            numericUpDown_gfxTiles.Maximum = new decimal(new int[] { 2048, 0, 0, 0 });
            numericUpDown_gfxTiles.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDown_gfxTiles.Name = "numericUpDown_gfxTiles";
            numericUpDown_gfxTiles.Size = new System.Drawing.Size(55, 23);
            numericUpDown_gfxTiles.TabIndex = 7;
            numericUpDown_gfxTiles.Value = new decimal(new int[] { 32, 0, 0, 0 });
            numericUpDown_gfxTiles.ValueChanged += numericUpDown_gfxTiles_ValueChanged;
            // 
            // label_gfxSize
            // 
            label_gfxSize.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            label_gfxSize.Location = new System.Drawing.Point(80, 143);
            label_gfxSize.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label_gfxSize.Name = "label_gfxSize";
            label_gfxSize.Size = new System.Drawing.Size(306, 23);
            label_gfxSize.TabIndex = 11;
            label_gfxSize.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // radioButton_gfxImport
            // 
            radioButton_gfxImport.AutoSize = true;
            radioButton_gfxImport.Location = new System.Drawing.Point(10, 116);
            radioButton_gfxImport.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            radioButton_gfxImport.Name = "radioButton_gfxImport";
            radioButton_gfxImport.Size = new System.Drawing.Size(61, 19);
            radioButton_gfxImport.TabIndex = 8;
            radioButton_gfxImport.Text = "Import";
            radioButton_gfxImport.UseVisualStyleBackColor = true;
            radioButton_gfxImport.CheckedChanged += radioButton_gfxOption_CheckedChanged;
            // 
            // textBox_gfxFile
            // 
            textBox_gfxFile.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            textBox_gfxFile.BorderColor = System.Drawing.Color.Black;
            textBox_gfxFile.DisplayBorder = true;
            textBox_gfxFile.HexSanitized = false;
            textBox_gfxFile.HexSanitizedMaxValue = -1;
            textBox_gfxFile.Location = new System.Drawing.Point(80, 113);
            textBox_gfxFile.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            textBox_gfxFile.MaxLength = 32767;
            textBox_gfxFile.Multiline = false;
            textBox_gfxFile.Name = "textBox_gfxFile";
            textBox_gfxFile.OnTextChanged = null;
            textBox_gfxFile.Padding = new System.Windows.Forms.Padding(4, 3, 1, 2);
            textBox_gfxFile.PlaceholderText = "No file selected";
            textBox_gfxFile.ReadOnly = true;
            textBox_gfxFile.ScrollBars = System.Windows.Forms.ScrollBars.None;
            textBox_gfxFile.SelectionStart = 0;
            textBox_gfxFile.Size = new System.Drawing.Size(268, 23);
            textBox_gfxFile.TabIndex = 9;
            textBox_gfxFile.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            textBox_gfxFile.ValueBox = false;
            textBox_gfxFile.WordWrap = true;
            // 
            // button_gfxBrowse
            // 
            button_gfxBrowse.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            button_gfxBrowse.Location = new System.Drawing.Point(356, 113);
            button_gfxBrowse.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            button_gfxBrowse.Name = "button_gfxBrowse";
            button_gfxBrowse.Size = new System.Drawing.Size(32, 23);
            button_gfxBrowse.TabIndex = 10;
            button_gfxBrowse.Text = "...";
            button_gfxBrowse.UseVisualStyleBackColor = true;
            button_gfxBrowse.Click += button_gfxBrowse_Click;
            // 
            // groupBox_gfxFormat
            // 
            groupBox_gfxFormat.Controls.Add(radioButton_gfxLZ77);
            groupBox_gfxFormat.Controls.Add(radioButton_gfxUncomp);
            groupBox_gfxFormat.Controls.Add(label_gfxWidth);
            groupBox_gfxFormat.Controls.Add(numericUpDown_gfxWidth);
            groupBox_gfxFormat.Dock = System.Windows.Forms.DockStyle.Top;
            groupBox_gfxFormat.Location = new System.Drawing.Point(6, 0);
            groupBox_gfxFormat.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox_gfxFormat.Name = "groupBox_gfxFormat";
            groupBox_gfxFormat.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox_gfxFormat.Size = new System.Drawing.Size(396, 56);
            groupBox_gfxFormat.TabIndex = 0;
            groupBox_gfxFormat.TabStop = false;
            groupBox_gfxFormat.Text = "Format";
            // 
            // radioButton_gfxLZ77
            // 
            radioButton_gfxLZ77.AutoSize = true;
            radioButton_gfxLZ77.Checked = true;
            radioButton_gfxLZ77.Location = new System.Drawing.Point(10, 26);
            radioButton_gfxLZ77.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            radioButton_gfxLZ77.Name = "radioButton_gfxLZ77";
            radioButton_gfxLZ77.Size = new System.Drawing.Size(50, 19);
            radioButton_gfxLZ77.TabIndex = 0;
            radioButton_gfxLZ77.TabStop = true;
            radioButton_gfxLZ77.Text = "LZ77";
            radioButton_gfxLZ77.UseVisualStyleBackColor = true;
            radioButton_gfxLZ77.CheckedChanged += radioButton_gfxFormat_CheckedChanged;
            // 
            // radioButton_gfxUncomp
            // 
            radioButton_gfxUncomp.AutoSize = true;
            radioButton_gfxUncomp.Location = new System.Drawing.Point(68, 26);
            radioButton_gfxUncomp.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            radioButton_gfxUncomp.Name = "radioButton_gfxUncomp";
            radioButton_gfxUncomp.Size = new System.Drawing.Size(104, 19);
            radioButton_gfxUncomp.TabIndex = 1;
            radioButton_gfxUncomp.Text = "Uncompressed";
            radioButton_gfxUncomp.UseVisualStyleBackColor = true;
            radioButton_gfxUncomp.CheckedChanged += radioButton_gfxFormat_CheckedChanged;
            // 
            // label_gfxWidth
            // 
            label_gfxWidth.AutoSize = true;
            label_gfxWidth.Location = new System.Drawing.Point(180, 28);
            label_gfxWidth.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label_gfxWidth.Name = "label_gfxWidth";
            label_gfxWidth.Size = new System.Drawing.Size(42, 15);
            label_gfxWidth.TabIndex = 2;
            label_gfxWidth.Text = "Width:";
            // 
            // numericUpDown_gfxWidth
            // 
            numericUpDown_gfxWidth.Location = new System.Drawing.Point(229, 26);
            numericUpDown_gfxWidth.Maximum = new decimal(new int[] { 32, 0, 0, 0 });
            numericUpDown_gfxWidth.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDown_gfxWidth.Name = "numericUpDown_gfxWidth";
            numericUpDown_gfxWidth.Size = new System.Drawing.Size(55, 23);
            numericUpDown_gfxWidth.TabIndex = 3;
            numericUpDown_gfxWidth.Value = new decimal(new int[] { 32, 0, 0, 0 });
            numericUpDown_gfxWidth.ValueChanged += numericUpDown_gfxWidth_ValueChanged;
            // 
            // tabPage_pal
            // 
            tabPage_pal.BackColor = System.Drawing.SystemColors.Control;
            tabPage_pal.Controls.Add(groupBox_palOptions);
            tabPage_pal.Location = new System.Drawing.Point(110, 0);
            tabPage_pal.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            tabPage_pal.Name = "tabPage_pal";
            tabPage_pal.Padding = new System.Windows.Forms.Padding(6, 0, 0, 3);
            tabPage_pal.Size = new System.Drawing.Size(402, 303);
            tabPage_pal.TabIndex = 7;
            tabPage_pal.Text = "Palette";
            // 
            // groupBox_palOptions
            // 
            groupBox_palOptions.Controls.Add(label_palName);
            groupBox_palOptions.Controls.Add(textBox_palName);
            groupBox_palOptions.Controls.Add(label_palBookmark);
            groupBox_palOptions.Controls.Add(radioButton_palBlank);
            groupBox_palOptions.Controls.Add(label_palRows);
            groupBox_palOptions.Controls.Add(numericUpDown_palRows);
            groupBox_palOptions.Controls.Add(radioButton_palImport);
            groupBox_palOptions.Controls.Add(textBox_palFile);
            groupBox_palOptions.Controls.Add(button_palBrowse);
            groupBox_palOptions.Controls.Add(label_palFormat);
            groupBox_palOptions.Controls.Add(comboBox_palFormat);
            groupBox_palOptions.Controls.Add(label_palSize);
            groupBox_palOptions.Dock = System.Windows.Forms.DockStyle.Fill;
            groupBox_palOptions.Location = new System.Drawing.Point(6, 0);
            groupBox_palOptions.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox_palOptions.Name = "groupBox_palOptions";
            groupBox_palOptions.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox_palOptions.Size = new System.Drawing.Size(396, 300);
            groupBox_palOptions.TabIndex = 0;
            groupBox_palOptions.TabStop = false;
            groupBox_palOptions.Text = "Options";
            // 
            // label_palName
            // 
            label_palName.AutoSize = true;
            label_palName.Location = new System.Drawing.Point(10, 26);
            label_palName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label_palName.Name = "label_palName";
            label_palName.Size = new System.Drawing.Size(42, 15);
            label_palName.TabIndex = 0;
            label_palName.Text = "Name:";
            // 
            // textBox_palName
            // 
            textBox_palName.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            textBox_palName.BorderColor = System.Drawing.Color.Black;
            textBox_palName.DisplayBorder = true;
            textBox_palName.HexSanitized = false;
            textBox_palName.HexSanitizedMaxValue = -1;
            textBox_palName.Location = new System.Drawing.Point(79, 21);
            textBox_palName.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            textBox_palName.MaxLength = 32767;
            textBox_palName.Multiline = false;
            textBox_palName.Name = "textBox_palName";
            textBox_palName.OnTextChanged = null;
            textBox_palName.Padding = new System.Windows.Forms.Padding(4, 3, 1, 2);
            textBox_palName.PlaceholderText = "Name or Collection/Folder/Name";
            textBox_palName.ReadOnly = false;
            textBox_palName.ScrollBars = System.Windows.Forms.ScrollBars.None;
            textBox_palName.SelectionStart = 0;
            textBox_palName.Size = new System.Drawing.Size(309, 23);
            textBox_palName.TabIndex = 1;
            textBox_palName.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            textBox_palName.ValueBox = false;
            textBox_palName.WordWrap = true;
            // 
            // label_palBookmark
            // 
            label_palBookmark.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            label_palBookmark.AutoEllipsis = true;
            label_palBookmark.Location = new System.Drawing.Point(80, 52);
            label_palBookmark.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label_palBookmark.Name = "label_palBookmark";
            label_palBookmark.Size = new System.Drawing.Size(306, 23);
            label_palBookmark.TabIndex = 2;
            label_palBookmark.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // radioButton_palBlank
            // 
            radioButton_palBlank.AutoSize = true;
            radioButton_palBlank.Location = new System.Drawing.Point(10, 86);
            radioButton_palBlank.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            radioButton_palBlank.Name = "radioButton_palBlank";
            radioButton_palBlank.Size = new System.Drawing.Size(54, 19);
            radioButton_palBlank.TabIndex = 3;
            radioButton_palBlank.Text = "Blank";
            radioButton_palBlank.UseVisualStyleBackColor = true;
            radioButton_palBlank.CheckedChanged += radioButton_palOption_CheckedChanged;
            // 
            // label_palRows
            // 
            label_palRows.AutoSize = true;
            label_palRows.Location = new System.Drawing.Point(103, 88);
            label_palRows.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label_palRows.Name = "label_palRows";
            label_palRows.Size = new System.Drawing.Size(38, 15);
            label_palRows.TabIndex = 4;
            label_palRows.Text = "Rows:";
            // 
            // numericUpDown_palRows
            // 
            numericUpDown_palRows.Location = new System.Drawing.Point(148, 82);
            numericUpDown_palRows.Maximum = new decimal(new int[] { 16, 0, 0, 0 });
            numericUpDown_palRows.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDown_palRows.Name = "numericUpDown_palRows";
            numericUpDown_palRows.Size = new System.Drawing.Size(55, 23);
            numericUpDown_palRows.TabIndex = 5;
            numericUpDown_palRows.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDown_palRows.ValueChanged += numericUpDown_palRows_ValueChanged;
            // 
            // radioButton_palImport
            // 
            radioButton_palImport.AutoSize = true;
            radioButton_palImport.Location = new System.Drawing.Point(10, 116);
            radioButton_palImport.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            radioButton_palImport.Name = "radioButton_palImport";
            radioButton_palImport.Size = new System.Drawing.Size(61, 19);
            radioButton_palImport.TabIndex = 6;
            radioButton_palImport.Text = "Import";
            radioButton_palImport.UseVisualStyleBackColor = true;
            radioButton_palImport.CheckedChanged += radioButton_palOption_CheckedChanged;
            // 
            // textBox_palFile
            // 
            textBox_palFile.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            textBox_palFile.BorderColor = System.Drawing.Color.Black;
            textBox_palFile.DisplayBorder = true;
            textBox_palFile.HexSanitized = false;
            textBox_palFile.HexSanitizedMaxValue = -1;
            textBox_palFile.Location = new System.Drawing.Point(79, 113);
            textBox_palFile.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            textBox_palFile.MaxLength = 32767;
            textBox_palFile.Multiline = false;
            textBox_palFile.Name = "textBox_palFile";
            textBox_palFile.OnTextChanged = null;
            textBox_palFile.Padding = new System.Windows.Forms.Padding(4, 3, 1, 2);
            textBox_palFile.PlaceholderText = "No file selected";
            textBox_palFile.ReadOnly = true;
            textBox_palFile.ScrollBars = System.Windows.Forms.ScrollBars.None;
            textBox_palFile.SelectionStart = 0;
            textBox_palFile.Size = new System.Drawing.Size(268, 23);
            textBox_palFile.TabIndex = 7;
            textBox_palFile.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            textBox_palFile.ValueBox = false;
            textBox_palFile.WordWrap = true;
            // 
            // button_palBrowse
            // 
            button_palBrowse.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            button_palBrowse.Location = new System.Drawing.Point(354, 113);
            button_palBrowse.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            button_palBrowse.Name = "button_palBrowse";
            button_palBrowse.Size = new System.Drawing.Size(34, 23);
            button_palBrowse.TabIndex = 8;
            button_palBrowse.Text = "...";
            button_palBrowse.UseVisualStyleBackColor = true;
            button_palBrowse.Click += button_palBrowse_Click;
            // 
            // label_palFormat
            // 
            label_palFormat.AutoSize = true;
            label_palFormat.Location = new System.Drawing.Point(10, 146);
            label_palFormat.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label_palFormat.Name = "label_palFormat";
            label_palFormat.Size = new System.Drawing.Size(48, 15);
            label_palFormat.TabIndex = 9;
            label_palFormat.Text = "Format:";
            // 
            // comboBox_palFormat
            // 
            comboBox_palFormat.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            comboBox_palFormat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBox_palFormat.FormattingEnabled = true;
            comboBox_palFormat.Items.AddRange(new object[] { "Raw (GBA)", "Tile Layer Pro (*.tpl)", "YY-CHR (*.pal)" });
            comboBox_palFormat.Location = new System.Drawing.Point(79, 142);
            comboBox_palFormat.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            comboBox_palFormat.Name = "comboBox_palFormat";
            comboBox_palFormat.Size = new System.Drawing.Size(309, 23);
            comboBox_palFormat.TabIndex = 10;
            comboBox_palFormat.SelectedIndexChanged += comboBox_palFormat_SelectedIndexChanged;
            // 
            // label_palSize
            // 
            label_palSize.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            label_palSize.AutoEllipsis = true;
            label_palSize.Location = new System.Drawing.Point(79, 168);
            label_palSize.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label_palSize.Name = "label_palSize";
            label_palSize.Size = new System.Drawing.Size(309, 23);
            label_palSize.TabIndex = 11;
            label_palSize.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // button_add
            // 
            button_add.Dock = System.Windows.Forms.DockStyle.Right;
            button_add.Enabled = false;
            button_add.Image = Properties.Resources.toolbar_add;
            button_add.Location = new System.Drawing.Point(448, 3);
            button_add.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            button_add.Name = "button_add";
            button_add.Size = new System.Drawing.Size(64, 25);
            button_add.TabIndex = 1;
            button_add.Text = "Add";
            button_add.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            button_add.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            button_add.UseVisualStyleBackColor = true;
            button_add.Click += button_add_Click;
            // 
            // button_close
            // 
            button_close.Dock = System.Windows.Forms.DockStyle.Fill;
            button_close.Location = new System.Drawing.Point(0, 0);
            button_close.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            button_close.Name = "button_close";
            button_close.Size = new System.Drawing.Size(64, 25);
            button_close.TabIndex = 2;
            button_close.Text = "Close";
            button_close.UseVisualStyleBackColor = true;
            button_close.Click += button_close_Click;
            // 
            // panel_addClose
            // 
            panel_addClose.Controls.Add(panel_close);
            panel_addClose.Controls.Add(button_add);
            panel_addClose.Dock = System.Windows.Forms.DockStyle.Bottom;
            panel_addClose.Location = new System.Drawing.Point(6, 307);
            panel_addClose.Name = "panel_addClose";
            panel_addClose.Padding = new System.Windows.Forms.Padding(0, 3, 0, 3);
            panel_addClose.Size = new System.Drawing.Size(512, 31);
            panel_addClose.TabIndex = 3;
            // 
            // panel_close
            // 
            panel_close.Controls.Add(button_close);
            panel_close.Dock = System.Windows.Forms.DockStyle.Right;
            panel_close.Location = new System.Drawing.Point(378, 3);
            panel_close.Name = "panel_close";
            panel_close.Padding = new System.Windows.Forms.Padding(0, 0, 6, 0);
            panel_close.Size = new System.Drawing.Size(70, 25);
            panel_close.TabIndex = 3;
            // 
            // FormAdd
            // 
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            ClientSize = new System.Drawing.Size(524, 341);
            Controls.Add(tabControl);
            Controls.Add(panel_addClose);
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            MinimumSize = new System.Drawing.Size(540, 380);
            Name = "FormAdd";
            Padding = new System.Windows.Forms.Padding(6, 3, 6, 3);
            Text = "Add";
            tabControl.ResumeLayout(false);
            tabPage_bg.ResumeLayout(false);
            groupBox_bgOptions.ResumeLayout(false);
            groupBox_bgOptions.PerformLayout();
            groupBox_bgSelect.ResumeLayout(false);
            groupBox_bgSelect.PerformLayout();
            tabPage_roomSprites.ResumeLayout(false);
            groupBox_enemyOptions.ResumeLayout(false);
            groupBox_enemyOptions.PerformLayout();
            groupBox_enemySelect.ResumeLayout(false);
            tabPage_room.ResumeLayout(false);
            groupBox_roomOptions.ResumeLayout(false);
            groupBox_roomOptions.PerformLayout();
            groupBox_roomSelect.ResumeLayout(false);
            tabPage_tileset.ResumeLayout(false);
            groupBox_tilesetOptions.ResumeLayout(false);
            groupBox_tilesetOptions.PerformLayout();
            tabPage_spriteset.ResumeLayout(false);
            groupBox_spritesetOptions.ResumeLayout(false);
            groupBox_spritesetOptions.PerformLayout();
            tabPage_anim.ResumeLayout(false);
            groupBox_animOptions.ResumeLayout(false);
            groupBox_animOptions.PerformLayout();
            groupBox_animSelect.ResumeLayout(false);
            groupBox_animSelect.PerformLayout();
            tabPage_gfx.ResumeLayout(false);
            groupBox_gfxOptions.ResumeLayout(false);
            groupBox_gfxOptions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_gfxHeight).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_gfxTiles).EndInit();
            groupBox_gfxFormat.ResumeLayout(false);
            groupBox_gfxFormat.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_gfxWidth).EndInit();
            tabPage_pal.ResumeLayout(false);
            groupBox_palOptions.ResumeLayout(false);
            groupBox_palOptions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_palRows).EndInit();
            panel_addClose.ResumeLayout(false);
            panel_close.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private mage.Theming.CustomControls.ListTabControl tabControl;
        private System.Windows.Forms.TabPage tabPage_bg;
        private System.Windows.Forms.TabPage tabPage_room;
        private mage.Theming.CustomControls.FlatComboBox comboBox_bg;
        private System.Windows.Forms.RadioButton radioButton_bgCopy;
        private System.Windows.Forms.RadioButton radioButton_bgBlank;
        private mage.Theming.CustomControls.FlatTextBox textBox_bgOffset;
        private System.Windows.Forms.Button button_add;
        private System.Windows.Forms.TabPage tabPage_tileset;
        private System.Windows.Forms.TabPage tabPage_spriteset;
        private System.Windows.Forms.TabPage tabPage_anim;
        private System.Windows.Forms.Button button_close;
        private System.Windows.Forms.RadioButton radioButton_bgLZ77;
        private System.Windows.Forms.RadioButton radioButton_bgRLE;
        private System.Windows.Forms.GroupBox groupBox_bgSelect;
        private System.Windows.Forms.GroupBox groupBox_bgOptions;
        private System.Windows.Forms.TabPage tabPage_roomSprites;
        private System.Windows.Forms.GroupBox groupBox_enemySelect;
        private System.Windows.Forms.GroupBox groupBox_enemyOptions;
        private mage.Theming.CustomControls.FlatComboBox comboBox_enemySet;
        private System.Windows.Forms.RadioButton radioButton_enemyBlank;
        private System.Windows.Forms.RadioButton radioButton_enemyCopy;
        private mage.Theming.CustomControls.FlatTextBox textBox_enemyOffset;
        private System.Windows.Forms.GroupBox groupBox_roomSelect;
        private System.Windows.Forms.GroupBox groupBox_roomOptions;
        private mage.Theming.CustomControls.FlatComboBox comboBox_roomArea;
        private System.Windows.Forms.RadioButton radioButton_roomBlank;
        private System.Windows.Forms.RadioButton radioButton_roomCopy;
        private mage.Theming.CustomControls.FlatComboBox comboBox_roomCopyArea;
        private mage.Theming.CustomControls.FlatTextBox textBox_roomHeight;
        private mage.Theming.CustomControls.FlatTextBox textBox_roomWidth;
        private mage.Theming.CustomControls.FlatComboBox comboBox_roomCopyRoom;
        private System.Windows.Forms.Label label_roomHeight;
        private System.Windows.Forms.Label label_roomWidth;
        private System.Windows.Forms.RadioButton radioButton_animGfx;
        private System.Windows.Forms.RadioButton radioButton_animPalette;
        private System.Windows.Forms.RadioButton radioButton_animTileset;
        private System.Windows.Forms.GroupBox groupBox_animSelect;
        private System.Windows.Forms.GroupBox groupBox_tilesetOptions;
        private mage.Theming.CustomControls.FlatComboBox comboBox_tileset;
        private System.Windows.Forms.RadioButton radioButton_tilesetBlank;
        private System.Windows.Forms.RadioButton radioButton_tilesetCopy;
        private System.Windows.Forms.GroupBox groupBox_spritesetOptions;
        private mage.Theming.CustomControls.FlatComboBox comboBox_spriteset;
        private System.Windows.Forms.RadioButton radioButton_spritesetBlank;
        private System.Windows.Forms.RadioButton radioButton_spritesetCopy;
        private System.Windows.Forms.GroupBox groupBox_animOptions;
        private System.Windows.Forms.RadioButton radioButton_animBlank;
        private System.Windows.Forms.RadioButton radioButton_animCopy;
        private mage.Theming.CustomControls.FlatComboBox comboBox_animNum;
        private System.Windows.Forms.CheckBox chb_screens;
        private System.Windows.Forms.Label label_animationStates;
        private Theming.CustomControls.FlatTextBox textBox_animationState;
        private System.Windows.Forms.TabPage tabPage_gfx;
        private System.Windows.Forms.GroupBox groupBox_gfxFormat;
        private System.Windows.Forms.RadioButton radioButton_gfxLZ77;
        private System.Windows.Forms.RadioButton radioButton_gfxUncomp;
        private System.Windows.Forms.Label label_gfxWidth;
        private mage.Theming.CustomControls.FlatNumericUpDown numericUpDown_gfxWidth;
        private System.Windows.Forms.GroupBox groupBox_gfxOptions;
        private System.Windows.Forms.Label label_gfxName;
        private mage.Theming.CustomControls.FlatTextBox textBox_gfxName;
        private System.Windows.Forms.Label label_gfxBookmark;
        private System.Windows.Forms.RadioButton radioButton_gfxBlank;
        private System.Windows.Forms.Label label_gfxHeight;
        private mage.Theming.CustomControls.FlatNumericUpDown numericUpDown_gfxHeight;
        private System.Windows.Forms.Label label_gfxTiles;
        private mage.Theming.CustomControls.FlatNumericUpDown numericUpDown_gfxTiles;
        private System.Windows.Forms.Label label_gfxSize;
        private System.Windows.Forms.RadioButton radioButton_gfxImport;
        private mage.Theming.CustomControls.FlatTextBox textBox_gfxFile;
        private System.Windows.Forms.Button button_gfxBrowse;
        private System.Windows.Forms.TabPage tabPage_pal;
        private System.Windows.Forms.GroupBox groupBox_palOptions;
        private System.Windows.Forms.Label label_palName;
        private mage.Theming.CustomControls.FlatTextBox textBox_palName;
        private System.Windows.Forms.Label label_palBookmark;
        private System.Windows.Forms.RadioButton radioButton_palBlank;
        private System.Windows.Forms.Label label_palRows;
        private mage.Theming.CustomControls.FlatNumericUpDown numericUpDown_palRows;
        private System.Windows.Forms.RadioButton radioButton_palImport;
        private mage.Theming.CustomControls.FlatTextBox textBox_palFile;
        private System.Windows.Forms.Button button_palBrowse;
        private System.Windows.Forms.Label label_palFormat;
        private mage.Theming.CustomControls.FlatComboBox comboBox_palFormat;
        private System.Windows.Forms.Label label_palSize;
        private System.Windows.Forms.Panel panel_addClose;
        private System.Windows.Forms.Panel panel_close;
    }
}
