using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EventDesk.Core.Data;
using EventDesk.Core.Models;
using EventDesk.Core.Validation;

namespace EventDesk.Core.Services
{
    public class TicketService
    {
        // Letters and digits that look alike (0/O, 1/I/L) are left out: codes are typed by hand at the door.
        private const string CodeAlphabet = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";
        private static readonly Random Random = new Random();

        private readonly DataContext _context;
        private readonly Func<DateTime> _now;

        public TicketService(DataContext context, Func<DateTime> now)
        {
            _context = context;
            _now = now;
        }

        public List<TicketRow> Search(string text = null, Guid? eventId = null, TicketStatus? status = null)
        {
            Dictionary<Guid, string> events = _context.Data.Events.ToDictionary(e => e.Id, e => e.Name);
            Dictionary<Guid, string> attendees = _context.Data.Attendees.ToDictionary(a => a.Id, a => a.FullName);

            return _context.Data.Tickets
                .Where(t => eventId == null || t.EventId == eventId)
                .Where(t => status == null || t.Status == status)
                .Select(t => new TicketRow
                {
                    Id = t.Id,
                    Code = t.Code,
                    EventName = events[t.EventId],
                    AttendeeName = attendees[t.AttendeeId],
                    Type = t.Type,
                    PricePaid = t.PricePaid,
                    PurchasedAt = t.PurchasedAt,
                    Status = t.Status,
                    CheckedInAt = t.CheckedInAt
                })
                .Where(r => TextSearch.Matches(text, r.Code, r.EventName, r.AttendeeName))
                .OrderByDescending(r => r.PurchasedAt)
                .ToList();
        }

        public async Task<Ticket> SellAsync(Guid eventId, Guid attendeeId, TicketType type)
        {
            EventItem item = _context.Data.Events.FirstOrDefault(e => e.Id == eventId);
            if (item == null) throw new BusinessRuleException("Choose an event.");
            if (_context.Data.Attendees.All(a => a.Id != attendeeId)) throw new BusinessRuleException("Choose an attendee.");

            EventStatus status = item.GetStatus(_now());
            if (status == EventStatus.Cancelled) throw new BusinessRuleException("This event is cancelled.");
            if (status == EventStatus.Past) throw new BusinessRuleException("This event has already started, so ticket sales are closed.");

            List<Ticket> active = _context.Data.Tickets.Where(t => t.EventId == eventId && t.IsActive).ToList();
            if (active.Any(t => t.AttendeeId == attendeeId))
                throw new BusinessRuleException("This attendee already has a ticket for this event.");
            if (active.Count >= item.Capacity)
                throw new BusinessRuleException("This event is sold out.");

            var ticket = new Ticket
            {
                Code = CreateUniqueCode(),
                EventId = eventId,
                AttendeeId = attendeeId,
                Type = type,
                PricePaid = TicketPricing.GetPrice(item.BasePrice, type),
                PurchasedAt = _now(),
                Status = TicketStatus.Valid
            };
            _context.Data.Tickets.Add(ticket);
            await _context.SaveAsync();
            return ticket;
        }

        public Task RefundAsync(Guid ticketId)
        {
            Ticket ticket = _context.Data.Tickets.FirstOrDefault(t => t.Id == ticketId);
            if (ticket == null) throw new BusinessRuleException("This ticket no longer exists.");
            if (ticket.Status == TicketStatus.Refunded) throw new BusinessRuleException("This ticket is already refunded.");
            if (ticket.Status == TicketStatus.CheckedIn) throw new BusinessRuleException("A ticket that was used at the door cannot be refunded.");

            ticket.Status = TicketStatus.Refunded;
            return _context.SaveAsync();
        }

        public async Task<TicketRow> CheckInAsync(string code)
        {
            Ticket ticket = FindByCode(code);
            if (ticket.Status == TicketStatus.Refunded)
                throw new BusinessRuleException("Ticket " + ticket.Code + " was refunded and is not valid.");
            if (ticket.Status == TicketStatus.CheckedIn)
                throw new BusinessRuleException("Ticket " + ticket.Code + " was already used on " + ticket.CheckedInAt.Value.ToString("g") + ".");

            ticket.Status = TicketStatus.CheckedIn;
            ticket.CheckedInAt = _now();
            await _context.SaveAsync();
            return Search(ticket.Code).First(r => r.Id == ticket.Id);
        }

        /// <summary>Corrects a check-in that was made by mistake.</summary>
        public Task UndoCheckInAsync(string code)
        {
            Ticket ticket = FindByCode(code);
            if (ticket.Status != TicketStatus.CheckedIn) throw new BusinessRuleException("This ticket is not checked in.");
            ticket.Status = TicketStatus.Valid;
            ticket.CheckedInAt = null;
            return _context.SaveAsync();
        }

        private Ticket FindByCode(string code)
        {
            string wanted = (code ?? "").Trim();
            if (wanted.Length == 0) throw new BusinessRuleException("Enter a ticket code.");
            Ticket ticket = _context.Data.Tickets.FirstOrDefault(t => string.Equals(t.Code, wanted, StringComparison.OrdinalIgnoreCase));
            if (ticket == null) throw new BusinessRuleException("There is no ticket with the code " + wanted + ".");
            return ticket;
        }

        private string CreateUniqueCode()
        {
            string code;
            do
            {
                var letters = Enumerable.Range(0, 6).Select(_ => CodeAlphabet[Random.Next(CodeAlphabet.Length)]);
                code = "EVT-" + new string(letters.ToArray());
            }
            while (_context.Data.Tickets.Any(t => t.Code == code));
            return code;
        }
    }
}
