using System;
using System.Collections.Generic;
using System.Linq;
using EventDesk.Core.Data;
using EventDesk.Core.Models;

namespace EventDesk.Core.Services
{
    /// <summary>Calculates the numbers on the dashboard and in the reports. It never changes data.</summary>
    public class StatisticsService
    {
        private readonly DataContext _context;
        private readonly Func<DateTime> _now;

        public StatisticsService(DataContext context, Func<DateTime> now)
        {
            _context = context;
            _now = now;
        }

        public DashboardSummary GetSummary()
        {
            DateTime now = _now();
            var pastEvents = new HashSet<Guid>(_context.Data.Events
                .Where(e => e.GetStatus(now) == EventStatus.Past).Select(e => e.Id));
            List<Ticket> active = _context.Data.Tickets.Where(t => t.IsActive).ToList();
            List<Ticket> forPastEvents = active.Where(t => pastEvents.Contains(t.EventId)).ToList();

            return new DashboardSummary
            {
                UpcomingEvents = _context.Data.Events.Count(e => e.GetStatus(now) == EventStatus.Upcoming),
                TicketsSold = active.Count,
                Revenue = active.Sum(t => t.PricePaid),
                // Only finished events count: nobody can have attended an event that has not started.
                CheckInRate = Ratio(forPastEvents.Count(t => t.Status == TicketStatus.CheckedIn), forPastEvents.Count)
            };
        }

        /// <summary>One row per event that starts between the two dates; both days are included.</summary>
        public List<EventReportRow> GetEventReport(DateTime from, DateTime to)
        {
            ILookup<Guid, Ticket> ticketsByEvent = _context.Data.Tickets.ToLookup(t => t.EventId);
            return EventsBetween(from, to)
                .OrderBy(e => e.StartsAt)
                .Select(e =>
                {
                    List<Ticket> all = ticketsByEvent[e.Id].ToList();
                    int sold = all.Count(t => t.IsActive);
                    return new EventReportRow
                    {
                        EventName = e.Name,
                        StartsAt = e.StartsAt,
                        Capacity = e.Capacity,
                        Sold = sold,
                        CheckedIn = all.Count(t => t.Status == TicketStatus.CheckedIn),
                        Refunded = all.Count(t => t.Status == TicketStatus.Refunded),
                        Occupancy = Ratio(sold, e.Capacity),
                        Revenue = all.Where(t => t.IsActive).Sum(t => t.PricePaid)
                    };
                })
                .ToList();
        }

        public Dictionary<TicketType, int> GetTicketsByType(DateTime from, DateTime to)
        {
            var eventIds = new HashSet<Guid>(EventsBetween(from, to).Select(e => e.Id));
            List<Ticket> tickets = _context.Data.Tickets.Where(t => t.IsActive && eventIds.Contains(t.EventId)).ToList();
            return Enum.GetValues(typeof(TicketType)).Cast<TicketType>()
                .ToDictionary(type => type, type => tickets.Count(t => t.Type == type));
        }

        private IEnumerable<EventItem> EventsBetween(DateTime from, DateTime to)
        {
            return _context.Data.Events.Where(e => e.StartsAt >= from.Date && e.StartsAt < to.Date.AddDays(1));
        }

        private static double Ratio(int part, int whole)
        {
            return whole == 0 ? 0 : (double)part / whole;
        }
    }
}
