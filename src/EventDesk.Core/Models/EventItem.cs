using System;
using System.Runtime.Serialization;

namespace EventDesk.Core.Models
{
    [DataContract]
    public class EventItem : Entity
    {
        [DataMember(Order = 1)] public string Name { get; set; }
        [DataMember(Order = 2)] public EventCategory Category { get; set; }
        [DataMember(Order = 3)] public string Venue { get; set; }
        [DataMember(Order = 4)] public DateTime StartsAt { get; set; }
        [DataMember(Order = 5)] public int Capacity { get; set; }
        [DataMember(Order = 6)] public decimal BasePrice { get; set; }
        [DataMember(Order = 7)] public string Description { get; set; }
        [DataMember(Order = 8)] public bool IsCancelled { get; set; }

        public EventStatus GetStatus(DateTime now)
        {
            if (IsCancelled) return EventStatus.Cancelled;
            return StartsAt < now ? EventStatus.Past : EventStatus.Upcoming;
        }

        /// <summary>A separate copy, so a form can be cancelled without touching the stored record.</summary>
        public EventItem Copy()
        {
            return (EventItem)MemberwiseClone();
        }
    }
}
