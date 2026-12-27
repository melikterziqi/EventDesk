using System;
using System.IO;
using System.Linq;
using EventDesk.Core.Data;
using EventDesk.Core.Models;
using EventDesk.Core.Services;
using EventDesk.Core.Validation;

namespace EventDesk.Tests
{
    public class StorageTests
    {
        private readonly string _folder = Path.Combine(Path.GetTempPath(), "EventDeskTests-" + Guid.NewGuid());
        private string FilePath { get { return Path.Combine(_folder, "data.json"); } }

        private JsonDataStore NewStore() { return new JsonDataStore(FilePath); }

        public void Data_is_the_same_after_save_and_load()
        {
            AppData before = SampleData.Create(new DateTime(2026, 1, 10, 12, 0, 0));
            before.Events[0].Name = "Çelebi \"Live\" / Ќе";
            NewStore().SaveAsync(before).Wait();
            LoadResult after = NewStore().LoadAsync().Result;

            Expect.Equal(null, after.Notice);
            Expect.Equal(
                Convert.ToBase64String(JsonFile.Serialize(before)),
                Convert.ToBase64String(JsonFile.Serialize(after.Data)));
            Expect.Equal(before.Events[0].StartsAt, after.Data.Events[0].StartsAt);
        }

        public void First_start_without_a_file_gives_empty_data()
        {
            LoadResult result = NewStore().LoadAsync().Result;
            Expect.Equal(true, result.Data.IsEmpty);
            Expect.Equal(null, result.Notice);
        }

        public void Damaged_file_falls_back_to_the_previous_version()
        {
            var data = new AppData();
            data.Attendees.Add(new Attendee { FullName = "Ana", Email = "ana@example.com" });
            NewStore().SaveAsync(data).Wait();
            NewStore().SaveAsync(data).Wait(); // The second save creates the backup.
            File.WriteAllText(FilePath, "{ \"Events\": [ broken");

            LoadResult result = NewStore().LoadAsync().Result;
            Expect.Equal("Ana", result.Data.Attendees.Single().FullName);
            Expect.Equal(false, result.Notice == null);
            Expect.Equal(1, Directory.GetFiles(_folder, "*.damaged-*").Length);

            // Saving again must not replace the good backup with the damaged file.
            NewStore().SaveAsync(result.Data).Wait();
            Expect.Equal(null, NewStore().LoadAsync().Result.Notice);
        }

        public void Many_quick_saves_leave_the_last_version()
        {
            JsonDataStore store = NewStore();
            var data = new AppData();
            var saves = Enumerable.Range(1, 30).Select(i =>
            {
                data.Attendees.Add(new Attendee { FullName = "P" + i, Email = i + "@example.com" });
                return store.SaveAsync(data);
            }).ToArray();
            System.Threading.Tasks.Task.WaitAll(saves);
            Expect.Equal(30, store.LoadAsync().Result.Data.Attendees.Count);
        }

        public void Unwritable_location_gives_a_readable_error()
        {
            Directory.CreateDirectory(FilePath); // A folder is in the way of the file.
            Expect.Throws<StorageException>(() => NewStore().SaveAsync(new AppData()).GetAwaiter().GetResult());
        }

        public void Backup_can_be_restored_and_bad_files_change_nothing()
        {
            var context = new DataContext(NewStore());
            context.ReplaceAsync(SampleData.Create(DateTime.Now)).Wait();
            var backup = new BackupService(context);
            string good = Path.Combine(_folder, "backup.json"), bad = Path.Combine(_folder, "bad.json");
            backup.ExportAsync(good).Wait();
            int events = context.Data.Events.Count;

            foreach (string content in new[] { "hello", "", "{}", "[1,2]" })
            {
                File.WriteAllText(bad, content);
                Expect.Throws<BusinessRuleException>(() => backup.RestoreAsync(bad).GetAwaiter().GetResult());
                Expect.Equal(events, context.Data.Events.Count);
            }

            context.ReplaceAsync(new AppData()).Wait();
            backup.RestoreAsync(good).Wait();
            Expect.Equal(events, context.Data.Events.Count);
        }
    }
}
