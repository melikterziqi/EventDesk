using System;
using System.IO;
using System.Windows.Forms;
using EventDesk.App.Helpers;

namespace EventDesk.App
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "EventDesk");

            // The last safety net: an unexpected error is logged and explained instead of crashing.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (sender, e) =>
            {
                Log(folder, e.Exception);
                Ui.Warn("Something unexpected went wrong. You can continue working.\n\nDetails were written to errors.log in the data folder.");
            };
            AppDomain.CurrentDomain.UnhandledException += (sender, e) => Log(folder, e.ExceptionObject);

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm(new AppServices(folder)));
        }

        private static void Log(string folder, object error)
        {
            try
            {
                Directory.CreateDirectory(folder);
                File.AppendAllText(Path.Combine(folder, "errors.log"), DateTime.Now + "\r\n" + error + "\r\n\r\n");
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }
}
