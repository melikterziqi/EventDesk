using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace EventDesk.Core.Models
{
    /// <summary>The root object that is written to the JSON file.</summary>
    [DataContract]
    public class AppData
    {
        [DataMember(Order = 1)] public List<EventItem> Events { get; set; }
        [DataMember(Order = 2)] public List<Attendee> Attendees { get; set; }
        [DataMember(Order = 3)] public List<Ticket> Tickets { get; set; }

        public AppData()
        {
            Events = new List<EventItem>();
            Attendees = new List<Attendee>();
            Tickets = new List<Ticket>();
        }

        public bool IsEmpty
        {
            get { return Events.Count == 0 && Attendees.Count == 0 && Tickets.Count == 0; }
        }

        /// <summary>
        /// Repairs a file that was edited by hand: missing lists become empty and tickets
        /// that point to a missing event or attendee are removed. Returns how many were removed.
        /// </summary>
        public int Normalize()
        {
            Events = Events ?? new List<EventItem>();
            Attendees = Attendees ?? new List<Attendee>();
            Tickets = Tickets ?? new List<Ticket>();

            var eventIds = new HashSet<System.Guid>(Events.Select(e => e.Id));
            var attendeeIds = new HashSet<System.Guid>(Attendees.Select(a => a.Id));
            return Tickets.RemoveAll(t => !eventIds.Contains(t.EventId) || !attendeeIds.Contains(t.AttendeeId));
        }
    }
}
