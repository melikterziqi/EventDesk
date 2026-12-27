using System.Threading.Tasks;
using EventDesk.Core.Models;

namespace EventDesk.Core.Data
{
    public class LoadResult
    {
        public AppData Data { get; set; }

        /// <summary>A message for the user when something was repaired; otherwise null.</summary>
        public string Notice { get; set; }
    }

    /// <summary>
    /// Where the data is kept. The services only know this interface, so the JSON file
    /// could be replaced by a database without changing them.
    /// </summary>
    public interface IDataStore
    {
        Task<LoadResult> LoadAsync();
        Task SaveAsync(AppData data);
    }
}
