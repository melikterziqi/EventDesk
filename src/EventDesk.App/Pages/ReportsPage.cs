using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using EventDesk.App.Controls;
using EventDesk.App.Helpers;
using EventDesk.Core.Models;
using EventDesk.Core.Services;

namespace EventDesk.App.Pages
{
    public partial class ReportsPage : UserControl, IPage
    {
        private readonly AppServices _services;
        private List<EventReportRow> _rows = new List<EventReportRow>();

        public ReportsPage(AppServices services)
        {
            InitializeComponent();
            GridHelper.Prepare(gridReport);
            dtpFrom.Value = DateTime.Today.AddMonths(-3);
            dtpTo.Value = DateTime.Today.AddMonths(3);
            _services = services; // Set last: changing the dates already raises Range_Changed.
        }

        public void RefreshPage()
        {
            DateTime from = dtpFrom.Value, to = dtpTo.Value;
            _rows = _services.Statistics.GetEventReport(from, to);
            GridHelper.Show(gridReport, _rows, row => row);
            btnExport.Enabled = _rows.Count > 0;

            lblSummary.Text = from.Date > to.Date
                ? "The first date must be before the second date."
                : Display.Count(_rows.Count, "event") + ", " + Display.Count(_rows.Sum(r => r.Sold), "ticket") + ", " + Display.Money(_rows.Sum(r => r.Revenue));

            chartRevenue.SetBars(_rows.Where(r => r.Revenue > 0).OrderByDescending(r => r.Revenue).Select(r => new ChartBar
            {
                Label = r.EventName, Value = (double)r.Revenue, ValueText = r.Revenue.ToString("N0")
            }));
            Dictionary<TicketType, int> types = _services.Statistics.GetTicketsByType(from, to);
            chartTypes.SetBars(types.Where(p => types.Values.Sum() > 0).Select(p => new ChartBar
            {
                Label = Display.Name(p.Key), Value = p.Value, ValueText = p.Value.ToString("N0")
            }));
        }

        private void Range_Changed(object sender, EventArgs e)
        {
            if (_services != null) RefreshPage();
        }

        private async void btnExport_Click(object sender, EventArgs e)
        {
            await Ui.ExportCsvAsync("report", separator => Csv.Report(_rows, separator));
        }
    }
}
