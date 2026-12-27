using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using EventDesk.Core.Validation;

namespace EventDesk.App.Helpers
{
    /// <summary>Messages, questions and file dialogs that several screens share.</summary>
    public static class Ui
    {
        public static void Info(string message) { Show(message, MessageBoxIcon.Information); }
        public static void Warn(string message) { Show(message, MessageBoxIcon.Warning); }

        private static void Show(string message, MessageBoxIcon icon)
        {
            MessageBox.Show(message, "EventDesk", MessageBoxButtons.OK, icon);
        }

        public static bool Confirm(string question)
        {
            return MessageBox.Show(question, "EventDesk", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        /// <summary>Runs an action and turns expected problems into a friendly message. Returns true on success.</summary>
        public static async Task<bool> TryAsync(Func<Task> action)
        {
            try
            {
                await action();
                return true;
            }
            catch (UserFacingException ex)
            {
                Warn(ex.Message);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Warn("The file could not be opened or saved. Close it in other programs and try again.\n\n" + ex.Message);
            }
            return false;
        }

        /// <summary>
        /// Saves the record of an edit form. The form stays open when the input must be corrected,
        /// and each problem is marked next to its field.
        /// </summary>
        public static async Task SaveFormAsync(Form form, ErrorProvider errors, Dictionary<string, Control> fields, Func<Task> save)
        {
            errors.Clear();
            form.Enabled = false; // Stops a second click while the file is being written.
            Control firstWrong = null;
            try
            {
                await save();
                form.DialogResult = DialogResult.OK;
            }
            catch (ValidationException ex)
            {
                foreach (FieldError error in ex.Errors)
                {
                    errors.SetError(fields[error.Field], error.Message);
                    firstWrong = firstWrong ?? fields[error.Field];
                }
                Warn(ex.Message);
            }
            catch (StorageException ex)
            {
                Warn(ex.Message);
                form.DialogResult = DialogResult.OK; // The record is already in memory.
            }
            catch (UserFacingException ex)
            {
                Warn(ex.Message);
            }
            finally
            {
                form.Enabled = true;
            }
            if (firstWrong != null) firstWrong.Focus();
        }

        public static string AskSavePath(string filter, string fileName)
        {
            using (var dialog = new SaveFileDialog { Filter = filter, FileName = fileName })
                return dialog.ShowDialog() == DialogResult.OK ? dialog.FileName : null;
        }

        public static string AskOpenPath(string filter)
        {
            using (var dialog = new OpenFileDialog { Filter = filter })
                return dialog.ShowDialog() == DialogResult.OK ? dialog.FileName : null;
        }

        /// <summary>Exports a table. Uses the separator of the user's region, so that Excel opens it in columns.</summary>
        public static async Task ExportCsvAsync(string name, Func<string, string> createCsv)
        {
            string path = AskSavePath("CSV file (*.csv)|*.csv", name + "-" + DateTime.Now.ToString("yyyy-MM-dd") + ".csv");
            if (path == null) return;

            string separator = CultureInfo.CurrentCulture.TextInfo.ListSeparator == ";" ? ";" : ",";
            string csv = createCsv(separator);
            // The byte order mark tells Excel that the file is UTF-8, which keeps letters like ş and č.
            bool saved = await TryAsync(() => Task.Run(() => File.WriteAllText(path, csv, new UTF8Encoding(true))));
            if (saved) Info("Exported to " + Path.GetFileName(path) + ".");
        }
    }
}
