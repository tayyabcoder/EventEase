using System;
using System.Collections.Generic;

namespace EventEase.Models
{
    public static class MockData
    {
        public static List<Event> Events = GenerateMockEvents();

        private static List<Event> GenerateMockEvents()
        {
            var list = new List<Event>
            {
                new Event { Id = 1, Name = "Tech Conference 2026", Date = new DateTime(2026, 5, 15), Location = "San Francisco, CA" },
                new Event { Id = 2, Name = "Music Festival", Date = new DateTime(2026, 6, 20), Location = "Austin, TX" },
                new Event { Id = 3, Name = "Art Exhibition", Date = new DateTime(2026, 7, 10), Location = "New York, NY" },
                new Event { Id = 4, Name = "Food & Wine Expo", Date = new DateTime(2026, 8, 5), Location = "Chicago, IL" },
                new Event { Id = 5, Name = "Startup Pitch Night", Date = new DateTime(2026, 9, 12), Location = "Seattle, WA" }
            };

            // Generate 500 more events for performance testing
            for (int i = 6; i <= 505; i++)
            {
                list.Add(new Event
                {
                    Id = i,
                    Name = $"Performance Event #{i}",
                    Date = DateTime.Now.AddDays(i % 100),
                    Location = $"Testing Ground {i % 10}"
                });
            }

            return list;
        }
    }
}
