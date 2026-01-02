using System;
using System.Collections.Generic;
using System.Linq;
using EventEase.Models;

namespace EventEase.Services
{
    public class RegistrationStateService
    {
        private List<RegistrationRecord> _registrations = new List<RegistrationRecord>();

        public event Action OnChange;

        public void RegisterUser(int eventId, string name, string email)
        {
            if (!_registrations.Any(r => r.EventId == eventId && r.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
            {
                _registrations.Add(new RegistrationRecord
                {
                    EventId = eventId,
                    FullName = name,
                    Email = email,
                    RegistrationDate = DateTime.Now
                });
                NotifyStateChanged();
            }
        }

        public bool IsRegistered(int eventId, string email)
        {
            if (string.IsNullOrEmpty(email)) return false;
            return _registrations.Any(r => r.EventId == eventId && r.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        }

        public int GetAttendanceCount(int eventId)
        {
            return _registrations.Count(r => r.EventId == eventId);
        }

        public List<RegistrationRecord> GetRegistrationsForEvent(int eventId)
        {
            return _registrations.Where(r => r.EventId == eventId).ToList();
        }

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}
