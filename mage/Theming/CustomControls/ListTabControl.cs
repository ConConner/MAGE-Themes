using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace mage.Theming.CustomControls
{
    /// <summary>
    /// A <see cref="TabControl"/> whose tab headers are shown as a flat list on the left, like a settings menu.
    /// <para>
    /// It is a real TabControl underneath (left aligned, fixed size tabs), so the WinForms designer works like it does
    /// for a normal TabControl: add/remove tabs, click a header to switch pages, drop controls onto pages.
    /// Only the painting and the page area are replaced.
    /// </para>
    /// Headers don't scroll: if there are more tabs than fit the height, Windows wraps them into another column,
    /// which this control doesn't draw. Keep the control tall enough for its tabs.
    /// </summary>
    public class ListTabControl : TabControl
    {
        private int headerWidth = 110;
        private int itemHeight = 28;
        private int hotIndex = -1;

        public ListTabControl()
        {
            SetStyle(ControlStyles.UserPaint
                | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw, true);

            base.Alignment = TabAlignment.Left;
            base.Multiline = true;  // Windows requires it for left aligned tabs
            base.SizeMode = TabSizeMode.Fixed;
            UpdateItemSize();
        }

        #region Layout properties

        /// <summary>Width of the header list on the left, including the separator line.</summary>
        [Category("Layout"), DefaultValue(110)]
        [Description("Width of the header list on the left, including the separator line.")]
        public int HeaderWidth
        {
            get => headerWidth;
            set
            {
                value = Math.Max(value, 20);
                if (headerWidth == value) return;
                headerWidth = value;
                UpdateItemSize();
                RelayoutPages();
            }
        }

        /// <summary>Height of one header row.</summary>
        [Category("Layout"), DefaultValue(28)]
        [Description("Height of one header row.")]
        public int ItemHeight
        {
            get => itemHeight;
            set
            {
                value = Math.Max(value, 12);
                if (itemHeight == value) return;
                itemHeight = value;
                UpdateItemSize();
                Invalidate();
            }
        }

        private void UpdateItemSize()
        {
            // for left aligned tabs Windows swaps the meaning: Width is the row height, Height the column width.
            // The native tabs are only used for hit testing (clicks, designer), so they span the whole header column.
            base.ItemSize = new Size(itemHeight, Math.Max(headerWidth - HeaderMargin * 2, 1));
        }

        /// <summary>Gap Windows leaves between the control's edge and the native tabs.</summary>
        private const int HeaderMargin = 2;

        /// <summary>The page area: everything right of the header column, without the native 3D border.</summary>
        public override Rectangle DisplayRectangle
        {
            get
            {
                Rectangle client = ClientRectangle;
                // leave the bottom row free for the border line, pages would paint over it otherwise
                int height = bottomBorder ? client.Height - 1 : client.Height;
                return new Rectangle(headerWidth, 0, Math.Max(client.Width - headerWidth, 0), Math.Max(height, 0));
            }
        }

        private void RelayoutPages()
        {
            // TabPage.SetBoundsCore always snaps to the parent's DisplayRectangle, so re-setting any bounds is enough
            Rectangle display = DisplayRectangle;
            foreach (TabPage page in TabPages) page.Bounds = display;
            Invalidate();
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            RelayoutPages();
        }

        // Fixed by this control, hidden so the designer doesn't serialize or offer them.
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new TabAlignment Alignment { get => base.Alignment; set { } }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new bool Multiline { get => base.Multiline; set { } }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new TabSizeMode SizeMode { get => base.SizeMode; set { } }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new Size ItemSize { get => base.ItemSize; set { } }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new TabAppearance Appearance { get => base.Appearance; set { } }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new TabDrawMode DrawMode { get => base.DrawMode; set { } }

        #endregion

        private bool bottomBorder = false;
        /// <summary>Draws a line along the bottom edge of the whole control, in <see cref="SeparatorColor"/>.</summary>
        [Category("Appearance"), DefaultValue(false)]
        [Description("Draws a line along the bottom edge of the whole control, in SeparatorColor.")]
        public bool BottomBorder
        {
            get => bottomBorder;
            set
            {
                if (bottomBorder == value) return;
                bottomBorder = value;
                RelayoutPages();
            }
        }

        #region Colors

        // TabControl ignores BackColor, so it is stored here. All colors are set by ThemeSwitcher at runtime and are
        // Color.Empty in the designer, where the Effective* fallbacks are used instead.
        private Color backColor = Color.Empty;

        [Category("Appearance")]
        public override Color BackColor
        {
            get => backColor;
            set { backColor = value; Invalidate(); }
        }
        public override void ResetBackColor() => BackColor = Color.Empty;
        private bool ShouldSerializeBackColor() => !backColor.IsEmpty;

        private Color separatorColor = Color.Empty;
        /// <summary>Color of the line between the header list and the pages.</summary>
        [Category("Appearance")]
        public Color SeparatorColor
        {
            get => separatorColor;
            set { separatorColor = value; Invalidate(); }
        }
        public void ResetSeparatorColor() => SeparatorColor = Color.Empty;
        private bool ShouldSerializeSeparatorColor() => !separatorColor.IsEmpty;

        private Color selectedBackColor = Color.Empty;
        /// <summary>Background of the selected header row.</summary>
        [Category("Appearance")]
        public Color SelectedBackColor
        {
            get => selectedBackColor;
            set { selectedBackColor = value; Invalidate(); }
        }
        public void ResetSelectedBackColor() => SelectedBackColor = Color.Empty;
        private bool ShouldSerializeSelectedBackColor() => !selectedBackColor.IsEmpty;

        private Color selectedForeColor = Color.Empty;
        /// <summary>Text color of the selected header row.</summary>
        [Category("Appearance")]
        public Color SelectedForeColor
        {
            get => selectedForeColor;
            set { selectedForeColor = value; Invalidate(); }
        }
        public void ResetSelectedForeColor() => SelectedForeColor = Color.Empty;
        private bool ShouldSerializeSelectedForeColor() => !selectedForeColor.IsEmpty;

        private Color EffectiveBackColor => backColor.IsEmpty ? SystemColors.Control : backColor;
        private Color EffectiveSeparatorColor => separatorColor.IsEmpty ? SystemColors.ControlDark : separatorColor;
        private Color EffectiveSelectedBackColor => selectedBackColor.IsEmpty ? SystemColors.Highlight : selectedBackColor;
        private Color EffectiveSelectedForeColor => selectedForeColor.IsEmpty ? SystemColors.HighlightText : selectedForeColor;
        private Color EffectiveHotBackColor => Color.FromArgb(0x40, EffectiveSelectedBackColor);

        #endregion

        #region Painting

        /// <summary>Bounds of header row <paramref name="index"/>, spanning the whole header column.</summary>
        public Rectangle GetHeaderRect(int index)
        {
            Rectangle tab = GetTabRect(index);
            return new Rectangle(0, tab.Y, headerWidth - 1, tab.Height);
        }

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            // everything is drawn in OnPaint
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(EffectiveBackColor);

            for (int i = 0; i < TabCount; i++)
                DrawHeader(g, i);

            using Pen separator = new Pen(EffectiveSeparatorColor);
            g.DrawLine(separator, headerWidth - 1, 0, headerWidth - 1, Height);
            if (bottomBorder)
                g.DrawLine(separator, 0, Height - 1, Width, Height - 1);
        }

        private void DrawHeader(Graphics g, int index)
        {
            TabPage page = TabPages[index];
            Rectangle row = GetHeaderRect(index);
            bool selected = index == SelectedIndex;

            Color textColor = EffectiveForeColor(page);
            if (selected)
            {
                using SolidBrush brush = new SolidBrush(EffectiveSelectedBackColor);
                g.FillRectangle(brush, row);
                textColor = EffectiveSelectedForeColor;
            }
            else if (index == hotIndex)
            {
                using SolidBrush brush = new SolidBrush(EffectiveHotBackColor);
                g.FillRectangle(brush, row);
            }

            Rectangle textRect = Rectangle.Inflate(row, -8, 0);

            Image icon = GetIcon(page);
            if (icon != null)
            {
                int y = row.Y + (row.Height - icon.Height) / 2;
                g.DrawImage(icon, textRect.X, y, icon.Width, icon.Height);
                textRect.X += icon.Width + 6;
                textRect.Width -= icon.Width + 6;
            }

            TextRenderer.DrawText(g, page.Text, Font, textRect, textColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
                TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);

            if (selected && Focused && ShowFocusCues)
            {
                ControlPaint.DrawFocusRectangle(g, Rectangle.Inflate(row, -2, -2), textColor, EffectiveSelectedBackColor);
            }
        }

        private Color EffectiveForeColor(TabPage page)
        {
            Color fore = ForeColor;
            return page.Enabled ? fore : Color.FromArgb(0x80, fore);
        }

        private Image GetIcon(TabPage page)
        {
            if (ImageList == null) return null;
            if (page.ImageIndex >= 0 && page.ImageIndex < ImageList.Images.Count) return ImageList.Images[page.ImageIndex];
            if (!string.IsNullOrEmpty(page.ImageKey) && ImageList.Images.ContainsKey(page.ImageKey)) return ImageList.Images[page.ImageKey];
            return null;
        }

        protected override void OnSelectedIndexChanged(EventArgs e)
        {
            base.OnSelectedIndexChanged(e);
            Invalidate();
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            Invalidate();
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            Invalidate();
        }

        #endregion

        #region Mouse

        private int HeaderIndexAt(Point p)
        {
            if (p.X < 0 || p.X >= headerWidth) return -1;
            for (int i = 0; i < TabCount; i++)
                if (GetHeaderRect(i).Contains(p)) return i;
            return -1;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);

            // the native tabs leave a small margin on each side, make the whole row clickable
            if (e.Button == MouseButtons.Left)
            {
                int index = HeaderIndexAt(e.Location);
                if (index != -1 && index != SelectedIndex && TabPages[index].Enabled) SelectedIndex = index;
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            SetHotIndex(HeaderIndexAt(e.Location));
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            SetHotIndex(-1);
        }

        private void SetHotIndex(int index)
        {
            if (hotIndex == index) return;
            hotIndex = index;
            Invalidate(new Rectangle(0, 0, headerWidth, Height));
        }

        #endregion
    }
}
