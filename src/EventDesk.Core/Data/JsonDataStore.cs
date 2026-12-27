using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using EventDesk.Core.Models;
using EventDesk.Core.Validation;

namespace EventDesk.Core.Data
{
    /// <summary>
    /// Keeps all data in one JSON file. Each save goes to a temporary file first and then
    /// replaces the real one, so a crash cannot leave a half-written file. The previous
    /// version is kept as a .bak file and is used when the main file is damaged.
    /// </summary>
    public class JsonDataStore : IDataStore
    {
        private readonly string _path;
        private readonly SemaphoreSlim _writeLock = new SemaphoreSlim(1, 1);

        public JsonDataStore(string path)
        {
            _path = path;
        }

        private string BackupPath { get { return _path + ".bak"; } }

        public Task<LoadResult> LoadAsync()
        {
            return Task.Run(() => Load());
        }

        public async Task SaveAsync(AppData data)
        {
            // Serialize before the first await: the lists cannot change while they are being read.
            byte[] json = JsonFile.Serialize(data);

            await _writeLock.WaitAsync().ConfigureAwait(false);
            try
            {
                await Task.Run(() => Write(json)).ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                throw new StorageException(
                    "The change could not be written to disk. It is still in memory and will be written with the next save.\n\n" + ex.Message, ex);
            }
            finally
            {
                _writeLock.Release();
            }
        }

        private void Write(byte[] json)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_path));
            string temp = _path + ".tmp";
            File.WriteAllBytes(temp, json);

            if (File.Exists(_path)) File.Replace(temp, _path, BackupPath);
            else File.Move(temp, _path);
        }

        private LoadResult Load()
        {
            bool mainExists = File.Exists(_path);
            if (!mainExists && !File.Exists(BackupPath))
                return new LoadResult { Data = new AppData() };

            AppData data;
            if (mainExists && TryRead(_path, out data))
                return Finish(data, null);

            string kept = null;
            if (mainExists)
            {
                kept = _path + ".damaged-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
                File.Copy(_path, kept, true);
            }

            string keptNote = kept == null ? "" : "\n\nThe damaged file was kept as " + Path.GetFileName(kept) + ".";
            if (TryRead(BackupPath, out data))
            {
                // Remove the damaged file, or the next save would copy it over the good backup.
                if (mainExists) File.Delete(_path);
                return Finish(data, "The data file could not be read, so the previous saved version was loaded." + keptNote);
            }

            return Finish(new AppData(), "The data file could not be read and there is no usable backup. The application starts empty." + keptNote);
        }

        private static LoadResult Finish(AppData data, string notice)
        {
            int removed = data.Normalize();
            if (removed > 0)
                notice = (notice == null ? "" : notice + "\n\n") + removed + " ticket(s) without a matching event or attendee were skipped.";
            return new LoadResult { Data = data, Notice = notice };
        }

        private static bool TryRead(string path, out AppData data)
        {
            data = null;
            if (!File.Exists(path)) return false;
            byte[] json = File.ReadAllBytes(path);
            try
            {
                data = JsonFile.Deserialize<AppData>(json);
                return true;
            }
            catch (Exception)
            {
                return false; // Not valid JSON: the caller falls back to the backup.
            }
        }
    }
}
