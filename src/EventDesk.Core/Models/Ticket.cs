using System;
using System.Runtime.Serialization;

namespace EventDesk.Core.Models
{
    /// <summary>Links one attendee to one event.</summary>
    [DataContract]
    public class Ticket : Entity
    {
        [DataMember(Order = 1)] public string Code { get; set; }
        [DataMember(Order = 2)] public Guid EventId { get; set; }
        [DataMember(Order = 3)] public Guid AttendeeId { get; set; }
        [DataMember(Order = 4)] public TicketType Type { get; set; }

        /// <summary>Stored at the time of sale, so later price changes do not alter past revenue.</summary>
        [DataMember(Order = 5)] public decimal PricePaid { get; set; }
        [DataMember(Order = 6)] public DateTime PurchasedAt { get; set; }
        [DataMember(Order = 7)] public TicketStatus Status { get; set; }
        [DataMember(Order = 8)] public DateTime? CheckedInAt { get; set; }

        /// <summary>A refunded ticket no longer takes a seat or counts as revenue.</summary>
        public bool IsActive
        {
            get { return Status != TicketStatus.Refunded; }
        }
    }
}
