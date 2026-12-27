using System;
using System.Linq;
using EventDesk.Core.Models;

namespace EventDesk.Core.Services
{
    /// <summary>Invented records for trying out and presenting the application.</summary>
    public static class SampleData
    {
        public static AppData Create(DateTime now)
        {
            var data = new AppData();
            DateTime today = now.Date;

            AddEvent(data, "Autumn Jazz Night", EventCategory.Concert, "City Hall", today.AddDays(-45).AddHours(20), 24, 600);
            AddEvent(data, "Student Coding Marathon", EventCategory.Workshop, "Campus Lab 2", today.AddDays(-20).AddHours(9), 16, 200);
            AddEvent(data, "Charity Run", EventCategory.Sports, "City Park", today.AddDays(-6).AddHours(10), 30, 300);
            AddEvent(data, "Winter Tech Conference", EventCategory.Conference, "Expo Centre", today.AddDays(5).AddHours(10), 28, 1500);
            AddEvent(data, "Theatre Evening", EventCategory.Theatre, "Small Stage", today.AddDays(12).AddHours(19), 20, 500);
            AddEvent(data, "Photography Workshop", EventCategory.Workshop, "Studio 5", today.AddDays(19).AddHours(17), 8, 900);
            AddEvent(data, "Neighbourhood Food Fair", EventCategory.Community, "Main Square", today.AddDays(33).AddHours(12), 40, 100);

            string[] names =
            {
                "Ana Petrova", "Arben Hoxha", "Elif Demir", "Marko Iliev", "Sara Krasniqi", "Deniz Kaya",
                "Ivana Stojanova", "Blerim Aliu", "Zeynep Arslan", "Nikola Trajkov", "Lena Fischer", "David Novak",
                "Mira Kovač", "Emre Yıldız", "Teuta Berisha", "Filip Ristov", "Clara Moreau", "Jonas Weber",
                "Aylin Şahin", "Petar Dimov"
            };
            for (int i = 0; i < names.Length; i++)
            {
                data.Attendees.Add(new Attendee
                {
                    FullName = names[i],
                    Email = "guest" + (i + 1).ToString("00") + "@example.com",
                    Phone = "+389 70 000 " + (100 + i)
                });
            }

            var random = new Random(7); // A fixed seed gives the same data every time.
            int[] sales = { 18, 13, 20, 17, 9, 8, 5 };
            int number = 1;
            for (int e = 0; e < data.Events.Count; e++)
            {
                EventItem item = data.Events[e];
                foreach (Attendee attendee in data.Attendees.OrderBy(a => random.Next()).Take(sales[e]).ToList())
                {
                    var type = (TicketType)new[] { 0, 0, 0, 1, 2, 2 }[random.Next(6)];
                    DateTime soldAt = (item.StartsAt < now ? item.StartsAt : now).AddDays(-1 - random.Next(20)).AddMinutes(-random.Next(400));
                    var ticket = new Ticket
                    {
                        Code = "EVT-DEMO" + number.ToString("00"),
                        EventId = item.Id,
                        AttendeeId = attendee.Id,
                        Type = type,
                        PricePaid = TicketPricing.GetPrice(item.BasePrice, type),
                        PurchasedAt = soldAt,
                        Status = TicketStatus.Valid
                    };
                    number++;

                    int chance = random.Next(100);
                    if (item.StartsAt < now && chance < 80)
                    {
                        ticket.Status = TicketStatus.CheckedIn;
                        ticket.CheckedInAt = item.StartsAt.AddMinutes(-random.Next(5, 50));
                    }
                    else if (chance > 94) ticket.Status = TicketStatus.Refunded;
                    data.Tickets.Add(ticket);
                }
            }
            return data;
        }

        private static void AddEvent(AppData data, string name, EventCategory category, string venue, DateTime startsAt, int capacity, decimal price)
        {
            data.Events.Add(new EventItem
            {
                Name = name, Category = category, Venue = venue, StartsAt = startsAt,
                Capacity = capacity, BasePrice = price, Description = "Sample event"
            });
        }
    }
}
