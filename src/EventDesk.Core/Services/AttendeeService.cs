using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EventDesk.Core.Data;
using EventDesk.Core.Models;
using EventDesk.Core.Validation;

namespace EventDesk.Core.Services
{
    public class ImportResult
    {
        public int Imported { get; set; }
        public List<string> Problems { get; private set; }

        public ImportResult()
        {
            Problems = new List<string>();
        }
    }

    public class AttendeeService
    {
        private readonly DataContext _context;

        public AttendeeService(DataContext context)
        {
            _context = context;
        }

        public List<AttendeeRow> Search(string text = null)
        {
            var ticketsByAttendee = _context.Data.Tickets.Where(t => t.IsActive).ToLookup(t => t.AttendeeId);
            return _context.Data.Attendees
                .Where(a => TextSearch.Matches(text, a.FullName, a.Email, a.Phone))
                .OrderBy(a => a.FullName, StringComparer.CurrentCultureIgnoreCase)
                .Select(a => new AttendeeRow
                {
                    Id = a.Id,
                    FullName = a.FullName,
                    Email = a.Email,
                    Phone = a.Phone,
                    Tickets = ticketsByAttendee[a.Id].Count(),
                    TotalSpent = ticketsByAttendee[a.Id].Sum(t => t.PricePaid)
                })
                .ToList();
        }

        public List<Attendee> GetAll()
        {
            return _context.Data.Attendees
                .OrderBy(a => a.FullName, StringComparer.CurrentCultureIgnoreCase)
                .Select(a => a.Copy()).ToList();
        }

        public Attendee Get(Guid id)
        {
            return Find(id).Copy();
        }

        public Task AddAsync(Attendee attendee)
        {
            Check(attendee);
            _context.Data.Attendees.Add(Clean(attendee.Copy()));
            return _context.SaveAsync();
        }

        public Task UpdateAsync(Attendee attendee)
        {
            Attendee stored = Find(attendee.Id);
            Check(attendee);
            int index = _context.Data.Attendees.IndexOf(stored);
            _context.Data.Attendees[index] = Clean(attendee.Copy());
            return _context.SaveAsync();
        }

        public Task DeleteAsync(Guid id)
        {
            Attendee stored = Find(id);
            if (_context.Data.Tickets.Any(t => t.AttendeeId == id))
                throw new BusinessRuleException("This attendee has tickets in the sales history, so they cannot be deleted.");

            _context.Data.Attendees.Remove(stored);
            return _context.SaveAsync();
        }

        /// <summary>Adds the valid rows and reports the others with their row number.</summary>
        public async Task<ImportResult> ImportCsvAsync(string csv)
        {
            List<string[]> rows = Csv.Parse(csv);
            var result = new ImportResult();
            if (rows.Count == 0) throw new BusinessRuleException("The file is empty.");

            List<string> header = rows[0].Select(h => h.Trim().Replace(" ", "").ToLowerInvariant()).ToList();
            int name = header.IndexOf("fullname"), email = header.IndexOf("email"), phone = header.IndexOf("phone");
            if (name < 0 || email < 0)
                throw new BusinessRuleException("The first row must contain the column names FullName and Email (Phone is optional).");

            for (int i = 1; i < rows.Count; i++)
            {
                string[] row = rows[i];
                var attendee = new Attendee { FullName = Cell(row, name), Email = Cell(row, email), Phone = Cell(row, phone) };
                try
                {
                    Check(attendee);
                    _context.Data.Attendees.Add(Clean(attendee));
                    result.Imported++;
                }
                catch (ValidationException ex)
                {
                    result.Problems.Add("Row " + (i + 1) + ": " + string.Join(" ", ex.Errors.Select(e => e.Message)));
                }
            }

            if (result.Imported > 0) await _context.SaveAsync();
            return result;
        }

        private static string Cell(string[] row, int index)
        {
            return index >= 0 && index < row.Length ? row[index] : "";
        }

        private void Check(Attendee attendee)
        {
            List<FieldError> errors = AttendeeValidator.Validate(attendee);
            string email = (attendee.Email ?? "").Trim();
            bool taken = _context.Data.Attendees.Any(a =>
                a.Id != attendee.Id && string.Equals(a.Email, email, StringComparison.OrdinalIgnoreCase));
            if (taken) errors.Add(new FieldError("Email", "Another attendee already uses " + email + "."));
            if (errors.Count > 0) throw new ValidationException(errors);
        }

        private Attendee Find(Guid id)
        {
            Attendee attendee = _context.Data.Attendees.FirstOrDefault(a => a.Id == id);
            if (attendee == null) throw new BusinessRuleException("This attendee no longer exists.");
            return attendee;
        }

        private static Attendee Clean(Attendee attendee)
        {
            attendee.FullName = attendee.FullName.Trim();
            attendee.Email = attendee.Email.Trim();
            attendee.Phone = (attendee.Phone ?? "").Trim();
            return attendee;
        }
    }
}
