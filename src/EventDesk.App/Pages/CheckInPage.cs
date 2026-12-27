using System;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using EventDesk.App.Helpers;
using EventDesk.Core.Models;
using EventDesk.Core.Validation;

namespace EventDesk.App.Pages
{
    public partial class CheckInPage : UserControl, IPage
    {
        private readonly AppServices _services;

        public CheckInPage(AppServices services)
        {
            InitializeComponent();
            _services = services;
            GridHelper.Prepare(gridRecent);
        }

        public void RefreshPage()
        {
            var recent = _services.Tickets.Search(status: TicketStatus.CheckedIn)
                .OrderByDescending(row => row.CheckedInAt).Take(50).ToList();
            GridHelper.Show(gridRecent, recent, row => row.Id);
            btnUndo.Enabled = recent.Count > 0;
            txtCode.Focus();
        }

        private async void btnCheckIn_Click(object sender, EventArgs e)
        {
            await CheckInAsync();
        }

        private async void txtCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true; // Prevents the warning sound.
            await CheckInAsync();
        }

        /// <summary>Shows the result on the page, not in a message box, so the next guest can be served at once.</summary>
        private async Task CheckInAsync()
        {
            TicketRow checkedIn = null;
            try
            {
                checkedIn = await _services.Tickets.CheckInAsync(txtCode.Text);
                ShowResult("Welcome, " + checkedIn.AttendeeName + "!  " + checkedIn.EventName + ", " + Display.Name(checkedIn.Type) + " ticket", Theme.Current.Success);
                txtCode.Clear();
            }
            catch (UserFacingException ex)
            {
                ShowResult(ex.Message, Theme.Current.Danger);
                txtCode.SelectAll();
            }
            RefreshPage();

            // Select the newest guest, so that Undo corrects the last check-in.
            if (checkedIn != null) GridHelper.Select<TicketRow>(gridRecent, r => r.Id == checkedIn.Id);
        }

        private void ShowResult(string message, Color color)
        {
            lblResult.Text = message;
            lblResult.ForeColor = color;
        }

        private async void btnUndo_Click(object sender, EventArgs e)
        {
            var row = GridHelper.Selected<TicketRow>(gridRecent);
            if (row == null || !Ui.Confirm("Undo the check-in of " + row.AttendeeName + " (" + row.Code + ")?")) return;

            if (await Ui.TryAsync(() => _services.Tickets.UndoCheckInAsync(row.Code)))
                ShowResult("The check-in of " + row.AttendeeName + " was undone.", Theme.Current.Text);
            RefreshPage();
        }
    }
}
