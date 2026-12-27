using System.Drawing;
using System.Windows.Forms;
using EventDesk.App.Helpers;

namespace EventDesk.App.Controls
{
    /// <summary>A box with one large number and a caption.</summary>
    public class StatCard : Control
    {
        private string _caption = "";
        private string _value = "-";

        public string Caption
        {
            get { return _caption; }
            set { _caption = value; Invalidate(); }
        }

        public string Value
        {
            get { return _value; }
            set { _value = value; Invalidate(); }
        }

        public StatCard()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint
                | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            TabStop = false;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Theme t = Theme.Current;
            e.Graphics.Clear(t.Surface);
            using (var border = new Pen(t.Border))
                e.Graphics.DrawRectangle(border, 0, 0, Width - 1, Height - 1);
            using (var valueFont = new Font("Segoe UI", 20F, FontStyle.Bold))
            using (var captionFont = new Font("Segoe UI", 9.75F))
            {
                const TextFormatFlags flags = TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
                TextRenderer.DrawText(e.Graphics, Caption, captionFont, new Rectangle(14, 14, Width - 20, 22), t.Muted, flags);
                TextRenderer.DrawText(e.Graphics, Value, valueFont, new Rectangle(12, 42, Width - 16, 44), t.Text, flags);
            }
        }
    }
}
