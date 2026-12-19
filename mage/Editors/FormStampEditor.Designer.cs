namespace mage
{
    partial class FormStampEditor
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
            splitContainer_main = new System.Windows.Forms.SplitContainer();
            groupBox_tileset = new System.Windows.Forms.GroupBox();
            panel_tileset = new mage.Controls.ExtendedPanel();
            tileView = new mage.Controls.TileDisplay();
            toolStrip_tileset = new System.Windows.Forms.ToolStrip();
            button_tilesZoomIn = new System.Windows.Forms.ToolStripButton();
            button_tilesZoomOut = new System.Windows.Forms.ToolStripButton();
            label_tilesZoom = new System.Windows.Forms.ToolStripLabel();
            panel_clipdata = new System.Windows.Forms.Panel();
            comboBox_clipdata = new mage.Theming.CustomControls.FlatComboBox();
            label_clipdata = new System.Windows.Forms.Label();
            panel_top = new System.Windows.Forms.Panel();
            groupBox_layers = new System.Windows.Forms.GroupBox();
            checkBox_viewBG3 = new System.Windows.Forms.CheckBox();
            checkBox_editCLP = new System.Windows.Forms.CheckBox();
            checkBox_viewCLP = new System.Windows.Forms.CheckBox();
            checkBox_editBG2 = new System.Windows.Forms.CheckBox();
            checkBox_viewBG2 = new System.Windows.Forms.CheckBox();
            checkBox_editBG1 = new System.Windows.Forms.CheckBox();
            checkBox_viewBG1 = new System.Windows.Forms.CheckBox();
            checkBox_editBG0 = new System.Windows.Forms.CheckBox();
            checkBox_viewBG0 = new System.Windows.Forms.CheckBox();
            label_edit = new System.Windows.Forms.Label();
            label_view = new System.Windows.Forms.Label();
            groupBox_data = new System.Windows.Forms.GroupBox();
            label_stampCount = new System.Windows.Forms.Label();
            comboBox_tileset = new mage.Theming.CustomControls.FlatComboBox();
            label_tilesetID = new System.Windows.Forms.Label();
            splitContainer_right = new System.Windows.Forms.SplitContainer();
            groupBox_stamp = new System.Windows.Forms.GroupBox();
            panel_canvas = new mage.Controls.ExtendedPanel();
            button_createCollection = new System.Windows.Forms.Button();
            canvasView = new mage.Controls.TileDisplay();
            toolStrip_canvas = new System.Windows.Forms.ToolStrip();
            button_undo = new System.Windows.Forms.ToolStripButton();
            button_redo = new System.Windows.Forms.ToolStripButton();
            toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            button_clearStamp = new System.Windows.Forms.ToolStripButton();
            toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            button_grid = new System.Windows.Forms.ToolStripButton();
            toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            button_zoomIn = new System.Windows.Forms.ToolStripButton();
            button_zoomOut = new System.Windows.Forms.ToolStripButton();
            label_zoom = new System.Windows.Forms.ToolStripLabel();
            statusStrip = new System.Windows.Forms.StatusStrip();
            statusLabel_changes = new System.Windows.Forms.ToolStripStatusLabel();
            statusLabel_size = new System.Windows.Forms.ToolStripStatusLabel();
            statusButton_import = new System.Windows.Forms.ToolStripDropDownButton();
            button_importCollection = new System.Windows.Forms.ToolStripMenuItem();
            button_importStamp = new System.Windows.Forms.ToolStripMenuItem();
            statusButton_export = new System.Windows.Forms.ToolStripDropDownButton();
            button_exportCollection = new System.Windows.Forms.ToolStripMenuItem();
            button_exportStamp = new System.Windows.Forms.ToolStripMenuItem();
            button_apply = new System.Windows.Forms.ToolStripDropDownButton();
            groupBox_stamps = new System.Windows.Forms.GroupBox();
            stampList = new mage.Controls.StampList();
            panel_listButtons = new System.Windows.Forms.TableLayoutPanel();
            button_delete = new System.Windows.Forms.Button();
            button_add = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)splitContainer_main).BeginInit();
            splitContainer_main.Panel1.SuspendLayout();
            splitContainer_main.Panel2.SuspendLayout();
            splitContainer_main.SuspendLayout();
            groupBox_tileset.SuspendLayout();
            toolStrip_tileset.SuspendLayout();
            panel_tileset.SuspendLayout();
            panel_clipdata.SuspendLayout();
            panel_top.SuspendLayout();
            groupBox_layers.SuspendLayout();
            groupBox_data.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer_right).BeginInit();
            splitContainer_right.Panel1.SuspendLayout();
            splitContainer_right.Panel2.SuspendLayout();
            splitContainer_right.SuspendLayout();
            groupBox_stamp.SuspendLayout();
            panel_canvas.SuspendLayout();
            toolStrip_canvas.SuspendLayout();
            statusStrip.SuspendLayout();
            groupBox_stamps.SuspendLayout();
            panel_listButtons.SuspendLayout();
            SuspendLayout();
            //
            // splitContainer_main
            //
            splitContainer_main.Dock = System.Windows.Forms.DockStyle.Fill;
            splitContainer_main.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            splitContainer_main.Location = new System.Drawing.Point(0, 0);
            splitContainer_main.Name = "splitContainer_main";
            //
            // splitContainer_main.Panel1
            //
            splitContainer_main.Panel1.Controls.Add(groupBox_tileset);
            splitContainer_main.Panel1.Controls.Add(panel_clipdata);
            splitContainer_main.Panel1.Controls.Add(panel_top);
            splitContainer_main.Panel1.Padding = new System.Windows.Forms.Padding(4, 4, 0, 4);
            splitContainer_main.Panel1MinSize = 200;
            //
            // splitContainer_main.Panel2
            //
            splitContainer_main.Panel2.Controls.Add(splitContainer_right);
            splitContainer_main.Size = new System.Drawing.Size(984, 611);
            splitContainer_main.SplitterDistance = 290;
            splitContainer_main.TabIndex = 0;
            //
            // groupBox_tileset
            //
            groupBox_tileset.Controls.Add(panel_tileset);
            groupBox_tileset.Controls.Add(toolStrip_tileset);
            groupBox_tileset.Dock = System.Windows.Forms.DockStyle.Fill;
            groupBox_tileset.Location = new System.Drawing.Point(4, 162);
            groupBox_tileset.Name = "groupBox_tileset";
            groupBox_tileset.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox_tileset.Size = new System.Drawing.Size(286, 445);
            groupBox_tileset.TabIndex = 2;
            groupBox_tileset.TabStop = false;
            groupBox_tileset.Text = "Tileset";
            //
            // panel_tileset
            //
            panel_tileset.AutoScroll = true;
            panel_tileset.Controls.Add(tileView);
            panel_tileset.Dock = System.Windows.Forms.DockStyle.Fill;
            panel_tileset.Location = new System.Drawing.Point(4, 44);
            panel_tileset.Name = "panel_tileset";
            panel_tileset.Size = new System.Drawing.Size(278, 398);
            panel_tileset.TabIndex = 0;
            //
            // toolStrip_tileset
            //
            toolStrip_tileset.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            toolStrip_tileset.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { button_tilesZoomIn, button_tilesZoomOut, label_tilesZoom });
            toolStrip_tileset.Location = new System.Drawing.Point(4, 19);
            toolStrip_tileset.Name = "toolStrip_tileset";
            toolStrip_tileset.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            toolStrip_tileset.Size = new System.Drawing.Size(278, 25);
            toolStrip_tileset.TabIndex = 1;
            //
            // button_tilesZoomIn
            //
            button_tilesZoomIn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            button_tilesZoomIn.Image = Properties.Resources.zoom_in;
            button_tilesZoomIn.ImageTransparentColor = System.Drawing.Color.Magenta;
            button_tilesZoomIn.Name = "button_tilesZoomIn";
            button_tilesZoomIn.Size = new System.Drawing.Size(23, 22);
            button_tilesZoomIn.Text = "Zoom in";
            button_tilesZoomIn.Click += button_tilesZoomIn_Click;
            //
            // button_tilesZoomOut
            //
            button_tilesZoomOut.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            button_tilesZoomOut.Image = Properties.Resources.zoom_out;
            button_tilesZoomOut.ImageTransparentColor = System.Drawing.Color.Magenta;
            button_tilesZoomOut.Name = "button_tilesZoomOut";
            button_tilesZoomOut.Size = new System.Drawing.Size(23, 22);
            button_tilesZoomOut.Text = "Zoom out";
            button_tilesZoomOut.Click += button_tilesZoomOut_Click;
            //
            // label_tilesZoom
            //
            label_tilesZoom.Name = "label_tilesZoom";
            label_tilesZoom.Size = new System.Drawing.Size(35, 22);
            label_tilesZoom.Text = "100%";
            //
            // tileView
            //
            tileView.BackColor = System.Drawing.Color.FromArgb(32, 32, 32);
            tileView.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            tileView.Location = new System.Drawing.Point(0, 0);
            tileView.Name = "tileView";
            tileView.Size = new System.Drawing.Size(256, 256);
            tileView.TabIndex = 0;
            tileView.TabStop = false;
            tileView.TileMouseDown += tileView_TileMouseDown;
            tileView.TileMouseUp += tileView_TileMouseUp;
            tileView.TileMouseMove += tileView_TileMouseMove;
            tileView.Scrolled += tileView_Scrolled;
            tileView.MouseLeave += tileView_MouseLeave;
            //
            // panel_clipdata
            //
            panel_clipdata.Controls.Add(comboBox_clipdata);
            panel_clipdata.Controls.Add(label_clipdata);
            panel_clipdata.Dock = System.Windows.Forms.DockStyle.Top;
            panel_clipdata.Location = new System.Drawing.Point(4, 132);
            panel_clipdata.Name = "panel_clipdata";
            panel_clipdata.Padding = new System.Windows.Forms.Padding(0, 3, 0, 3);
            panel_clipdata.Size = new System.Drawing.Size(286, 30);
            panel_clipdata.TabIndex = 1;
            //
            // comboBox_clipdata
            //
            comboBox_clipdata.BorderColor = System.Drawing.Color.Gray;
            comboBox_clipdata.ButtonColor = System.Drawing.SystemColors.Window;
            comboBox_clipdata.Dock = System.Windows.Forms.DockStyle.Fill;
            comboBox_clipdata.DropDownHeight = 300;
            comboBox_clipdata.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBox_clipdata.DropDownWidth = 300;
            comboBox_clipdata.FormattingEnabled = true;
            comboBox_clipdata.IntegralHeight = false;
            comboBox_clipdata.Location = new System.Drawing.Point(61, 3);
            comboBox_clipdata.Name = "comboBox_clipdata";
            comboBox_clipdata.Size = new System.Drawing.Size(225, 23);
            comboBox_clipdata.TabIndex = 1;
            //
            // label_clipdata
            //
            label_clipdata.Dock = System.Windows.Forms.DockStyle.Left;
            label_clipdata.Location = new System.Drawing.Point(0, 3);
            label_clipdata.Name = "label_clipdata";
            label_clipdata.Size = new System.Drawing.Size(61, 24);
            label_clipdata.TabIndex = 0;
            label_clipdata.Text = "Clipdata:";
            label_clipdata.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // panel_top
            //
            panel_top.Controls.Add(groupBox_layers);
            panel_top.Controls.Add(groupBox_data);
            panel_top.Dock = System.Windows.Forms.DockStyle.Top;
            panel_top.Location = new System.Drawing.Point(4, 4);
            panel_top.Name = "panel_top";
            panel_top.Size = new System.Drawing.Size(286, 128);
            panel_top.TabIndex = 0;
            //
            // groupBox_layers
            //
            groupBox_layers.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            groupBox_layers.Controls.Add(checkBox_viewBG3);
            groupBox_layers.Controls.Add(checkBox_editCLP);
            groupBox_layers.Controls.Add(checkBox_viewCLP);
            groupBox_layers.Controls.Add(checkBox_editBG2);
            groupBox_layers.Controls.Add(checkBox_viewBG2);
            groupBox_layers.Controls.Add(checkBox_editBG1);
            groupBox_layers.Controls.Add(checkBox_viewBG1);
            groupBox_layers.Controls.Add(checkBox_editBG0);
            groupBox_layers.Controls.Add(checkBox_viewBG0);
            groupBox_layers.Controls.Add(label_edit);
            groupBox_layers.Controls.Add(label_view);
            groupBox_layers.Location = new System.Drawing.Point(124, 0);
            groupBox_layers.Name = "groupBox_layers";
            groupBox_layers.Size = new System.Drawing.Size(162, 124);
            groupBox_layers.TabIndex = 1;
            groupBox_layers.TabStop = false;
            groupBox_layers.Text = "Layers";
            //
            // checkBox_viewBG3
            //
            checkBox_viewBG3.AutoSize = true;
            checkBox_viewBG3.Location = new System.Drawing.Point(8, 101);
            checkBox_viewBG3.Name = "checkBox_viewBG3";
            checkBox_viewBG3.Size = new System.Drawing.Size(76, 19);
            checkBox_viewBG3.TabIndex = 10;
            checkBox_viewBG3.Text = "BG3 color";
            checkBox_viewBG3.UseVisualStyleBackColor = true;
            checkBox_viewBG3.CheckedChanged += checkBox_view_CheckedChanged;
            //
            // checkBox_editCLP
            //
            checkBox_editCLP.AutoSize = true;
            checkBox_editCLP.Location = new System.Drawing.Point(88, 83);
            checkBox_editCLP.Name = "checkBox_editCLP";
            checkBox_editCLP.Size = new System.Drawing.Size(48, 19);
            checkBox_editCLP.TabIndex = 9;
            checkBox_editCLP.Text = "Clip";
            checkBox_editCLP.UseVisualStyleBackColor = true;
            checkBox_editCLP.CheckedChanged += checkBox_editCLP_CheckedChanged;
            //
            // checkBox_viewCLP
            //
            checkBox_viewCLP.AutoSize = true;
            checkBox_viewCLP.Location = new System.Drawing.Point(8, 83);
            checkBox_viewCLP.Name = "checkBox_viewCLP";
            checkBox_viewCLP.Size = new System.Drawing.Size(48, 19);
            checkBox_viewCLP.TabIndex = 8;
            checkBox_viewCLP.Text = "Clip";
            checkBox_viewCLP.UseVisualStyleBackColor = true;
            checkBox_viewCLP.CheckedChanged += checkBox_view_CheckedChanged;
            //
            // checkBox_editBG2
            //
            checkBox_editBG2.AutoSize = true;
            checkBox_editBG2.Location = new System.Drawing.Point(88, 65);
            checkBox_editBG2.Name = "checkBox_editBG2";
            checkBox_editBG2.Size = new System.Drawing.Size(47, 19);
            checkBox_editBG2.TabIndex = 7;
            checkBox_editBG2.Text = "BG2";
            checkBox_editBG2.UseVisualStyleBackColor = true;
            checkBox_editBG2.CheckedChanged += checkBox_editBG_CheckedChanged;
            //
            // checkBox_viewBG2
            //
            checkBox_viewBG2.AutoSize = true;
            checkBox_viewBG2.Location = new System.Drawing.Point(8, 65);
            checkBox_viewBG2.Name = "checkBox_viewBG2";
            checkBox_viewBG2.Size = new System.Drawing.Size(47, 19);
            checkBox_viewBG2.TabIndex = 6;
            checkBox_viewBG2.Text = "BG2";
            checkBox_viewBG2.UseVisualStyleBackColor = true;
            checkBox_viewBG2.CheckedChanged += checkBox_view_CheckedChanged;
            //
            // checkBox_editBG1
            //
            checkBox_editBG1.AutoSize = true;
            checkBox_editBG1.Location = new System.Drawing.Point(88, 47);
            checkBox_editBG1.Name = "checkBox_editBG1";
            checkBox_editBG1.Size = new System.Drawing.Size(47, 19);
            checkBox_editBG1.TabIndex = 5;
            checkBox_editBG1.Text = "BG1";
            checkBox_editBG1.UseVisualStyleBackColor = true;
            checkBox_editBG1.CheckedChanged += checkBox_editBG_CheckedChanged;
            //
            // checkBox_viewBG1
            //
            checkBox_viewBG1.AutoSize = true;
            checkBox_viewBG1.Location = new System.Drawing.Point(8, 47);
            checkBox_viewBG1.Name = "checkBox_viewBG1";
            checkBox_viewBG1.Size = new System.Drawing.Size(47, 19);
            checkBox_viewBG1.TabIndex = 4;
            checkBox_viewBG1.Text = "BG1";
            checkBox_viewBG1.UseVisualStyleBackColor = true;
            checkBox_viewBG1.CheckedChanged += checkBox_view_CheckedChanged;
            //
            // checkBox_editBG0
            //
            checkBox_editBG0.AutoSize = true;
            checkBox_editBG0.Location = new System.Drawing.Point(88, 29);
            checkBox_editBG0.Name = "checkBox_editBG0";
            checkBox_editBG0.Size = new System.Drawing.Size(47, 19);
            checkBox_editBG0.TabIndex = 3;
            checkBox_editBG0.Text = "BG0";
            checkBox_editBG0.UseVisualStyleBackColor = true;
            checkBox_editBG0.CheckedChanged += checkBox_editBG_CheckedChanged;
            //
            // checkBox_viewBG0
            //
            checkBox_viewBG0.AutoSize = true;
            checkBox_viewBG0.Location = new System.Drawing.Point(8, 29);
            checkBox_viewBG0.Name = "checkBox_viewBG0";
            checkBox_viewBG0.Size = new System.Drawing.Size(47, 19);
            checkBox_viewBG0.TabIndex = 2;
            checkBox_viewBG0.Text = "BG0";
            checkBox_viewBG0.UseVisualStyleBackColor = true;
            checkBox_viewBG0.CheckedChanged += checkBox_view_CheckedChanged;
            //
            // label_edit
            //
            label_edit.AutoSize = true;
            label_edit.Location = new System.Drawing.Point(86, 14);
            label_edit.Name = "label_edit";
            label_edit.Size = new System.Drawing.Size(27, 15);
            label_edit.TabIndex = 1;
            label_edit.Text = "Edit";
            //
            // label_view
            //
            label_view.AutoSize = true;
            label_view.Location = new System.Drawing.Point(6, 14);
            label_view.Name = "label_view";
            label_view.Size = new System.Drawing.Size(32, 15);
            label_view.TabIndex = 0;
            label_view.Text = "View";
            //
            // groupBox_data
            //
            groupBox_data.Controls.Add(label_stampCount);
            groupBox_data.Controls.Add(comboBox_tileset);
            groupBox_data.Controls.Add(label_tilesetID);
            groupBox_data.Location = new System.Drawing.Point(0, 0);
            groupBox_data.Name = "groupBox_data";
            groupBox_data.Size = new System.Drawing.Size(118, 124);
            groupBox_data.TabIndex = 0;
            groupBox_data.TabStop = false;
            groupBox_data.Text = "Collection";
            //
            // label_stampCount
            //
            label_stampCount.Location = new System.Drawing.Point(6, 72);
            label_stampCount.Name = "label_stampCount";
            label_stampCount.Size = new System.Drawing.Size(106, 45);
            label_stampCount.TabIndex = 2;
            label_stampCount.Text = "No collection";
            //
            // comboBox_tileset
            //
            comboBox_tileset.BorderColor = System.Drawing.Color.Gray;
            comboBox_tileset.ButtonColor = System.Drawing.SystemColors.Window;
            comboBox_tileset.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBox_tileset.FormattingEnabled = true;
            comboBox_tileset.Location = new System.Drawing.Point(6, 40);
            comboBox_tileset.Name = "comboBox_tileset";
            comboBox_tileset.Size = new System.Drawing.Size(106, 23);
            comboBox_tileset.TabIndex = 1;
            comboBox_tileset.SelectedIndexChanged += comboBox_tileset_SelectedIndexChanged;
            //
            // label_tilesetID
            //
            label_tilesetID.AutoSize = true;
            label_tilesetID.Location = new System.Drawing.Point(6, 20);
            label_tilesetID.Name = "label_tilesetID";
            label_tilesetID.Size = new System.Drawing.Size(58, 15);
            label_tilesetID.TabIndex = 0;
            label_tilesetID.Text = "Tileset ID:";
            //
            // splitContainer_right
            //
            splitContainer_right.Dock = System.Windows.Forms.DockStyle.Fill;
            splitContainer_right.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            splitContainer_right.Location = new System.Drawing.Point(0, 0);
            splitContainer_right.Name = "splitContainer_right";
            //
            // splitContainer_right.Panel1
            //
            splitContainer_right.Panel1.Controls.Add(groupBox_stamp);
            splitContainer_right.Panel1.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            splitContainer_right.Panel1MinSize = 200;
            //
            // splitContainer_right.Panel2
            //
            splitContainer_right.Panel2.Controls.Add(groupBox_stamps);
            splitContainer_right.Panel2.Padding = new System.Windows.Forms.Padding(0, 4, 4, 4);
            splitContainer_right.Panel2MinSize = 96;
            splitContainer_right.Size = new System.Drawing.Size(690, 611);
            splitContainer_right.SplitterDistance = 510;
            splitContainer_right.TabIndex = 0;
            //
            // groupBox_stamp
            //
            groupBox_stamp.Controls.Add(panel_canvas);
            groupBox_stamp.Controls.Add(toolStrip_canvas);
            groupBox_stamp.Controls.Add(statusStrip);
            groupBox_stamp.Dock = System.Windows.Forms.DockStyle.Fill;
            groupBox_stamp.Location = new System.Drawing.Point(0, 4);
            groupBox_stamp.Name = "groupBox_stamp";
            groupBox_stamp.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox_stamp.Size = new System.Drawing.Size(510, 603);
            groupBox_stamp.TabIndex = 0;
            groupBox_stamp.TabStop = false;
            groupBox_stamp.Text = "Stamp";
            //
            // panel_canvas
            //
            panel_canvas.AutoScroll = true;
            panel_canvas.Controls.Add(button_createCollection);
            panel_canvas.Controls.Add(canvasView);
            panel_canvas.Dock = System.Windows.Forms.DockStyle.Fill;
            panel_canvas.Location = new System.Drawing.Point(4, 44);
            panel_canvas.Name = "panel_canvas";
            panel_canvas.Size = new System.Drawing.Size(502, 534);
            panel_canvas.TabIndex = 1;
            panel_canvas.Resize += panel_canvas_Resize;
            //
            // button_createCollection
            //
            button_createCollection.Anchor = System.Windows.Forms.AnchorStyles.None;
            button_createCollection.Location = new System.Drawing.Point(171, 242);
            button_createCollection.Name = "button_createCollection";
            button_createCollection.Size = new System.Drawing.Size(160, 50);
            button_createCollection.TabIndex = 1;
            button_createCollection.Text = "Create new collection";
            button_createCollection.UseVisualStyleBackColor = true;
            button_createCollection.Click += button_createCollection_Click;
            //
            // canvasView
            //
            canvasView.BackColor = System.Drawing.Color.FromArgb(32, 32, 32);
            canvasView.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            canvasView.Location = new System.Drawing.Point(0, 0);
            canvasView.Name = "canvasView";
            canvasView.Size = new System.Drawing.Size(256, 256);
            canvasView.TabIndex = 0;
            canvasView.TabStop = false;
            canvasView.Tag = "unthemed";
            canvasView.TileMouseDown += canvasView_TileMouseDown;
            canvasView.TileMouseUp += canvasView_TileMouseUp;
            canvasView.TileMouseMove += canvasView_TileMouseMove;
            canvasView.Scrolled += canvasView_Scrolled;
            canvasView.MouseLeave += canvasView_MouseLeave;
            //
            // toolStrip_canvas
            //
            toolStrip_canvas.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            toolStrip_canvas.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { button_undo, button_redo, toolStripSeparator3, button_clearStamp, toolStripSeparator1, button_grid, toolStripSeparator2, button_zoomIn, button_zoomOut, label_zoom });
            toolStrip_canvas.Location = new System.Drawing.Point(4, 19);
            toolStrip_canvas.Name = "toolStrip_canvas";
            toolStrip_canvas.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            toolStrip_canvas.Size = new System.Drawing.Size(502, 25);
            toolStrip_canvas.TabIndex = 0;
            //
            // button_undo
            //
            button_undo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            button_undo.Enabled = false;
            button_undo.Image = Properties.Resources.toolbar_undo;
            button_undo.ImageTransparentColor = System.Drawing.Color.Magenta;
            button_undo.Name = "button_undo";
            button_undo.Size = new System.Drawing.Size(23, 22);
            button_undo.Text = "Undo (Ctrl+Z)";
            button_undo.Click += button_undo_Click;
            //
            // button_redo
            //
            button_redo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            button_redo.Enabled = false;
            button_redo.Image = Properties.Resources.toolbar_redo;
            button_redo.ImageTransparentColor = System.Drawing.Color.Magenta;
            button_redo.Name = "button_redo";
            button_redo.Size = new System.Drawing.Size(23, 22);
            button_redo.Text = "Redo (Ctrl+Y)";
            button_redo.Click += button_redo_Click;
            //
            // toolStripSeparator3
            //
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new System.Drawing.Size(6, 25);
            //
            // button_clearStamp
            //
            button_clearStamp.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            button_clearStamp.Image = Properties.Resources.delete;
            button_clearStamp.ImageTransparentColor = System.Drawing.Color.Magenta;
            button_clearStamp.Name = "button_clearStamp";
            button_clearStamp.Size = new System.Drawing.Size(23, 22);
            button_clearStamp.Text = "Clear the edited layers of the stamp";
            button_clearStamp.Click += button_clearStamp_Click;
            //
            // toolStripSeparator1
            //
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            //
            // button_grid
            //
            button_grid.Checked = true;
            button_grid.CheckState = System.Windows.Forms.CheckState.Checked;
            button_grid.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            button_grid.Image = Properties.Resources.grid;
            button_grid.ImageTransparentColor = System.Drawing.Color.Magenta;
            button_grid.Name = "button_grid";
            button_grid.Size = new System.Drawing.Size(23, 22);
            button_grid.Text = "Show grid";
            button_grid.Click += button_grid_Click;
            //
            // toolStripSeparator2
            //
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
            //
            // button_zoomIn
            //
            button_zoomIn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            button_zoomIn.Image = Properties.Resources.zoom_in;
            button_zoomIn.ImageTransparentColor = System.Drawing.Color.Magenta;
            button_zoomIn.Name = "button_zoomIn";
            button_zoomIn.Size = new System.Drawing.Size(23, 22);
            button_zoomIn.Text = "Zoom in";
            button_zoomIn.Click += button_zoomIn_Click;
            //
            // button_zoomOut
            //
            button_zoomOut.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            button_zoomOut.Image = Properties.Resources.zoom_out;
            button_zoomOut.ImageTransparentColor = System.Drawing.Color.Magenta;
            button_zoomOut.Name = "button_zoomOut";
            button_zoomOut.Size = new System.Drawing.Size(23, 22);
            button_zoomOut.Text = "Zoom out";
            button_zoomOut.Click += button_zoomOut_Click;
            //
            // label_zoom
            //
            label_zoom.Name = "label_zoom";
            label_zoom.Size = new System.Drawing.Size(35, 22);
            label_zoom.Text = "200%";
            //
            // statusStrip
            //
            statusStrip.Dock = System.Windows.Forms.DockStyle.Bottom;
            statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { statusLabel_changes, statusLabel_size, statusButton_import, statusButton_export, button_apply });
            statusStrip.Location = new System.Drawing.Point(4, 578);
            statusStrip.Name = "statusStrip";
            statusStrip.SizingGrip = false;
            statusStrip.Size = new System.Drawing.Size(502, 22);
            statusStrip.TabIndex = 2;
            //
            // statusLabel_changes
            //
            statusLabel_changes.Name = "statusLabel_changes";
            statusLabel_changes.Size = new System.Drawing.Size(0, 17);
            //
            // statusLabel_size
            //
            statusLabel_size.Name = "statusLabel_size";
            statusLabel_size.Size = new System.Drawing.Size(316, 17);
            statusLabel_size.Spring = true;
            statusLabel_size.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // statusButton_import
            //
            statusButton_import.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            statusButton_import.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { button_importCollection, button_importStamp });
            statusButton_import.Name = "statusButton_import";
            statusButton_import.Size = new System.Drawing.Size(56, 20);
            statusButton_import.Text = "Import";
            //
            // button_importCollection
            //
            button_importCollection.Name = "button_importCollection";
            button_importCollection.Size = new System.Drawing.Size(180, 22);
            button_importCollection.Text = "Stamp Collection...";
            button_importCollection.Click += button_importCollection_Click;
            //
            // button_importStamp
            //
            button_importStamp.Name = "button_importStamp";
            button_importStamp.Size = new System.Drawing.Size(180, 22);
            button_importStamp.Text = "Stamp...";
            button_importStamp.Click += button_importStamp_Click;
            //
            // statusButton_export
            //
            statusButton_export.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            statusButton_export.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { button_exportCollection, button_exportStamp });
            statusButton_export.Name = "statusButton_export";
            statusButton_export.Size = new System.Drawing.Size(53, 20);
            statusButton_export.Text = "Export";
            statusButton_export.DropDownOpening += statusButton_export_DropDownOpening;
            //
            // button_exportCollection
            //
            button_exportCollection.Name = "button_exportCollection";
            button_exportCollection.Size = new System.Drawing.Size(180, 22);
            button_exportCollection.Text = "Stamp Collection...";
            button_exportCollection.Click += button_exportCollection_Click;
            //
            // button_exportStamp
            //
            button_exportStamp.Name = "button_exportStamp";
            button_exportStamp.Size = new System.Drawing.Size(180, 22);
            button_exportStamp.Text = "Selected Stamp...";
            button_exportStamp.Click += button_exportStamp_Click;
            //
            // button_apply
            //
            button_apply.Enabled = false;
            button_apply.Image = Properties.Resources.toolbar_save;
            button_apply.ImageTransparentColor = System.Drawing.Color.Magenta;
            button_apply.Name = "button_apply";
            button_apply.ShowDropDownArrow = false;
            button_apply.Size = new System.Drawing.Size(58, 20);
            button_apply.Text = "Apply";
            button_apply.Click += button_apply_Click;
            //
            // groupBox_stamps
            //
            groupBox_stamps.Controls.Add(stampList);
            groupBox_stamps.Controls.Add(panel_listButtons);
            groupBox_stamps.Dock = System.Windows.Forms.DockStyle.Fill;
            groupBox_stamps.Location = new System.Drawing.Point(0, 4);
            groupBox_stamps.Name = "groupBox_stamps";
            groupBox_stamps.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            groupBox_stamps.Size = new System.Drawing.Size(172, 603);
            groupBox_stamps.TabIndex = 0;
            groupBox_stamps.TabStop = false;
            groupBox_stamps.Text = "Stamps";
            //
            // stampList
            //
            stampList.AutoScroll = true;
            stampList.Dock = System.Windows.Forms.DockStyle.Fill;
            stampList.EmptyText = "No stamps";
            stampList.Location = new System.Drawing.Point(4, 19);
            stampList.Name = "stampList";
            stampList.Padding = new System.Windows.Forms.Padding(2);
            stampList.Size = new System.Drawing.Size(164, 549);
            stampList.TabIndex = 0;
            stampList.SelectedIndexChanged += stampList_SelectedIndexChanged;
            //
            // panel_listButtons
            //
            panel_listButtons.ColumnCount = 2;
            panel_listButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            panel_listButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            panel_listButtons.Controls.Add(button_delete, 0, 0);
            panel_listButtons.Controls.Add(button_add, 1, 0);
            panel_listButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            panel_listButtons.Location = new System.Drawing.Point(4, 568);
            panel_listButtons.Name = "panel_listButtons";
            panel_listButtons.RowCount = 1;
            panel_listButtons.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            panel_listButtons.Size = new System.Drawing.Size(164, 32);
            panel_listButtons.TabIndex = 1;
            //
            // button_delete
            //
            button_delete.Dock = System.Windows.Forms.DockStyle.Fill;
            button_delete.Location = new System.Drawing.Point(3, 3);
            button_delete.Name = "button_delete";
            button_delete.Size = new System.Drawing.Size(76, 26);
            button_delete.TabIndex = 0;
            button_delete.Text = "Delete";
            button_delete.UseVisualStyleBackColor = true;
            button_delete.Click += button_delete_Click;
            //
            // button_add
            //
            button_add.Dock = System.Windows.Forms.DockStyle.Fill;
            button_add.Location = new System.Drawing.Point(85, 3);
            button_add.Name = "button_add";
            button_add.Size = new System.Drawing.Size(76, 26);
            button_add.TabIndex = 1;
            button_add.Text = "Add";
            button_add.UseVisualStyleBackColor = true;
            button_add.Click += button_add_Click;
            //
            // FormStampEditor
            //
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            ClientSize = new System.Drawing.Size(984, 611);
            Controls.Add(splitContainer_main);
            KeyPreview = true;
            MinimumSize = new System.Drawing.Size(800, 480);
            Name = "FormStampEditor";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Stamp Editor";
            FormClosing += FormStampEditor_FormClosing;
            KeyDown += FormStampEditor_KeyDown;
            splitContainer_main.Panel1.ResumeLayout(false);
            splitContainer_main.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer_main).EndInit();
            splitContainer_main.ResumeLayout(false);
            groupBox_tileset.ResumeLayout(false);
            groupBox_tileset.PerformLayout();
            toolStrip_tileset.ResumeLayout(false);
            toolStrip_tileset.PerformLayout();
            panel_tileset.ResumeLayout(false);
            panel_clipdata.ResumeLayout(false);
            panel_top.ResumeLayout(false);
            groupBox_layers.ResumeLayout(false);
            groupBox_layers.PerformLayout();
            groupBox_data.ResumeLayout(false);
            groupBox_data.PerformLayout();
            splitContainer_right.Panel1.ResumeLayout(false);
            splitContainer_right.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer_right).EndInit();
            splitContainer_right.ResumeLayout(false);
            groupBox_stamp.ResumeLayout(false);
            groupBox_stamp.PerformLayout();
            panel_canvas.ResumeLayout(false);
            toolStrip_canvas.ResumeLayout(false);
            toolStrip_canvas.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            groupBox_stamps.ResumeLayout(false);
            panel_listButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer_main;
        private System.Windows.Forms.GroupBox groupBox_tileset;
        private mage.Controls.ExtendedPanel panel_tileset;
        private mage.Controls.TileDisplay tileView;
        private System.Windows.Forms.ToolStrip toolStrip_tileset;
        private System.Windows.Forms.ToolStripButton button_tilesZoomIn;
        private System.Windows.Forms.ToolStripButton button_tilesZoomOut;
        private System.Windows.Forms.ToolStripLabel label_tilesZoom;
        private System.Windows.Forms.ToolStripButton button_undo;
        private System.Windows.Forms.ToolStripButton button_redo;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.Panel panel_clipdata;
        private mage.Theming.CustomControls.FlatComboBox comboBox_clipdata;
        private System.Windows.Forms.Label label_clipdata;
        private System.Windows.Forms.Panel panel_top;
        private System.Windows.Forms.GroupBox groupBox_layers;
        private System.Windows.Forms.CheckBox checkBox_viewBG3;
        private System.Windows.Forms.CheckBox checkBox_editCLP;
        private System.Windows.Forms.CheckBox checkBox_viewCLP;
        private System.Windows.Forms.CheckBox checkBox_editBG2;
        private System.Windows.Forms.CheckBox checkBox_viewBG2;
        private System.Windows.Forms.CheckBox checkBox_editBG1;
        private System.Windows.Forms.CheckBox checkBox_viewBG1;
        private System.Windows.Forms.CheckBox checkBox_editBG0;
        private System.Windows.Forms.CheckBox checkBox_viewBG0;
        private System.Windows.Forms.Label label_edit;
        private System.Windows.Forms.Label label_view;
        private System.Windows.Forms.GroupBox groupBox_data;
        private System.Windows.Forms.Label label_stampCount;
        private mage.Theming.CustomControls.FlatComboBox comboBox_tileset;
        private System.Windows.Forms.Label label_tilesetID;
        private System.Windows.Forms.SplitContainer splitContainer_right;
        private System.Windows.Forms.GroupBox groupBox_stamp;
        private mage.Controls.ExtendedPanel panel_canvas;
        private System.Windows.Forms.Button button_createCollection;
        private mage.Controls.TileDisplay canvasView;
        private System.Windows.Forms.ToolStrip toolStrip_canvas;
        private System.Windows.Forms.ToolStripButton button_clearStamp;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton button_grid;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton button_zoomIn;
        private System.Windows.Forms.ToolStripButton button_zoomOut;
        private System.Windows.Forms.ToolStripLabel label_zoom;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel_changes;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel_size;
        private System.Windows.Forms.ToolStripDropDownButton button_apply;
        private System.Windows.Forms.GroupBox groupBox_stamps;
        private mage.Controls.StampList stampList;
        private System.Windows.Forms.TableLayoutPanel panel_listButtons;
        private System.Windows.Forms.Button button_delete;
        private System.Windows.Forms.Button button_add;
        private System.Windows.Forms.ToolStripDropDownButton statusButton_import;
        private System.Windows.Forms.ToolStripMenuItem button_importCollection;
        private System.Windows.Forms.ToolStripMenuItem button_importStamp;
        private System.Windows.Forms.ToolStripDropDownButton statusButton_export;
        private System.Windows.Forms.ToolStripMenuItem button_exportCollection;
        private System.Windows.Forms.ToolStripMenuItem button_exportStamp;
    }
}
