using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Windows.Forms;

namespace mage.Theming
{
    /// <summary>
    /// Themes a plain <see cref="ListView"/> in Details view. Attached once per ListView by
    /// <see cref="ThemeSwitcher"/>; every draw reads <see cref="ThemeSwitcher.ProjectTheme"/>
    /// so switching themes only needs an invalidate, not new event handlers.
    /// <para>
    /// Fixes two things owner-draw events alone can't:
    /// <list type="bullet">
    /// <item>Native <c>GridLines</c> are drawn by the control in a system color on top of
    /// owner-drawn rows. They are turned off and drawn here in the theme color instead.</item>
    /// <item>The header control paints the area to the right of the last column itself,
    /// after all DrawColumnHeader calls, so it can't be covered from that event. The header
    /// window is subclassed and that filler area is painted over after its WM_PAINT.</item>
    /// </list>
    /// </para>
    /// </summary>
    [SupportedOSPlatform("windows")]
    internal sealed class ListViewThemer
    {
        private static readonly ConditionalWeakTable<ListView, ListViewThemer> attached = new();

        private readonly ListView lv;
        private readonly bool drawGrid;
        private HeaderWindow header;

        private static readonly StringFormat textFormat = new StringFormat
        {
            Alignment = StringAlignment.Near,
            LineAlignment = StringAlignment.Center,
            Trimming = StringTrimming.EllipsisCharacter,
            FormatFlags = StringFormatFlags.NoWrap
        };

        public static void Apply(ListView lv)
        {
            if (!attached.TryGetValue(lv, out _))
                attached.Add(lv, new ListViewThemer(lv));
            // Invalidate(true) uses RDW_ALLCHILDREN, so the native header repaints too
            lv.Invalidate(true);
        }

        private ListViewThemer(ListView lv)
        {
            this.lv = lv;

            // Keep the designer's GridLines choice, but draw the lines ourselves
            drawGrid = lv.GridLines;
            lv.GridLines = false;

            lv.OwnerDraw = true;
            lv.BorderStyle = BorderStyle.None;

            lv.ColumnWidthChanged += (_, _) => lv.Invalidate(true);
            lv.DrawColumnHeader += DrawColumnHeader;
            lv.DrawItem += (_, e) => e.DrawDefault = lv.View != View.Details;
            lv.DrawSubItem += DrawSubItem;

            lv.HandleCreated += (_, _) => AttachHeader();
            lv.HandleDestroyed += (_, _) => { header?.ReleaseHandle(); header = null; };
            if (lv.IsHandleCreated) AttachHeader();
        }

        private void AttachHeader()
        {
            header?.ReleaseHandle();
            header = null;

            IntPtr hwnd = SendMessage(lv.Handle, LVM_GETHEADER, IntPtr.Zero, IntPtr.Zero);
            if (hwnd == IntPtr.Zero) return;

            header = new HeaderWindow();
            header.AssignHandle(hwnd);
        }

        private void DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            ColorTheme theme = ThemeSwitcher.ProjectTheme;
            using var backBrush = new SolidBrush(theme.BackgroundColor);
            using var textBrush = new SolidBrush(theme.TextColor);
            using var borderPen = new Pen(theme.SecondaryOutline);

            e.Graphics.FillRectangle(backBrush, e.Bounds);
            e.Graphics.DrawLine(borderPen, e.Bounds.Left, e.Bounds.Bottom - 1,
                                e.Bounds.Right - 1, e.Bounds.Bottom - 1);
            e.Graphics.DrawLine(borderPen, e.Bounds.Right - 1, e.Bounds.Top,
                                e.Bounds.Right - 1, e.Bounds.Bottom - 1);

            var textRect = new Rectangle(e.Bounds.X + 4, e.Bounds.Y,
                                         e.Bounds.Width - 8, e.Bounds.Height);
            using var font = new Font(lv.Font, FontStyle.Bold);
            e.Graphics.DrawString(e.Header.Text, font, textBrush, textRect, textFormat);
        }

