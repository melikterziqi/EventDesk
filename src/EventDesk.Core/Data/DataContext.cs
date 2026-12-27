using System;
using System.Threading.Tasks;
using EventDesk.Core.Models;

namespace EventDesk.Core.Data
{
    /// <summary>Holds the loaded data in memory; every service shares one instance.</summary>
    public class DataContext
    {
        private readonly IDataStore _store;

        public AppData Data { get; private set; }

        /// <summary>The save that is running now, or the last one that ran.</summary>
        public Task PendingSave { get; private set; }

        /// <summary>Raised after each successful save.</summary>
        public event EventHandler Saved;

        public DataContext(IDataStore store)
        {
            _store = store;
            Data = new AppData();
            PendingSave = Task.FromResult(0);
        }

        public async Task<string> LoadAsync()
        {
            LoadResult result = await _store.LoadAsync();
            Data = result.Data;
            return result.Notice;
        }

        public async Task SaveAsync()
        {
            PendingSave = _store.SaveAsync(Data);
            await PendingSave;
            var handler = Saved;
            if (handler != null) handler(this, EventArgs.Empty);
        }

        public Task ReplaceAsync(AppData data)
        {
            data.Normalize();
            Data = data;
            return SaveAsync();
        }
    }
}
