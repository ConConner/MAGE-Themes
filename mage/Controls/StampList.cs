using mage.Stamps;
using mage.Theming;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace mage.Controls;

/// <summary>
/// Shows stamps as buttons with a preview image. The buttons have a fixed size and wrap into
/// more columns when the list gets wider.
/// </summary>
public class StampList : FlowLayoutPanel
{
    public const int DefaultButtonSize = 76;

    private readonly List<StampButton> buttons = new();
    private readonly Label emptyLabel;

    /// <summary>
    /// Index of the selected stamp, -1 if none is selected
    /// </summary>
    public int SelectedIndex
    {
        get => selectedIndex;
        set
        {
            if (value < -1 || value >= buttons.Count) value = -1;
            if (selectedIndex == value) return;
            selectedIndex = value;
            for (int i = 0; i < buttons.Count; i++) buttons[i].Selected = i == value;
            if (value != -1) ScrollControlIntoView(buttons[value]);
            SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    private int selectedIndex = -1;

    public int Count => buttons.Count;

    public int ButtonSize { get; set; } = DefaultButtonSize;

    /// <summary>
    /// Text that is shown when the list has no stamps
    /// </summary>
    public string EmptyText
    {
        get => emptyLabel.Text;
        set => emptyLabel.Text = value;
    }

    public event EventHandler? SelectedIndexChanged;

    /// <summary>
    /// Raised when a stamp gets double clicked
    /// </summary>
    public event EventHandler? StampActivated;

    public StampList()
    {
        AutoScroll = true;
        WrapContents = true;
        FlowDirection = FlowDirection.LeftToRight;
        Padding = new Padding(2);
        DoubleBuffered = true;

        emptyLabel = new Label
        {
            AutoSize = false,
            Size = new Size(ButtonSize, 40),
            TextAlign = ContentAlignment.MiddleCenter,
            Text = "No stamps",
        };
        Controls.Add(emptyLabel);
    }

    /// <summary>
    /// Replaces all buttons. Previews are drawn with <paramref name="tileImage"/>.
    /// </summary>
    public void SetStamps(IReadOnlyList<Stamp> stamps, Bitmap? tileImage, int selected = -1)
    {
        SuspendLayout();
        foreach (StampButton b in buttons)
        {
            Controls.Remove(b);
            b.Dispose();
        }
        buttons.Clear();

        for (int i = 0; i < stamps.Count; i++)
        {
            StampButton b = CreateButton();
            if (tileImage != null) b.Preview = StampRenderer.RenderPreview(stamps[i], tileImage, ButtonSize - 8);
            buttons.Add(b);
            Controls.Add(b);
        }

        emptyLabel.Visible = stamps.Count == 0;
        emptyLabel.Width = Math.Max(ButtonSize, ClientSize.Width - 8);
        ResumeLayout();

        // always raise SelectedIndexChanged, the stamps behind the index changed
        selectedIndex = -2;
        SelectedIndex = selected;
    }

    /// <summary>
    /// Redraws the preview of one stamp
    /// </summary>
    public void UpdatePreview(int index, Stamp stamp, Bitmap tileImage)
    {
        if (index < 0 || index >= buttons.Count) return;
        buttons[index].Preview = StampRenderer.RenderPreview(stamp, tileImage, ButtonSize - 8);
    }

    private StampButton CreateButton()
    {
        StampButton b = new StampButton
        {
            Size = new Size(ButtonSize, ButtonSize),
            Margin = new Padding(2),
        };
        b.MouseDown += (s, e) =>
        {
            if (e.Button == MouseButtons.Left) SelectedIndex = buttons.IndexOf(b);
        };
        b.DoubleClick += (s, e) => StampActivated?.Invoke(this, EventArgs.Empty);
        return b;
    }

    protected override void OnResize(EventArgs eventargs)
    {
        base.OnResize(eventargs);
        if (emptyLabel != null) emptyLabel.Width = Math.Max(ButtonSize, ClientSize.Width - 8);
    }

    private class StampButton : Control
    {
        public Bitmap? Preview
        {
            get => preview;
            set
            {
                preview?.Dispose();
                preview = value;
                Invalidate();
            }
        }
        private Bitmap? preview;

        public bool Selected
        {
            get => selected;
            set
            {
                selected = value;
                Invalidate();
            }
        }
        private bool selected;
        private bool hovered;

        public StampButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            hovered = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            hovered = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            ColorTheme theme = ThemeSwitcher.ProjectTheme;
            Graphics g = e.Graphics;
            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);

            // preview area is a bit darker or lighter than the background, so stamps stand out
            Color back = theme.IsDarkTheme ? ControlPaint.Dark(theme.BackgroundColor, 0.05f) : ControlPaint.Light(theme.BackgroundColor, 0.5f);
            if (hovered && !selected) back = Color.FromArgb(0x40, theme.AccentColor);
            using (SolidBrush b = new SolidBrush(theme.BackgroundColor)) g.FillRectangle(b, ClientRectangle);
            using (SolidBrush b = new SolidBrush(back)) g.FillRectangle(b, rect);

            if (preview != null)
            {
                g.DrawImage(preview, (Width - preview.Width) / 2, (Height - preview.Height) / 2, preview.Width, preview.Height);
            }

            if (selected)
            {
                using Pen p = new Pen(theme.AccentColor, 3) { Alignment = System.Drawing.Drawing2D.PenAlignment.Inset };
                g.DrawRectangle(p, 0, 0, Width, Height);
            }
            else
            {
                using Pen p = new Pen(theme.PrimaryOutline);
                g.DrawRectangle(p, rect);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) preview?.Dispose();
            base.Dispose(disposing);
        }
    }
}
