using System.Runtime.Serialization;

namespace EventDesk.Core.Models
{
    [DataContract]
    public class Attendee : Entity
    {
        [DataMember(Order = 1)] public string FullName { get; set; }
        [DataMember(Order = 2)] public string Email { get; set; }
        [DataMember(Order = 3)] public string Phone { get; set; }

        public Attendee Copy()
        {
            return (Attendee)MemberwiseClone();
        }

        public override string ToString()
        {
            return FullName + " (" + Email + ")";
        }
    }
}
