using System;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using System.Xml;
using EventDesk.Core.Data;
using EventDesk.Core.Models;
using EventDesk.Core.Validation;

namespace EventDesk.Core.Services
{
    /// <summary>Exports everything to one JSON file and restores it again.</summary>
    public class BackupService
    {
        private readonly DataContext _context;

        public BackupService(DataContext context)
        {
            _context = context;
        }

        public Task ExportAsync(string path)
        {
            byte[] json = JsonFile.Serialize(_context.Data);
            return Task.Run(() => File.WriteAllBytes(path, json));
        }

        public async Task RestoreAsync(string path)
        {
            AppData data;
            try
            {
                data = await Task.Run(() => JsonFile.Deserialize<AppData>(File.ReadAllBytes(path)));
            }
            catch (Exception ex) when (ex is SerializationException || ex is XmlException || ex is FormatException)
            {
                throw new BusinessRuleException("This file is not a valid EventDesk backup. Your current data was not changed.");
            }

            data.Normalize();
            bool incomplete = data.Events.Any(e => string.IsNullOrEmpty(e.Name)) || data.Attendees.Any(a => string.IsNullOrEmpty(a.FullName));
            if (data.IsEmpty || incomplete)
                throw new BusinessRuleException("This file contains no usable EventDesk data. Your current data was not changed.");
            await _context.ReplaceAsync(data);
        }
    }
}
