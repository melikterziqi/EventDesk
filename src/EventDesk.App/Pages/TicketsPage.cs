using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using EventDesk.App.Dialogs;
using EventDesk.App.Helpers;
using EventDesk.Core.Models;
using EventDesk.Core.Services;

namespace EventDesk.App.Pages
{
    public partial class TicketsPage : UserControl, IPage
    {
        private readonly AppServices _services;
        private List<TicketRow> _rows = new List<TicketRow>();
        private bool _filling = true;

        public TicketsPage(AppServices services)
        {
            InitializeComponent();
            _services = services;
            GridHelper.Prepare(gridTickets);
            Display.FillFilter<TicketStatus>(cboStatus);
            _filling = false;
        }

        public void RefreshPage()
        {
            FillEventFilter();
            ShowRows();
        }

        /// <summary>Events may have been added or renamed since the last visit.</summary>
        private void FillEventFilter()
        {
            Guid? selected = Display.Value<Guid?>(cboEvent);
            _filling = true;
            cboEvent.Items.Clear();
            cboEvent.Items.Add(new Option<Guid?>("All", null));
            foreach (EventRow row in _services.Events.Search())
                cboEvent.Items.Add(new Option<Guid?>(row.Name, row.Id));
            cboEvent.SelectedIndex = 0;
            Display.Select(cboEvent, selected);
            _filling = false;
        }

        private void ShowRows()
        {
            _rows = _services.Tickets.Search(txtSearch.Text,
                Display.Value<Guid?>(cboEvent), Display.Value<TicketStatus?>(cboStatus));
            GridHelper.Show(gridTickets, _rows, row => row.Id);
            lblCount.Text = Display.Count(_rows.Count, "ticket");
            btnRefund.Enabled = btnCopyCode.Enabled = btnExport.Enabled = _rows.Count > 0;
        }

        private void Filter_Changed(object sender, EventArgs e)
        {
            if (!_filling) ShowRows();
        }

        private void btnSell_Click(object sender, EventArgs e)
        {
            using (var form = new SellTicketForm(_services))
            {
                if (!form.HasChoices)
                {
                    Ui.Info("To sell a ticket you need an upcoming event with free seats and at least one attendee.");
                    return;
                }
                if (form.ShowDialog(this) != DialogResult.OK) return;
                RefreshPage();
                if (form.SoldTicket == null) return;

                // Select the new ticket, so that Copy code copies this one.
                GridHelper.Select<TicketRow>(gridTickets, row => row.Id == form.SoldTicket.Id);
                Ui.Info("Ticket sold. The code is " + form.SoldTicket.Code + ".");
            }
        }

        private async void btnRefund_Click(object sender, EventArgs e)
        {
            var row = GridHelper.Selected<TicketRow>(gridTickets);
            if (row == null) return;
            if (!Ui.Confirm("Refund " + Display.Money(row.PricePaid) + " to " + row.AttendeeName + " and free the seat?")) return;

            await Ui.TryAsync(() => _services.Tickets.RefundAsync(row.Id));
            RefreshPage();
        }

        private void btnCopyCode_Click(object sender, EventArgs e)
        {
            var row = GridHelper.Selected<TicketRow>(gridTickets);
            if (row == null) return;
            try
            {
                Clipboard.SetText(row.Code);
                lblCount.Text = row.Code + " copied.";
            }
            catch (ExternalException)
            {
                Ui.Warn("Another program is using the clipboard. Try again.");
            }
        }

        private async void btnExport_Click(object sender, EventArgs e)
        {
            await Ui.ExportCsvAsync("tickets", separator => Csv.Tickets(_rows, separator));
        }
    }
}
