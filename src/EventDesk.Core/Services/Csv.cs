using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using EventDesk.Core.Models;

namespace EventDesk.Core.Services
{
    /// <summary>Reads and writes CSV text, including quoted values that contain separators or line breaks.</summary>
    public static class Csv
    {
        public static string Write(IEnumerable<IEnumerable<object>> rows, string separator = ",")
        {
            var text = new StringBuilder();
            foreach (IEnumerable<object> row in rows)
                text.Append(string.Join(separator, row.Select(v => Escape(v, separator)))).Append("\r\n");
            return text.ToString();
        }

        public static List<string[]> Parse(string text)
        {
            text = (text ?? "").TrimStart('\uFEFF');
            char separator = DetectSeparator(text);
            var rows = new List<string[]>();
            var row = new List<string>();
            var cell = new StringBuilder();
            bool quoted = false;

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (quoted)
                {
                    if (c != '"') cell.Append(c);
                    else if (i + 1 < text.Length && text[i + 1] == '"') { cell.Append('"'); i++; }
                    else quoted = false;
                }
                else if (c == '"') quoted = true;
                else if (c == separator) { row.Add(cell.ToString()); cell.Clear(); }
                else if (c == '\n') EndRow(rows, row, cell);
                else if (c != '\r') cell.Append(c);
            }
            EndRow(rows, row, cell);
            return rows;
        }

        public static string Events(IEnumerable<EventRow> rows, string separator)
        {
            return Table(separator, new object[] { "Name", "Category", "Venue", "StartsAt", "Sold", "Capacity", "BasePrice", "Status" },
                rows.Select(r => new object[] { r.Name, r.Category, r.Venue, r.StartsAt, r.Sold, r.Capacity, r.BasePrice, r.Status }));
        }

        public static string Attendees(IEnumerable<AttendeeRow> rows, string separator)
        {
            return Table(separator, new object[] { "FullName", "Email", "Phone", "Tickets", "TotalSpent" },
                rows.Select(r => new object[] { r.FullName, r.Email, r.Phone, r.Tickets, r.TotalSpent }));
        }

        public static string Tickets(IEnumerable<TicketRow> rows, string separator)
        {
            return Table(separator, new object[] { "Code", "Event", "Attendee", "Type", "PricePaid", "PurchasedAt", "Status", "CheckedInAt" },
                rows.Select(r => new object[] { r.Code, r.EventName, r.AttendeeName, r.Type, r.PricePaid, r.PurchasedAt, r.Status, r.CheckedInAt }));
        }

        public static string Report(IEnumerable<EventReportRow> rows, string separator)
        {
            return Table(separator, new object[] { "Event", "StartsAt", "Capacity", "Sold", "CheckedIn", "Refunded", "OccupancyPercent", "Revenue" },
                rows.Select(r => new object[] { r.EventName, r.StartsAt, r.Capacity, r.Sold, r.CheckedIn, r.Refunded, Math.Round(r.Occupancy * 100, 1), r.Revenue }));
        }

        private static string Table(string separator, object[] header, IEnumerable<object[]> rows)
        {
            return Write(new[] { header }.Concat(rows), separator);
        }

        private static void EndRow(List<string[]> rows, List<string> row, StringBuilder cell)
        {
            row.Add(cell.ToString());
            cell.Clear();
            if (row.Any(value => value.Trim().Length > 0)) rows.Add(row.ToArray()); // Skips blank lines.
            row.Clear();
        }

        /// <summary>Excel writes semicolons instead of commas in many European regions.</summary>
        private static char DetectSeparator(string text)
        {
            string firstLine = text.Split('\n')[0];
            return firstLine.Count(c => c == ';') > firstLine.Count(c => c == ',') ? ';' : ',';
        }

        private static string Escape(object value, string separator)
        {
            string text = value is DateTime
                ? ((DateTime)value).ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)
                : Convert.ToString(value, CultureInfo.InvariantCulture) ?? "";
            bool needsQuotes = text.Contains(separator) || text.IndexOfAny(new[] { '"', '\n', '\r' }) >= 0;
            return needsQuotes ? "\"" + text.Replace("\"", "\"\"") + "\"" : text;
        }
    }
}
