using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EventDesk.Core.Data;
using EventDesk.Core.Models;
using EventDesk.Core.Validation;

namespace EventDesk.Core.Services
{
    public class EventService
    {
        private readonly DataContext _context;
        private readonly Func<DateTime> _now;

        public EventService(DataContext context, Func<DateTime> now)
        {
            _context = context;
            _now = now;
        }

        /// <summary>Null filters mean "all".</summary>
        public List<EventRow> Search(string text = null, EventCategory? category = null, EventStatus? status = null)
        {
            DateTime now = _now();
            var soldByEvent = _context.Data.Tickets.Where(t => t.IsActive)
                .GroupBy(t => t.EventId).ToDictionary(g => g.Key, g => g.Count());

            return _context.Data.Events
                .Where(e => TextSearch.Matches(text, e.Name, e.Venue, e.Description))
                .Where(e => category == null || e.Category == category)
                .Where(e => status == null || e.GetStatus(now) == status)
                .OrderBy(e => e.StartsAt)
                .Select(e => new EventRow
                {
                    Id = e.Id,
                    Name = e.Name,
                    Category = e.Category,
                    Venue = e.Venue,
                    StartsAt = e.StartsAt,
                    Capacity = e.Capacity,
                    BasePrice = e.BasePrice,
                    Status = e.GetStatus(now),
                    Sold = soldByEvent.ContainsKey(e.Id) ? soldByEvent[e.Id] : 0
                })
                .ToList();
        }

        /// <summary>Returns a copy; changes only count after UpdateAsync.</summary>
        public EventItem Get(Guid id)
        {
            return Find(id).Copy();
        }

        public Task AddAsync(EventItem item)
        {
            Check(EventValidator.Validate(item, _now(), true));
            _context.Data.Events.Add(Clean(item.Copy()));
            return _context.SaveAsync();
        }

        public Task UpdateAsync(EventItem item)
        {
            EventItem stored = Find(item.Id);
            if (stored.IsCancelled)
                throw new BusinessRuleException("A cancelled event cannot be edited.");

            // Only a changed date has to be in the future, so details of a past event can be corrected.
            var errors = EventValidator.Validate(item, _now(), item.StartsAt != stored.StartsAt);
            int sold = CountActiveTickets(item.Id);
            if (item.Capacity < sold)
                errors.Add(new FieldError("Capacity", "Capacity cannot be below the " + sold + " tickets already sold."));
            Check(errors);

            int index = _context.Data.Events.IndexOf(stored);
            _context.Data.Events[index] = Clean(item.Copy());
            return _context.SaveAsync();
        }

        /// <summary>Deletes an event that never sold a ticket. Others must be cancelled, to keep the sales history.</summary>
        public Task DeleteAsync(Guid id)
        {
            EventItem stored = Find(id);
            if (_context.Data.Tickets.Any(t => t.EventId == id))
                throw new BusinessRuleException("This event has tickets in its history, so it cannot be deleted. Cancel it instead.");

            _context.Data.Events.Remove(stored);
            return _context.SaveAsync();
        }

        /// <summary>Cancels the event and refunds its active tickets. Returns the number refunded.</summary>
        public async Task<int> CancelAsync(Guid id)
        {
            EventItem stored = Find(id);
            EventStatus status = stored.GetStatus(_now());
            if (status == EventStatus.Cancelled) throw new BusinessRuleException("This event is already cancelled.");
            if (status == EventStatus.Past) throw new BusinessRuleException("This event has already taken place.");

            var refunded = _context.Data.Tickets.Where(t => t.EventId == id && t.IsActive).ToList();
            foreach (Ticket ticket in refunded)
            {
                ticket.Status = TicketStatus.Refunded;
                ticket.CheckedInAt = null;
            }
            stored.IsCancelled = true;
            await _context.SaveAsync();
            return refunded.Count;
        }

        public int CountActiveTickets(Guid eventId)
        {
            return _context.Data.Tickets.Count(t => t.EventId == eventId && t.IsActive);
        }

        private EventItem Find(Guid id)
        {
            EventItem item = _context.Data.Events.FirstOrDefault(e => e.Id == id);
            if (item == null) throw new BusinessRuleException("This event no longer exists.");
            return item;
        }

        private static EventItem Clean(EventItem item)
        {
            item.Name = item.Name.Trim();
            item.Venue = item.Venue.Trim();
            item.Description = (item.Description ?? "").Trim();
            return item;
        }

        private static void Check(List<FieldError> errors)
        {
            if (errors.Count > 0) throw new ValidationException(errors);
        }
    }
}
