using System;
using System.Collections.Generic;
using System.Windows.Forms;
using EventDesk.App.Helpers;
using EventDesk.App.Pages;
using EventDesk.Core.Services;
using EventDesk.Core.Validation;

namespace EventDesk.App
{
    /// <summary>The window with the menu on the left. Each screen is a UserControl shown in pnlContent.</summary>
    public partial class MainForm : Form
    {
        private readonly AppServices _services;
        private readonly Dictionary<Button, Func<UserControl>> _factories;
        private readonly Dictionary<Button, UserControl> _pages = new Dictionary<Button, UserControl>();
        private Button _active;

        public MainForm(AppServices services)
        {
            InitializeComponent();
            _services = services;
            _factories = new Dictionary<Button, Func<UserControl>>
            {
                { btnDashboard, () => new DashboardPage(services) },
                { btnEvents, () => new EventsPage(services) },
                { btnAttendees, () => new AttendeesPage(services) },
                { btnTickets, () => new TicketsPage(services) },
                { btnCheckIn, () => new CheckInPage(services) },
                { btnReports, () => new ReportsPage(services) },
                { btnHelp, () => new HelpPage(services, SetDarkTheme) }
            };
            services.Context.Saved += (sender, e) => lblSaved.Text = "All changes saved at " + DateTime.Now.ToString("T");
            Theme.Current = services.LoadDarkTheme() ? Theme.Dark : Theme.Light;
            ApplyTheme();
        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            pnlSidebar.Enabled = false; // No navigation until the data is there.
            bool loaded = await Ui.TryAsync(async () =>
            {
                string notice = await _services.Context.LoadAsync();
                if (notice != null) Ui.Warn(notice);
            });
            if (!loaded)
            {
                Close(); // Starting empty could overwrite a file that is only locked for a moment.
                return;
            }

            lblSaved.Text = "Ready";
            if (_services.Context.Data.IsEmpty && Ui.Confirm("There is no data yet. Load sample data to try the application?"))
                await Ui.TryAsync(() => _services.Context.ReplaceAsync(SampleData.Create(DateTime.Now)));

            pnlSidebar.Enabled = true;
            ShowPage(btnDashboard);
        }

        private void NavButton_Click(object sender, EventArgs e)
        {
            ShowPage((Button)sender);
        }

        /// <summary>Creates a screen on the first visit, then reuses it. The data is reloaded every time.</summary>
        private void ShowPage(Button button)
        {
            UserControl page;
            if (!_pages.TryGetValue(button, out page))
            {
                page = _factories[button]();
                page.Dock = DockStyle.Fill;
                Theme.Apply(page);
                _pages.Add(button, page);
            }

            if (_active != button)
            {
                pnlContent.Controls.Clear();
                pnlContent.Controls.Add(page);
                _active = button;
                lblTitle.Text = button.Text;
                MarkActiveButton();
            }
            ((IPage)page).RefreshPage();
        }

        private void MarkActiveButton()
        {
            foreach (Button button in _factories.Keys)
                button.BackColor = button == _active ? Theme.Current.SidebarActive : Theme.Current.Sidebar;
        }

        private void SetDarkTheme(bool dark)
        {
            Theme.Current = dark ? Theme.Dark : Theme.Light;
            _services.SaveDarkTheme(dark);
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            Theme.Apply(this);
            foreach (UserControl page in _pages.Values) Theme.Apply(page);
            MarkActiveButton();
        }

        private async void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_services.Context.PendingSave.IsCompleted) return;

            // A file is still being written: wait for it, then close.
            e.Cancel = true;
            Enabled = false;
            try { await _services.Context.PendingSave; }
            catch (StorageException) { /* The action that started the save shows the message. */ }
            Enabled = true;
            Close();
        }
    }
}
