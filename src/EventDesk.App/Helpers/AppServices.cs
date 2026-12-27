using System;
using System.IO;
using EventDesk.Core.Data;
using EventDesk.Core.Services;

namespace EventDesk.App.Helpers
{
    /// <summary>Creates the services once and passes them to every screen.</summary>
    public class AppServices
    {
        public string DataFolder { get; private set; }
        public DataContext Context { get; private set; }
        public EventService Events { get; private set; }
        public AttendeeService Attendees { get; private set; }
        public TicketService Tickets { get; private set; }
        public StatisticsService Statistics { get; private set; }
        public BackupService Backup { get; private set; }

        public AppServices(string dataFolder)
        {
            Func<DateTime> now = () => DateTime.Now;
            DataFolder = dataFolder;
            Context = new DataContext(new JsonDataStore(Path.Combine(dataFolder, "eventdesk.json")));
            Events = new EventService(Context, now);
            Attendees = new AttendeeService(Context);
            Tickets = new TicketService(Context, now);
            Statistics = new StatisticsService(Context, now);
            Backup = new BackupService(Context);
        }

        // The theme choice is one word in its own small file, separate from the business data.
        private string ThemePath { get { return Path.Combine(DataFolder, "theme.txt"); } }

        public bool LoadDarkTheme()
        {
            try { return File.Exists(ThemePath) && File.ReadAllText(ThemePath).Trim() == "dark"; }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException) { return false; }
        }

        public void SaveDarkTheme(bool dark)
        {
            try
            {
                Directory.CreateDirectory(DataFolder);
                File.WriteAllText(ThemePath, dark ? "dark" : "light");
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                // Not important enough to interrupt the user: the theme is only forgotten at the next start.
            }
        }
    }
}