        private void DrawSubItem(object sender, DrawListViewSubItemEventArgs e)
        {
            ColorTheme theme = ThemeSwitcher.ProjectTheme;
            bool isSelected = e.Item.Selected;
            var backColor = isSelected ? theme.AccentColor : theme.BackgroundColor;
            var textColor = isSelected ? theme.TextColorHighlight : theme.TextColor;

            // For column 0 the event can report the whole row's bounds; clamp to the column
            Rectangle bounds = e.Bounds;
            if (e.ColumnIndex == 0 && e.Header != null)
                bounds.Width = Math.Min(bounds.Width, e.Header.Width);

            using var backBrush = new SolidBrush(backColor);
            using var textBrush = new SolidBrush(textColor);

            e.Graphics.FillRectangle(backBrush, bounds);

            int textX = bounds.X + 4;
            int availableWidth = bounds.Width - 8;

            if (e.ColumnIndex == 0 && lv.SmallImageList != null &&
                e.Item.ImageIndex >= 0 &&
                e.Item.ImageIndex < lv.SmallImageList.Images.Count)
            {
                var img = lv.SmallImageList.Images[e.Item.ImageIndex];
                int imgY = bounds.Y + (bounds.Height - img.Height) / 2;
                e.Graphics.DrawImage(img, bounds.X + 4, imgY);
                textX += img.Width + 4;
                availableWidth -= img.Width + 4;
            }

            var textRect = new Rectangle(textX, bounds.Y, availableWidth, bounds.Height);
            e.Graphics.DrawString(e.SubItem?.Text ?? "", lv.Font, textBrush, textRect, textFormat);

            if (drawGrid)
            {
                using var gridPen = new Pen(theme.SecondaryOutline);
                e.Graphics.DrawLine(gridPen, bounds.Right - 1, bounds.Top,
                                    bounds.Right - 1, bounds.Bottom - 1);
                e.Graphics.DrawLine(gridPen, bounds.Left, bounds.Bottom - 1,
                                    bounds.Right - 1, bounds.Bottom - 1);
            }
        }

        /// <summary>
        /// Subclass of the ListView's native header. Lets the header paint normally (which runs
        /// the owner-draw column events), then paints over the filler area past the last column.
        /// </summary>
        private sealed class HeaderWindow : NativeWindow
        {
            protected override void WndProc(ref Message m)
            {
                base.WndProc(ref m);
                if (m.Msg == WM_PAINT) PaintFiller();
            }

            private void PaintFiller()
            {
                if (!GetClientRect(Handle, out RECT client)) return;

                int count = (int)SendMessage(Handle, HDM_GETITEMCOUNT, IntPtr.Zero, IntPtr.Zero);
                int right = 0;
                for (int i = 0; i < count; i++)
                {
                    if (SendMessage(Handle, HDM_GETITEMRECT, (IntPtr)i, out RECT r) != IntPtr.Zero)
                        right = Math.Max(right, r.Right);
                }

                int width = client.Right - right;
                if (width <= 0) return;

                ColorTheme theme = ThemeSwitcher.ProjectTheme;
                using Graphics g = Graphics.FromHwnd(Handle);
                using var backBrush = new SolidBrush(theme.BackgroundColor);
                using var borderPen = new Pen(theme.SecondaryOutline);
                var gap = new Rectangle(right, client.Top, width, client.Bottom - client.Top);
                g.FillRectangle(backBrush, gap);
                g.DrawLine(borderPen, gap.Left, gap.Bottom - 1, gap.Right, gap.Bottom - 1);
            }
        }

        #region Native

        private const int WM_PAINT = 0x000F;
        private const int LVM_GETHEADER = 0x1000 + 31;
        private const int HDM_GETITEMCOUNT = 0x1200;
        private const int HDM_GETITEMRECT = 0x1200 + 7;

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT { public int Left, Top, Right, Bottom; }

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, out RECT lParam);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetClientRect(IntPtr hWnd, out RECT rect);

        #endregion
    }
}
