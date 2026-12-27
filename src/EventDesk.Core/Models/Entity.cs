using System;
using System.Runtime.Serialization;

namespace EventDesk.Core.Models
{
    /// <summary>Base class for everything that is stored: gives each record a unique id.</summary>
    [DataContract]
    public abstract class Entity
    {
        [DataMember(Order = 0)]
        public Guid Id { get; set; }

        protected Entity()
        {
            Id = Guid.NewGuid();
        }
    }
}
