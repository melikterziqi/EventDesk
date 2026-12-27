using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using EventDesk.App.Helpers;
using EventDesk.Core.Services;

namespace EventDesk.App.Pages
{
    public partial class HelpPage : UserControl, IPage
    {
        private const string BackupFilter = "EventDesk backup (*.json)|*.json";
        private readonly AppServices _services;
        private readonly Action<bool> _setDarkTheme;

        public HelpPage(AppServices services, Action<bool> setDarkTheme)
        {
            InitializeComponent();
            _services = services;
            chkDark.Checked = Theme.Current == Theme.Dark;
            _setDarkTheme = setDarkTheme; // Set last: setting Checked already raises the event.
        }

        public void RefreshPage() { }

        private void chkDark_CheckedChanged(object sender, EventArgs e)
        {
            if (_setDarkTheme != null) _setDarkTheme(chkDark.Checked);
        }

        private async void btnBackup_Click(object sender, EventArgs e)
        {
            string path = Ui.AskSavePath(BackupFilter, "eventdesk-backup-" + DateTime.Now.ToString("yyyy-MM-dd") + ".json");
            if (path != null && await Ui.TryAsync(() => _services.Backup.ExportAsync(path)))
                Ui.Info("Backup saved to " + Path.GetFileName(path) + ".");
        }

        private async void btnRestore_Click(object sender, EventArgs e)
        {
            string path = Ui.AskOpenPath(BackupFilter);
            if (path == null || !Ui.Confirm("Replace all current data with this backup?")) return;
            if (await Ui.TryAsync(() => _services.Backup.RestoreAsync(path))) Ui.Info("The backup was restored.");
        }

        private async void btnSample_Click(object sender, EventArgs e)
        {
            if (!_services.Context.Data.IsEmpty && !Ui.Confirm("Replace all current data with sample data? Save a backup first if you want to keep it.")) return;
            if (await Ui.TryAsync(() => _services.Context.ReplaceAsync(SampleData.Create(DateTime.Now)))) Ui.Info("Sample data loaded.");
        }

        private void btnFolder_Click(object sender, EventArgs e)
        {
            Directory.CreateDirectory(_services.DataFolder);
            Process.Start(_services.DataFolder);
        }
    }
}
