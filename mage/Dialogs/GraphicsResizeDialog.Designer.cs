namespace mage.Dialogs
{
    partial class GraphicsResizeDialog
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
            label_current = new System.Windows.Forms.Label();
            label_tiles = new System.Windows.Forms.Label();
            numericUpDown_tiles = new mage.Theming.CustomControls.FlatNumericUpDown();
            label_height = new System.Windows.Forms.Label();
            numericUpDown_height = new mage.Theming.CustomControls.FlatNumericUpDown();
            label_info = new System.Windows.Forms.Label();
            button_ok = new System.Windows.Forms.Button();
            button_cancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_tiles).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_height).BeginInit();
            SuspendLayout();
            //
            // label_current
            //
            label_current.AutoSize = true;
            label_current.Location = new System.Drawing.Point(12, 12);
            label_current.Name = "label_current";
            label_current.Size = new System.Drawing.Size(120, 15);
            label_current.TabIndex = 0;
            label_current.Text = "Current: 0 tiles (0 x 0)";
            //
            // label_tiles
            //
            label_tiles.AutoSize = true;
            label_tiles.Location = new System.Drawing.Point(12, 42);
            label_tiles.Name = "label_tiles";
            label_tiles.Size = new System.Drawing.Size(64, 15);
            label_tiles.TabIndex = 1;
            label_tiles.Text = "Tile count:";
            //
            // numericUpDown_tiles
            //
            numericUpDown_tiles.Location = new System.Drawing.Point(110, 40);
            numericUpDown_tiles.Maximum = new decimal(new int[] { 2048, 0, 0, 0 });
            numericUpDown_tiles.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDown_tiles.Name = "numericUpDown_tiles";
            numericUpDown_tiles.Size = new System.Drawing.Size(80, 23);
            numericUpDown_tiles.TabIndex = 2;
            numericUpDown_tiles.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDown_tiles.ValueChanged += numericUpDown_tiles_ValueChanged;
            //
            // label_height
            //
            label_height.AutoSize = true;
            label_height.Location = new System.Drawing.Point(12, 71);
            label_height.Name = "label_height";
            label_height.Size = new System.Drawing.Size(85, 15);
            label_height.TabIndex = 3;
            label_height.Text = "Height (rows):";
            //
            // numericUpDown_height
            //
            numericUpDown_height.Location = new System.Drawing.Point(110, 69);
            numericUpDown_height.Maximum = new decimal(new int[] { 2048, 0, 0, 0 });
            numericUpDown_height.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDown_height.Name = "numericUpDown_height";
            numericUpDown_height.Size = new System.Drawing.Size(80, 23);
            numericUpDown_height.TabIndex = 4;
            numericUpDown_height.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDown_height.ValueChanged += numericUpDown_height_ValueChanged;
            //
            // label_info
            //
            label_info.Location = new System.Drawing.Point(12, 100);
            label_info.Name = "label_info";
            label_info.Size = new System.Drawing.Size(178, 32);
            label_info.TabIndex = 5;
            label_info.Text = "New size: 0x0 bytes";
            //
            // button_ok
            //
            button_ok.DialogResult = System.Windows.Forms.DialogResult.OK;
            button_ok.Location = new System.Drawing.Point(34, 140);
            button_ok.Name = "button_ok";
            button_ok.Size = new System.Drawing.Size(75, 25);
            button_ok.TabIndex = 6;
            button_ok.Text = "OK";
            button_ok.UseVisualStyleBackColor = true;
            //
            // button_cancel
            //
            button_cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            button_cancel.Location = new System.Drawing.Point(115, 140);
            button_cancel.Name = "button_cancel";
            button_cancel.Size = new System.Drawing.Size(75, 25);
            button_cancel.TabIndex = 7;
            button_cancel.Text = "Cancel";
            button_cancel.UseVisualStyleBackColor = true;
            //
            // GraphicsResizeDialog
            //
            AcceptButton = button_ok;
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            CancelButton = button_cancel;
            ClientSize = new System.Drawing.Size(202, 177);
            Controls.Add(label_current);
            Controls.Add(label_tiles);
            Controls.Add(numericUpDown_tiles);
            Controls.Add(label_height);
            Controls.Add(numericUpDown_height);
            Controls.Add(label_info);
            Controls.Add(button_ok);
            Controls.Add(button_cancel);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "GraphicsResizeDialog";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Resize Graphics";
            ((System.ComponentModel.ISupportInitialize)numericUpDown_tiles).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_height).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label_current;
        private System.Windows.Forms.Label label_tiles;
        private mage.Theming.CustomControls.FlatNumericUpDown numericUpDown_tiles;
        private System.Windows.Forms.Label label_height;
        private mage.Theming.CustomControls.FlatNumericUpDown numericUpDown_height;
        private System.Windows.Forms.Label label_info;
        private System.Windows.Forms.Button button_ok;
        private System.Windows.Forms.Button button_cancel;
    }
}
