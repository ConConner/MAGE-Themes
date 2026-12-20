using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Windows.Forms;

namespace mage.Theming
{
    /// <summary>
    /// Native scrollbars (ListView, ListBox, TreeView, multiline TextBox, AutoScroll panels,
    /// ComboBox drop-downs, ...) are drawn by Windows and can't be colored by the application.
    /// What Windows 10 1809+ / 11 does offer is the dark visual style Explorer uses: assigning
    /// the "DarkMode_Explorer" theme to a window gives it dark scrollbars. This applies it when
    /// the project theme's background is dark and removes it again for light themes.
    /// On older Windows versions the dark class doesn't exist and the call has no effect.
    /// </summary>
    [SupportedOSPlatform("windows")]
    internal static class NativeScrollBarTheme
    {
        private sealed class State
        {
            /// <summary>The theme app name currently assigned to the native window (null = default).</summary>
            public string Applied;
        }

        private static readonly ConditionalWeakTable<Control, State> attached = new();

        public static bool IsDark(ColorTheme theme) => theme.BackgroundColor.GetBrightness() < 0.5f;

        /// <summary>
        /// Gives <paramref name="control"/>'s native scrollbars the style matching the current
        /// project theme, and keeps it across handle recreation. Safe to call repeatedly.
        /// </summary>
        public static void Attach(Control control)
        {
            if (!CanHaveScrollBars(control)) return;

            if (!attached.TryGetValue(control, out State state))
            {
                state = new State();
                attached.Add(control, state);
                control.HandleCreated += (_, _) =>
                {
                    // A fresh native window starts without any theme assignment
                    state.Applied = null;
                    Apply(control, state);
                };
            }
            Apply(control, state);
        }

        private static bool CanHaveScrollBars(Control c) =>
            c is ScrollableControl ||   // Form, Panel, UserControl, TabPage, SplitterPanel, ...
            c is ListView ||
            c is ListBox ||
            c is TreeView ||
            c is TextBoxBase ||
            c is ComboBox ||            // its drop-down list
            c is ScrollBar;             // standalone ones, and DataGridView's child scrollbars

        private static void Apply(Control control, State state)
        {
            if (!control.IsHandleCreated) return;
            ColorTheme theme = ThemeSwitcher.ProjectTheme;
            if (theme == null) return;

            // Single-line text boxes never scroll; leave their (border) styling alone
            if (control is TextBoxBase tb && !tb.Multiline) return;

            // TreeViews use Explorer's style in light themes too: the dark style brings Explorer's
            // chevron expand buttons, so this keeps the buttons the same in both themes.
            // Everything else goes back to its default style (null) in light themes.
            string wanted = IsDark(theme) ? "DarkMode_Explorer"
                          : control is TreeView ? "Explorer"
                          : null;
            // Already assigned (or nothing assigned yet and the default is wanted):
            // don't send the window a needless WM_THEMECHANGED
            if (wanted == state.Applied) return;

            IntPtr hwnd = control.Handle;
            if (control is ComboBox)
            {
                var info = new COMBOBOXINFO { cbSize = Marshal.SizeOf<COMBOBOXINFO>() };
                if (!GetComboBoxInfo(hwnd, ref info) || info.hwndList == IntPtr.Zero) return;
                hwnd = info.hwndList;
            }

            // null/null removes the association again, restoring the exact default look
            SetWindowTheme(hwnd, wanted, null);
            RedrawWindow(hwnd, IntPtr.Zero, IntPtr.Zero, RDW_FRAME | RDW_INVALIDATE | RDW_ALLCHILDREN);
            state.Applied = wanted;
        }

        #region Native

        private const uint RDW_INVALIDATE = 0x0001;
        private const uint RDW_ALLCHILDREN = 0x0080;
        private const uint RDW_FRAME = 0x0400;

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT { public int Left, Top, Right, Bottom; }

        [StructLayout(LayoutKind.Sequential)]
        private struct COMBOBOXINFO
        {
            public int cbSize;
            public RECT rcItem;
            public RECT rcButton;
            public int stateButton;
            public IntPtr hwndCombo;
            public IntPtr hwndItem;
            public IntPtr hwndList;
        }

        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        private static extern int SetWindowTheme(IntPtr hWnd, string pszSubAppName, string pszSubIdList);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetComboBoxInfo(IntPtr hWnd, ref COMBOBOXINFO info);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool RedrawWindow(IntPtr hWnd, IntPtr lprcUpdate, IntPtr hrgnUpdate, uint flags);

        #endregion
    }
}
