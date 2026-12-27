using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using EventDesk.App.Dialogs;
using EventDesk.App.Helpers;
using EventDesk.Core.Models;
using EventDesk.Core.Services;

namespace EventDesk.App.Pages
{
    public partial class AttendeesPage : UserControl, IPage
    {
        private readonly AppServices _services;
        private List<AttendeeRow> _rows = new List<AttendeeRow>();

        public AttendeesPage(AppServices services)
        {
            InitializeComponent();
            _services = services;
            GridHelper.Prepare(gridAttendees);
        }

        public void RefreshPage()
        {
            _rows = _services.Attendees.Search(txtSearch.Text);
            GridHelper.Show(gridAttendees, _rows, row => row.Id);
            lblCount.Text = Display.Count(_rows.Count, "attendee");
            btnEdit.Enabled = btnDelete.Enabled = btnExport.Enabled = _rows.Count > 0;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            RefreshPage();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            using (var form = new AttendeeEditForm(new Attendee(), "New attendee", _services.Attendees.AddAsync))
                if (form.ShowDialog(this) == DialogResult.OK) RefreshPage();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            EditSelected();
        }

        private void gridAttendees_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) EditSelected();
        }

        private void EditSelected()
        {
            var row = GridHelper.Selected<AttendeeRow>(gridAttendees);
            if (row == null) return;
            using (var form = new AttendeeEditForm(_services.Attendees.Get(row.Id), "Edit attendee", _services.Attendees.UpdateAsync))
                if (form.ShowDialog(this) == DialogResult.OK) RefreshPage();
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            var row = GridHelper.Selected<AttendeeRow>(gridAttendees);
            if (row == null || !Ui.Confirm("Delete " + row.FullName + "? This cannot be undone.")) return;

            await Ui.TryAsync(() => _services.Attendees.DeleteAsync(row.Id));
            RefreshPage();
        }

        private async void btnImport_Click(object sender, EventArgs e)
        {
            string path = Ui.AskOpenPath("CSV file (*.csv)|*.csv");
            if (path == null) return;

            ImportResult result = null;
            await Ui.TryAsync(async () =>
            {
                string csv = await Task.Run(() => File.ReadAllText(path));
                result = await _services.Attendees.ImportCsvAsync(csv);
            });
            RefreshPage();
            if (result == null) return;

            string message = Display.Count(result.Imported, "attendee") + " imported.";
            if (result.Problems.Count > 0)
            {
                message += "\n\n" + Display.Count(result.Problems.Count, "row") + " skipped:\n" + string.Join("\n", result.Problems.Take(10));
                if (result.Problems.Count > 10) message += "\n…";
            }
            Ui.Info(message);
        }

        private async void btnExport_Click(object sender, EventArgs e)
        {
            await Ui.ExportCsvAsync("attendees", separator => Csv.Attendees(_rows, separator));
        }
    }
}
