using System;

namespace EventDesk.Core.Models
{
    // DTOs: flat, read-only shapes that the tables on screen display.

    public class EventRow
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public EventCategory Category { get; set; }
        public string Venue { get; set; }
        public DateTime StartsAt { get; set; }
        public int Sold { get; set; }
        public int Capacity { get; set; }
        public decimal BasePrice { get; set; }
        public EventStatus Status { get; set; }
    }

    public class AttendeeRow
    {
        public Guid Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public int Tickets { get; set; }
        public decimal TotalSpent { get; set; }
    }

    public class TicketRow
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public string EventName { get; set; }
        public string AttendeeName { get; set; }
        public TicketType Type { get; set; }
        public decimal PricePaid { get; set; }
        public DateTime PurchasedAt { get; set; }
        public TicketStatus Status { get; set; }
        public DateTime? CheckedInAt { get; set; }
    }

    public class EventReportRow
    {
        public string EventName { get; set; }
        public DateTime StartsAt { get; set; }
        public int Capacity { get; set; }
        public int Sold { get; set; }
        public int CheckedIn { get; set; }
        public int Refunded { get; set; }
        public double Occupancy { get; set; }
        public decimal Revenue { get; set; }
    }

    public class DashboardSummary
    {
        public int UpcomingEvents { get; set; }
        public int TicketsSold { get; set; }
        public decimal Revenue { get; set; }
        public double CheckInRate { get; set; }
    }
}
