using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using EventDesk.App.Helpers;

namespace EventDesk.App.Controls
{
    public class ChartBar
    {
        public string Label { get; set; }
        public double Value { get; set; }
        public string ValueText { get; set; }

        /// <summary>The full length of the bar's track, for example the capacity. Null means no track.</summary>
        public double? Maximum { get; set; }
    }

    /// <summary>Draws horizontal bars with GDI+, so no charting package is needed.</summary>
    public class BarChart : Control
    {
        private const int Inset = 14, RowHeight = 40, BarHeight = 10;
        private List<ChartBar> _bars = new List<ChartBar>();
        private string _caption = "";

        public string Caption
        {
            get { return _caption; }
            set { _caption = value; Invalidate(); }
        }

        public BarChart()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint
                | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            TabStop = false;
        }

        public void SetBars(IEnumerable<ChartBar> bars)
        {
            _bars = bars.ToList();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Theme t = Theme.Current;
            Graphics g = e.Graphics;
            g.Clear(t.Surface);
            using (var border = new Pen(t.Border)) g.DrawRectangle(border, 0, 0, Width - 1, Height - 1);

            const TextFormatFlags left = TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
            const TextFormatFlags right = TextFormatFlags.Right | TextFormatFlags.NoPrefix;
            int y = 12, width = Width - 2 * Inset;

            if (Caption.Length > 0)
            {
                using (var bold = new Font("Segoe UI", 9.75F, FontStyle.Bold))
                    TextRenderer.DrawText(g, Caption, bold, new Rectangle(Inset, y, width, 22), t.Text, left);
                y += 30;
            }
            if (_bars.Count == 0)
            {
                TextRenderer.DrawText(g, "Nothing to show yet.", Font, new Rectangle(Inset, y, width, 22), t.Muted, left);
                return;
            }

            // Show only as many bars as fit, and say how many are left out.
            int fit = Math.Max(1, (Height - y - 8) / RowHeight);
            bool all = _bars.Count <= fit;
            if (!all) fit = Math.Max(1, (Height - y - 30) / RowHeight);
            double longest = _bars.Max(b => b.Maximum ?? b.Value);

            using (var barBrush = new SolidBrush(t.Accent))
            using (var trackBrush = new SolidBrush(t.Selection))
            {
                foreach (ChartBar bar in _bars.Take(all ? _bars.Count : fit))
                {
                    int valueWidth = TextRenderer.MeasureText(bar.ValueText, Font).Width + 4;
                    TextRenderer.DrawText(g, bar.Label, Font, new Rectangle(Inset, y, width - valueWidth - 8, 20), t.Text, left);
                    TextRenderer.DrawText(g, bar.ValueText, Font, new Rectangle(Inset + width - valueWidth, y, valueWidth, 20), t.Muted, right);

                    double track = bar.Maximum ?? longest;
                    if (bar.Maximum != null) g.FillRectangle(trackBrush, Inset, y + 21, width, BarHeight);
                    if (track > 0) g.FillRectangle(barBrush, Inset, y + 21, (float)(width * bar.Value / track), BarHeight);
                    y += RowHeight;
                }
            }
            if (!all)
                TextRenderer.DrawText(g, "and " + (_bars.Count - fit) + " more", Font, new Rectangle(Inset, y, width, 20), t.Muted, left);
        }
    }
}
