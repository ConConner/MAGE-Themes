using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Windows.Forms;

namespace mage.Theming
{
    /// <summary>
    /// Themes a <see cref="TreeView"/>. Attached once per TreeView by <see cref="ThemeSwitcher"/>;
    /// every draw reads <see cref="ThemeSwitcher.ProjectTheme"/> so switching themes only needs
    /// an invalidate, not new event handlers.
    /// <para>
    /// Uses <see cref="TreeViewDrawMode.OwnerDrawText"/>: Windows still draws the indentation,
    /// lines, expand glyphs and icons, only each node's label is drawn here. That replaces the
    /// system-blue (light) or grey-box (dark visual style) selection with the accent color,
    /// keeps the selection visible while unfocused when <see cref="TreeView.HideSelection"/>
    /// is off, and greys the text out properly when disabled.
    /// </para>
    /// </summary>
    [SupportedOSPlatform("windows")]
    internal sealed class TreeViewThemer
    {
        private static readonly ConditionalWeakTable<TreeView, TreeViewThemer> attached = new();

        private readonly TreeView tv;

        public static void Apply(TreeView tv)
        {
            if (!attached.TryGetValue(tv, out _))
                attached.Add(tv, new TreeViewThemer(tv));
            tv.Invalidate();
        }

        private TreeViewThemer(TreeView tv)
        {
            this.tv = tv;

            // Respect a TreeView that already draws itself
            if (tv.DrawMode != TreeViewDrawMode.Normal) return;

            tv.DrawMode = TreeViewDrawMode.OwnerDrawText;
            tv.DrawNode += DrawNode;
            // The selection color depends on focus, which Windows doesn't repaint for by itself
            tv.GotFocus += (_, _) => InvalidateSelected();
            tv.LostFocus += (_, _) => InvalidateSelected();
            tv.EnabledChanged += (_, _) => tv.Invalidate();

            // Without double buffering every hover change paints the native hover box first and
            // the themed label over it afterwards, which shows up as flicker
            tv.HandleCreated += (_, _) => EnableDoubleBuffer();
            if (tv.IsHandleCreated) EnableDoubleBuffer();
        }

        private void EnableDoubleBuffer() =>
            SendMessage(tv.Handle, TVM_SETEXTENDEDSTYLE, (IntPtr)TVS_EX_DOUBLEBUFFER, (IntPtr)TVS_EX_DOUBLEBUFFER);

        private const int TVM_SETEXTENDEDSTYLE = 0x1100 + 44;
        private const int TVS_EX_DOUBLEBUFFER = 0x0004;

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        private void InvalidateSelected()
        {
            if (tv.SelectedNode is TreeNode node && !node.Bounds.IsEmpty)
                tv.Invalidate(Inflate(node.Bounds));
        }

        /// <summary>
        /// The label area to paint. Slightly wider than the text bounds, so the selection
        /// box the native visual style draws around the label is fully covered.
        /// </summary>
        private static Rectangle Inflate(Rectangle r) => new Rectangle(r.X - 1, r.Y, r.Width + 2, r.Height);

        private void DrawNode(object sender, DrawTreeNodeEventArgs e)
        {
            if (e.Node == null || e.Bounds.IsEmpty) return;

            ColorTheme theme = ThemeSwitcher.ProjectTheme;
            bool enabled = tv.Enabled;
            bool selected = e.Node == tv.SelectedNode && (tv.Focused || !tv.HideSelection);
            bool focused = tv.Focused;
            bool hot = tv.HotTracking && (e.State & TreeNodeStates.Hot) != 0;

            Color back = e.Node.BackColor.IsEmpty ? tv.BackColor : e.Node.BackColor;
            Color fore = e.Node.ForeColor.IsEmpty ? theme.TextColor : e.Node.ForeColor;

            if (selected)
            {
                // Full accent while focused, a weaker tint while the tree is inactive
                back = focused && enabled ? theme.AccentColor : Blend(tv.BackColor, theme.AccentColor, 0.45);
                fore = focused && enabled ? theme.TextColorHighlight : theme.TextColor;
            }
            else if (hot && enabled)
            {
                back = Blend(tv.BackColor, theme.AccentColor, 0.2);
            }

            if (!enabled) fore = Blend(tv.BackColor, theme.TextColor, theme.TextColorDisabled.A / 255.0);

            Rectangle area = Inflate(e.Bounds);
            using (var b = new SolidBrush(back))
            {
                if (tv.ImageList is ImageList il)
                {
                    // The dark visual style draws its selection/hover box around icon + label.
                    // Cover the whole box, then put the icon back on top; that also makes the
                    // accent selection span the icon like in Explorer.
                    Size img = il.ImageSize;
                    int iconX = e.Bounds.X - img.Width - IconGap;
                    var iconArea = new Rectangle(iconX - 2, e.Bounds.Y, e.Bounds.X - iconX + 2, e.Bounds.Height);
                    using (var plain = new SolidBrush(tv.BackColor)) e.Graphics.FillRectangle(plain, iconArea);
                    if (selected || (hot && enabled))
                        e.Graphics.FillRectangle(b, Rectangle.Union(iconArea, area));
                    else
                        e.Graphics.FillRectangle(b, area);

                    int index = ResolveImageIndex(e.Node, il, e.Node == tv.SelectedNode);
                    if (index >= 0 && index < il.Images.Count)
                    {
                        var iconRect = new Rectangle(iconX, e.Bounds.Y + (e.Bounds.Height - img.Height) / 2, img.Width, img.Height);
                        if (enabled) il.Draw(e.Graphics, iconRect.Location, index);
                        else ControlPaint.DrawImageDisabled(e.Graphics, il.Images[index], iconRect.X, iconRect.Y, back);
                    }
                }
                else
                {
                    e.Graphics.FillRectangle(b, area);
                }
            }

            Font font = e.Node.NodeFont ?? tv.Font;
            TextRenderer.DrawText(e.Graphics, e.Node.Text, font, area, fore,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
        }

        /// <summary>Gap between a node's icon and its label, as laid out by the native TreeView.</summary>
        private const int IconGap = 4;

        /// <summary>The image the native TreeView shows for <paramref name="node"/>, as an index into <paramref name="il"/>.</summary>
        private int ResolveImageIndex(TreeNode node, ImageList il, bool selected)
        {
            string key = selected ? node.SelectedImageKey : node.ImageKey;
            int index = selected ? node.SelectedImageIndex : node.ImageIndex;
            if (string.IsNullOrEmpty(key) && index < 0)
            {
                // Node doesn't set one: falls back to the tree's default
                key = selected ? tv.SelectedImageKey : tv.ImageKey;
                index = selected ? tv.SelectedImageIndex : tv.ImageIndex;
            }
            if (!string.IsNullOrEmpty(key)) return il.Images.IndexOfKey(key);
            return Math.Max(index, 0);
        }

        private static Color Blend(Color a, Color b, double t)
        {
            t = Math.Clamp(t, 0, 1);
            return Color.FromArgb(
                (int)(a.R + (b.R - a.R) * t),
                (int)(a.G + (b.G - a.G) * t),
                (int)(a.B + (b.B - a.B) * t));
        }
    }
}
