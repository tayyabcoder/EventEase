using System;

namespace EventEase.Models
{
    public class RegistrationRecord
    {
        public int EventId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public DateTime RegistrationDate { get; set; }
    }
}
