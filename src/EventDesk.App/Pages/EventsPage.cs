using System;
using System.Collections.Generic;
using System.Windows.Forms;
using EventDesk.App.Dialogs;
using EventDesk.App.Helpers;
using EventDesk.Core.Models;
using EventDesk.Core.Services;

namespace EventDesk.App.Pages
{
    public partial class EventsPage : UserControl, IPage
    {
        private readonly AppServices _services;
        private List<EventRow> _rows = new List<EventRow>();

        public EventsPage(AppServices services)
        {
            InitializeComponent();
            GridHelper.Prepare(gridEvents);
            Display.FillFilter<EventCategory>(cboCategory);
            Display.FillFilter<EventStatus>(cboStatus);
            _services = services; // Set last: filling the filters already raises Filter_Changed.
        }

        public void RefreshPage()
        {
            _rows = _services.Events.Search(txtSearch.Text,
                Display.Value<EventCategory?>(cboCategory), Display.Value<EventStatus?>(cboStatus));
            GridHelper.Show(gridEvents, _rows, row => row.Id);
            lblCount.Text = Display.Count(_rows.Count, "event");

            bool any = _rows.Count > 0;
            btnEdit.Enabled = btnCancelEvent.Enabled = btnDelete.Enabled = btnExport.Enabled = any;
        }

        private void Filter_Changed(object sender, EventArgs e)
        {
            if (_services != null) RefreshPage();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            var item = new EventItem { StartsAt = DateTime.Today.AddDays(7).AddHours(19), Capacity = 50 };
            using (var form = new EventEditForm(item, "New event", _services.Events.AddAsync))
                if (form.ShowDialog(this) == DialogResult.OK) RefreshPage();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            EditSelected();
        }

        private void gridEvents_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) EditSelected(); // Row -1 is the heading.
        }

        private void EditSelected()
        {
            var row = GridHelper.Selected<EventRow>(gridEvents);
            if (row == null) return;
            if (row.Status == EventStatus.Cancelled)
            {
                Ui.Warn("A cancelled event cannot be edited.");
                return;
            }
            using (var form = new EventEditForm(_services.Events.Get(row.Id), "Edit event", _services.Events.UpdateAsync))
                if (form.ShowDialog(this) == DialogResult.OK) RefreshPage();
        }

        private async void btnCancelEvent_Click(object sender, EventArgs e)
        {
            var row = GridHelper.Selected<EventRow>(gridEvents);
            if (row == null) return;
            if (!Ui.Confirm("Cancel \"" + row.Name + "\"?\n\n" + Display.Count(row.Sold, "ticket") + " will be marked as refunded. This cannot be undone.")) return;

            await Ui.TryAsync(() => _services.Events.CancelAsync(row.Id));
            RefreshPage();
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            var row = GridHelper.Selected<EventRow>(gridEvents);
            if (row == null || !Ui.Confirm("Delete \"" + row.Name + "\"? This cannot be undone.")) return;

            await Ui.TryAsync(() => _services.Events.DeleteAsync(row.Id));
            RefreshPage();
        }

        private async void btnExport_Click(object sender, EventArgs e)
        {
            await Ui.ExportCsvAsync("events", separator => Csv.Events(_rows, separator));
        }
    }
}
