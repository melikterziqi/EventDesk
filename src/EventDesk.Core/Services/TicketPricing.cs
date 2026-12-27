using System;
using EventDesk.Core.Models;

namespace EventDesk.Core.Services
{
    /// <summary>The one place that decides what each ticket type costs.</summary>
    public static class TicketPricing
    {
        public const string Currency = "MKD";

        public static decimal GetPrice(decimal basePrice, TicketType type)
        {
            decimal factor;
            switch (type)
            {
                case TicketType.Vip: factor = 1.5m; break;
                case TicketType.Student: factor = 0.7m; break;
                default: factor = 1m; break;
            }
            return Math.Round(basePrice * factor, 0, MidpointRounding.AwayFromZero);
        }
    }
}
