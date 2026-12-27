using System;
using System.Linq;
using System.Threading.Tasks;
using EventDesk.Core.Data;
using EventDesk.Core.Models;
using EventDesk.Core.Services;
using EventDesk.Core.Validation;

namespace EventDesk.Tests
{
    /// <summary>Keeps data in memory only, so the service tests never touch the disk.</summary>
    public class MemoryStore : IDataStore
    {
        public int Saves;
        public Task<LoadResult> LoadAsync() { return Task.FromResult(new LoadResult { Data = new AppData() }); }
        public Task SaveAsync(AppData data) { Saves++; return Task.FromResult(0); }
    }

    public class ServiceTests
    {
        private DateTime _now = new DateTime(2026, 1, 10, 12, 0, 0);
        private readonly MemoryStore _store = new MemoryStore();
        private readonly DataContext _context;
        private readonly EventService _events;
        private readonly AttendeeService _attendees;
        private readonly TicketService _tickets;
        private readonly StatisticsService _statistics;

        public ServiceTests()
        {
            _context = new DataContext(_store);
            _events = new EventService(_context, () => _now);
            _attendees = new AttendeeService(_context);
            _tickets = new TicketService(_context, () => _now);
            _statistics = new StatisticsService(_context, () => _now);
        }

        private EventItem AddEvent(string name = "Concert", int capacity = 10, decimal price = 100, int days = 5)
        {
            var item = new EventItem { Name = name, Venue = "Hall", Capacity = capacity, BasePrice = price, StartsAt = _now.AddDays(days) };
            _events.AddAsync(item).Wait();
            return item;
        }

        private Attendee AddAttendee(string email = "a@example.com")
        {
            var attendee = new Attendee { FullName = "Person " + email, Email = email };
            _attendees.AddAsync(attendee).Wait();
            return attendee;
        }

        private Ticket Sell(EventItem item, Attendee attendee, TicketType type = TicketType.Standard)
        {
            return _tickets.SellAsync(item.Id, attendee.Id, type).GetAwaiter().GetResult();
        }

        public void Event_can_be_added_updated_and_deleted()
        {
            EventItem item = AddEvent();
            item.Name = "  New name ";
            _events.UpdateAsync(item).Wait();
            Expect.Equal("New name", _events.Get(item.Id).Name);
            _events.DeleteAsync(item.Id).Wait();
            Expect.Equal(0, _events.Search().Count);
            Expect.Equal(3, _store.Saves);
        }

        public void Invalid_event_reports_every_wrong_field()
        {
            var ex = Expect.Throws<ValidationException>(() =>
                _events.AddAsync(new EventItem { StartsAt = _now.AddDays(-1), BasePrice = -1 }));
            Expect.Equal("BasePrice,Capacity,Name,StartsAt,Venue", string.Join(",", ex.Errors.Select(e => e.Field).OrderBy(f => f)));
            Expect.Equal(0, _store.Saves);
        }

        public void Editing_a_copy_does_not_change_the_stored_event()
        {
            EventItem item = AddEvent();
            _events.Get(item.Id).Name = "Changed";
            Expect.Equal("Concert", _events.Get(item.Id).Name);
        }

        public void Past_event_can_be_corrected_but_not_moved_to_another_past_date()
        {
            EventItem item = AddEvent();
            _now = _now.AddDays(10);
            item.Venue = "Correct hall";
            _events.UpdateAsync(item).Wait();
            item.StartsAt = item.StartsAt.AddDays(-1);
            Expect.Throws<ValidationException>(() => _events.UpdateAsync(item));
        }

        public void Search_combines_text_category_and_status()
        {
            AddEvent("Rock night");
            AddEvent("Rock morning");
            AddEvent("Yoga");
            Expect.Equal(2, _events.Search("ROCK").Count);
            Expect.Equal(1, _events.Search("night rock").Count);
            Expect.Equal(3, _events.Search(category: EventCategory.Concert).Count);
            Expect.Equal(0, _events.Search("rock", status: EventStatus.Past).Count);
        }

        public void Capacity_cannot_go_below_tickets_sold()
        {
            EventItem item = AddEvent();
            Sell(item, AddAttendee("a@example.com"));
            Sell(item, AddAttendee("b@example.com"));
            item.Capacity = 1;
            Expect.Throws<ValidationException>(() => _events.UpdateAsync(item));
        }

        public void Event_with_tickets_cannot_be_deleted_but_can_be_cancelled()
        {
            EventItem item = AddEvent();
            Ticket ticket = Sell(item, AddAttendee());
            Expect.Throws<BusinessRuleException>(() => _events.DeleteAsync(item.Id));
            Expect.Equal(1, _events.CancelAsync(item.Id).Result);
            Expect.Equal(TicketStatus.Refunded, ticket.Status);
            Expect.Equal(EventStatus.Cancelled, _events.Search().Single().Status);
        }

        public void Email_must_be_valid_and_unique()
        {
            AddAttendee("a@example.com");
            Expect.Throws<ValidationException>(() => _attendees.AddAsync(new Attendee { FullName = "B", Email = "A@EXAMPLE.com" }));
            foreach (string bad in new[] { "", "abc", "a@b", "a b@c.com", "a@b..com" })
                Expect.Throws<ValidationException>(() => _attendees.AddAsync(new Attendee { FullName = "B", Email = bad }));
        }

        public void Phone_is_optional_but_checked()
        {
            _attendees.AddAsync(new Attendee { FullName = "A", Email = "a@example.com", Phone = "+389 70 123 456" }).Wait();
            Expect.Throws<ValidationException>(() => _attendees.AddAsync(new Attendee { FullName = "B", Email = "b@example.com", Phone = "12ab" }));
        }

