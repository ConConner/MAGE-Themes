using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Windows.Forms;

namespace mage.Theming
{
    /// <summary>
    /// Themes a plain <see cref="ListBox"/> (not <see cref="CheckedListBox"/>, which has
    /// <see cref="CustomControls.FlatCheckedListBox"/>). Attached once per ListBox by
    /// <see cref="ThemeSwitcher"/>; every draw reads <see cref="ThemeSwitcher.ProjectTheme"/>
    /// so switching themes only needs an invalidate, not new event handlers.
    /// <para>
    /// Items are owner-drawn so selection uses the accent color instead of the system
    /// highlight, and the native border (white 3D edge) is reduced to a single line painted
    /// in the theme outline color from the non-client paint.
    /// </para>
    /// </summary>
    [SupportedOSPlatform("windows")]
    internal sealed class ListBoxThemer
    {
        private static readonly ConditionalWeakTable<ListBox, ListBoxThemer> attached = new();

        private readonly ListBox lb;
        private BorderWindow border;

        public static void Apply(ListBox lb)
        {
            if (lb is CheckedListBox) return;
            if (!attached.TryGetValue(lb, out var themer))
            {
                themer = new ListBoxThemer(lb);
                attached.Add(lb, themer);
            }
            lb.Invalidate();
            themer.border?.Repaint();
        }

        private ListBoxThemer(ListBox lb)
        {
            this.lb = lb;

            // Each handle (re)creation below lets IntegralHeight snap the height to the rows
            // that currently fit, shrinking it step by step; restore the designer height at the end
            int requestedHeight = lb.Height;

            // Fixed3D draws a two-tone system edge; a single line is repainted in theme color
            if (lb.BorderStyle == BorderStyle.Fixed3D)
                lb.BorderStyle = BorderStyle.FixedSingle;

            if (lb.DrawMode == DrawMode.Normal)
            {
                // Read the native row height (needs the handle; before it exists ItemHeight
                // reports the font height, which is 1px taller) so rows and IntegralHeight
                // sizing stay exactly as they were
                int height = (int)SendMessage(lb.Handle, LB_GETITEMHEIGHT, IntPtr.Zero, IntPtr.Zero);
                if (height <= 0) height = lb.ItemHeight;
                lb.DrawMode = DrawMode.OwnerDrawFixed;
                lb.ItemHeight = height;
                lb.DrawItem += DrawItem;
            }

            lb.Height = requestedHeight;

            lb.EnabledChanged += (_, _) => { lb.Invalidate(); border?.Repaint(); };
            lb.HandleCreated += (_, _) => AttachBorder();
            lb.HandleDestroyed += (_, _) => { border?.ReleaseHandle(); border = null; };
            if (lb.IsHandleCreated) AttachBorder();
        }

        private void AttachBorder()
        {
            border?.ReleaseHandle();
            border = new BorderWindow(lb);
            border.AssignHandle(lb.Handle);
            border.Repaint();
        }

        private void DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= lb.Items.Count) return;

            ColorTheme theme = ThemeSwitcher.ProjectTheme;
            bool selected = (e.State & DrawItemState.Selected) != 0;

            Color back = selected
                ? (lb.Enabled ? theme.AccentColor : Color.FromArgb(0x7F, theme.AccentColor))
                : lb.BackColor;
            // TextRenderer ignores alpha, so flatten the translucent disabled color onto the back
            Color fore = !lb.Enabled ? Flatten(theme.TextColorDisabled, lb.BackColor)
                       : selected ? theme.TextColorHighlight
                       : theme.TextColor;

            // Paint the background opaque first so a translucent disabled accent blends correctly
            using (var bg = new SolidBrush(lb.BackColor)) e.Graphics.FillRectangle(bg, e.Bounds);
            using (var b = new SolidBrush(back)) e.Graphics.FillRectangle(b, e.Bounds);

            var textRect = new Rectangle(e.Bounds.X + 2, e.Bounds.Y, e.Bounds.Width - 4, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, lb.GetItemText(lb.Items[e.Index]), lb.Font, textRect, fore,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
                TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);

            // Keyboard cursor: matters in multi-select modes where it's separate from the selection
            if ((e.State & DrawItemState.Focus) != 0 && (e.State & DrawItemState.NoFocusRect) == 0)
            {
                using var p = new Pen(selected ? theme.TextColorHighlight : theme.PrimaryOutline);
                e.Graphics.DrawRectangle(p, e.Bounds.X, e.Bounds.Y, e.Bounds.Width - 1, e.Bounds.Height - 1);
            }
        }

        private static Color Flatten(Color c, Color back)
        {
            float a = c.A / 255f;
            return Color.FromArgb(
                (int)(c.R * a + back.R * (1 - a)),
                (int)(c.G * a + back.G * (1 - a)),
                (int)(c.B * a + back.B * (1 - a)));
        }

        /// <summary>
        /// Subclass of the ListBox window that repaints its non-client border in the theme
        /// outline color after the native paint.
        /// </summary>
        private sealed class BorderWindow : NativeWindow
        {
            private readonly ListBox lb;
            public BorderWindow(ListBox lb) => this.lb = lb;

            protected override void WndProc(ref Message m)
            {
                base.WndProc(ref m);
                if (m.Msg == WM_NCPAINT || m.Msg == WM_PAINT) Repaint();
            }

            public void Repaint()
            {
                if (Handle == IntPtr.Zero || lb.BorderStyle == BorderStyle.None) return;
                IntPtr hdc = GetWindowDC(Handle);
                if (hdc == IntPtr.Zero) return;
                try
                {
                    ColorTheme theme = ThemeSwitcher.ProjectTheme;
                    using Graphics g = Graphics.FromHdc(hdc);
                    using var p = new Pen(lb.Enabled ? theme.PrimaryOutline : theme.PrimaryOutlineDisabled);
                    g.DrawRectangle(p, 0, 0, lb.Width - 1, lb.Height - 1);
                }
                finally { ReleaseDC(Handle, hdc); }
            }
        }

        #region Native

        private const int WM_PAINT = 0x000F;
        private const int WM_NCPAINT = 0x0085;
        private const int LB_GETITEMHEIGHT = 0x01A1;

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern IntPtr GetWindowDC(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

        #endregion
    }
}
