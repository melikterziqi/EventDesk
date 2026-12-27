using System.Drawing;
using System.Windows.Forms;

namespace EventDesk.App.Helpers
{
    /// <summary>
    /// The colours of the application in one place. A control's Tag chooses its role:
    /// primary, secondary, danger, nav, sidebar, brand, card, heading or muted.
    /// </summary>
    public class Theme
    {
        public Color Background, Surface, Text, Muted, Border, Accent, OnAccent, Danger, Success, Sidebar, OnSidebar, SidebarActive, Selection;

        public static readonly Theme Light = new Theme
        {
            Background = Color.FromArgb(244, 246, 248), Surface = Color.White,
            Text = Color.FromArgb(31, 41, 51), Muted = Color.FromArgb(91, 103, 115), Border = Color.FromArgb(207, 215, 223),
            Accent = Color.FromArgb(11, 110, 110), OnAccent = Color.White,
            Danger = Color.FromArgb(180, 35, 24), Success = Color.FromArgb(22, 110, 60),
            Sidebar = Color.FromArgb(18, 50, 56), OnSidebar = Color.FromArgb(225, 236, 237), SidebarActive = Color.FromArgb(11, 110, 110),
            Selection = Color.FromArgb(210, 233, 232)
        };

        public static readonly Theme Dark = new Theme
        {
            Background = Color.FromArgb(20, 25, 31), Surface = Color.FromArgb(31, 38, 46),
            Text = Color.FromArgb(230, 235, 240), Muted = Color.FromArgb(158, 171, 184), Border = Color.FromArgb(62, 74, 86),
            Accent = Color.FromArgb(77, 190, 182), OnAccent = Color.FromArgb(12, 30, 32),
            Danger = Color.FromArgb(244, 143, 132), Success = Color.FromArgb(116, 208, 150),
            Sidebar = Color.FromArgb(12, 16, 20), OnSidebar = Color.FromArgb(208, 217, 225), SidebarActive = Color.FromArgb(28, 84, 84),
            Selection = Color.FromArgb(38, 78, 80)
        };

        public static Theme Current = Light;

        /// <summary>Colours a control and everything inside it.</summary>
        public static void Apply(Control root)
        {
            Theme t = Current;
            string role = root.Tag as string ?? "";

            if (root is Button) StyleButton((Button)root, role, t);
            else if (root is DataGridView) StyleGrid((DataGridView)root, t);
            else if (root is TextBox || root is NumericUpDown) SetColors(root, t.Surface, t.Text);
            else if (root is ComboBox)
            {
                SetColors(root, t.Surface, t.Text);
                ((ComboBox)root).FlatStyle = t == Dark ? FlatStyle.Flat : FlatStyle.Standard;
            }
            else if (root is DateTimePicker) SetColors(root, SystemColors.Window, SystemColors.WindowText); // Windows always draws it light.
            else if (role == "sidebar" || role == "brand") SetColors(root, t.Sidebar, t.OnSidebar);
            else if (role == "card") SetColors(root, t.Surface, t.Text);
            else if (role == "muted") SetColors(root, t.Background, t.Muted);
            else SetColors(root, t.Background, t.Text);

            if (role == "heading") root.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            // A NumericUpDown is made of inner controls that take its colours by themselves.
            if (!(root is NumericUpDown))
                foreach (Control child in root.Controls) Apply(child);
            root.Invalidate();
        }

        private static void SetColors(Control control, Color back, Color fore)
        {
            control.BackColor = back;
            control.ForeColor = fore;
        }

        private static void StyleButton(Button button, string role, Theme t)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.Cursor = Cursors.Hand;
            button.FlatAppearance.BorderSize = role == "nav" || role == "primary" ? 0 : 1;
            if (role == "nav") SetColors(button, t.Sidebar, t.OnSidebar);
            else if (role == "primary") SetColors(button, t.Accent, t.OnAccent);
            else
            {
                SetColors(button, t.Surface, role == "danger" ? t.Danger : t.Text);
                button.FlatAppearance.BorderColor = role == "danger" ? t.Danger : t.Border;
            }
        }

        private static void StyleGrid(DataGridView grid, Theme t)
        {
            grid.EnableHeadersVisualStyles = false;
            grid.BorderStyle = BorderStyle.None;
            grid.BackgroundColor = t.Surface;
            grid.GridColor = t.Border;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            grid.RowTemplate.Height = 32;

            grid.DefaultCellStyle.BackColor = t.Surface;
            grid.DefaultCellStyle.ForeColor = t.Text;
            grid.DefaultCellStyle.SelectionBackColor = t.Selection;
            grid.DefaultCellStyle.SelectionForeColor = t.Text;
            grid.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            grid.ColumnHeadersDefaultCellStyle.BackColor = t.Background;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = t.Muted;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = t.Background;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = t.Muted;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
        }
    }
}