        public void Attendee_with_tickets_cannot_be_deleted()
        {
            Attendee attendee = AddAttendee();
            Sell(AddEvent(), attendee);
            Expect.Throws<BusinessRuleException>(() => _attendees.DeleteAsync(attendee.Id));
        }

        public void Ticket_price_depends_on_type_and_survives_price_changes()
        {
            EventItem item = AddEvent(price: 100);
            Ticket vip = Sell(item, AddAttendee("a@example.com"), TicketType.Vip);
            Ticket student = Sell(item, AddAttendee("b@example.com"), TicketType.Student);
            item.BasePrice = 500;
            _events.UpdateAsync(item).Wait();
            Expect.Equal(150m, vip.PricePaid);
            Expect.Equal(70m, student.PricePaid);
        }

        public void Sold_out_event_accepts_no_more_until_a_refund()
        {
            EventItem item = AddEvent(capacity: 1);
            Ticket first = Sell(item, AddAttendee("a@example.com"));
            Attendee second = AddAttendee("b@example.com");
            Expect.Throws<BusinessRuleException>(() => Sell(item, second));
            _tickets.RefundAsync(first.Id).Wait();
            Sell(item, second);
        }

        public void Same_attendee_cannot_buy_twice()
        {
            EventItem item = AddEvent();
            Attendee attendee = AddAttendee();
            Sell(item, attendee);
            Expect.Throws<BusinessRuleException>(() => Sell(item, attendee));
        }

        public void No_sales_after_the_event_started()
        {
            EventItem item = AddEvent();
            Attendee attendee = AddAttendee();
            _now = _now.AddDays(6);
            Expect.Throws<BusinessRuleException>(() => Sell(item, attendee));
        }

        public void Ticket_can_only_be_used_once()
        {
            Ticket ticket = Sell(AddEvent(), AddAttendee());
            TicketRow row = _tickets.CheckInAsync(" " + ticket.Code.ToLowerInvariant() + " ").Result;
            Expect.Equal(TicketStatus.CheckedIn, row.Status);
            Expect.Throws<BusinessRuleException>(() => _tickets.CheckInAsync(ticket.Code).GetAwaiter().GetResult());
            Expect.Throws<BusinessRuleException>(() => _tickets.RefundAsync(ticket.Id));
            _tickets.UndoCheckInAsync(ticket.Code).Wait();
            Expect.Equal(TicketStatus.Valid, ticket.Status);
        }

        public void Refunded_or_unknown_ticket_is_rejected_at_the_door()
        {
            Ticket ticket = Sell(AddEvent(), AddAttendee());
            _tickets.RefundAsync(ticket.Id).Wait();
            foreach (string code in new[] { ticket.Code, "EVT-NOPE", "", null })
                Expect.Throws<BusinessRuleException>(() => _tickets.CheckInAsync(code).GetAwaiter().GetResult());
        }

        public void Report_counts_sales_refunds_and_revenue()
        {
            EventItem item = AddEvent(capacity: 4, price: 100);
            Sell(item, AddAttendee("a@example.com"));
            Sell(item, AddAttendee("b@example.com"), TicketType.Vip);
            _tickets.RefundAsync(Sell(item, AddAttendee("c@example.com")).Id).Wait();

            EventReportRow row = _statistics.GetEventReport(item.StartsAt, item.StartsAt).Single();
            Expect.Equal(2, row.Sold);
            Expect.Equal(1, row.Refunded);
            Expect.Equal(0.5, row.Occupancy);
            Expect.Equal(250m, row.Revenue);
            Expect.Equal(0, _statistics.GetEventReport(item.StartsAt.AddDays(1), item.StartsAt.AddDays(2)).Count);
            Expect.Equal(1, _statistics.GetTicketsByType(item.StartsAt, item.StartsAt)[TicketType.Vip]);
        }

        public void Statistics_work_without_any_data()
        {
            Expect.Equal(0.0, _statistics.GetSummary().CheckInRate);
            Expect.Equal(0, _statistics.GetEventReport(_now, _now).Count);
        }

        public void Csv_keeps_quotes_separators_and_line_breaks()
        {
            var values = new object[] { "a,b", "say \"hi\"", "two\nlines", "Şahin" };
            foreach (string separator in new[] { ",", ";" })
            {
                string csv = Csv.Write(new[] { new object[] { "h1", "h2", "h3", "h4" }, values }, separator);
                Expect.Equal(string.Join("|", values), string.Join("|", Csv.Parse(csv)[1]));
            }
        }

        public void Csv_import_adds_good_rows_and_reports_bad_ones()
        {
            string csv = "Full Name;Email;Phone\r\nAna;ana@example.com;\r\nBad;not-an-email;\r\n\r\nAna 2;ANA@example.com;\r\nBen;ben@example.com;070 123 456\r\n";
            ImportResult result = _attendees.ImportCsvAsync(csv).Result;
            Expect.Equal(2, result.Imported);
            Expect.Equal(2, result.Problems.Count);
            Expect.Throws<BusinessRuleException>(() => _attendees.ImportCsvAsync("x,y\n1,2").GetAwaiter().GetResult());
        }

        public void Sample_data_follows_the_rules()
        {
            AppData data = SampleData.Create(_now);
            Expect.Equal(data.Tickets.Count, data.Tickets.Select(t => t.Code).Distinct().Count());
            Expect.Equal(0, data.Normalize());
            foreach (EventItem item in data.Events)
                if (data.Tickets.Count(t => t.EventId == item.Id && t.IsActive) > item.Capacity) throw new Exception(item.Name + " is oversold");
            if (data.Tickets.Any(t => t.PurchasedAt > _now)) throw new Exception("a ticket was sold in the future");
        }
    }
}
