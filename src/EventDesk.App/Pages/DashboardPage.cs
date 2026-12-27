using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using EventDesk.App.Controls;
using EventDesk.App.Helpers;
using EventDesk.Core.Models;

namespace EventDesk.App.Pages
{
    public partial class DashboardPage : UserControl, IPage
    {
        private readonly AppServices _services;

        public DashboardPage(AppServices services)
        {
            InitializeComponent();
            _services = services;
            GridHelper.Prepare(gridNext);
        }

        public void RefreshPage()
        {
            DashboardSummary summary = _services.Statistics.GetSummary();
            cardUpcoming.Value = summary.UpcomingEvents.ToString("N0");
            cardTickets.Value = summary.TicketsSold.ToString("N0");
            cardRevenue.Value = Display.Money(summary.Revenue);
            cardCheckIn.Value = summary.CheckInRate.ToString("P0");

            List<EventRow> upcoming = _services.Events.Search(status: EventStatus.Upcoming);
            GridHelper.Show(gridNext, upcoming, row => row.Id);
            chartSales.SetBars(upcoming.Select(row => new ChartBar
            {
                Label = row.Name,
                Value = row.Sold,
                Maximum = row.Capacity,
                ValueText = row.Sold + " of " + row.Capacity
            }));
        }
    }
}
