using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using EventDesk.Core.Models;

namespace EventDesk.Core.Validation
{
    public static class EventValidator
    {
        public const int MaxCapacity = 100000;
        public const decimal MaxPrice = 1000000m;

        /// <param name="mustBeInFuture">True for new events; past events may still be corrected.</param>
        public static List<FieldError> Validate(EventItem item, DateTime now, bool mustBeInFuture)
        {
            var errors = new List<FieldError>();

            if (string.IsNullOrWhiteSpace(item.Name))
                errors.Add(new FieldError("Name", "Enter a name for the event."));
            else if (item.Name.Trim().Length > 100)
                errors.Add(new FieldError("Name", "The name can have at most 100 characters."));

            if (string.IsNullOrWhiteSpace(item.Venue))
                errors.Add(new FieldError("Venue", "Enter the venue."));

            if (item.Capacity < 1 || item.Capacity > MaxCapacity)
                errors.Add(new FieldError("Capacity", "Capacity must be between 1 and " + MaxCapacity + "."));

            if (item.BasePrice < 0 || item.BasePrice > MaxPrice)
                errors.Add(new FieldError("BasePrice", "The price must be between 0 and " + MaxPrice + "."));

            if (mustBeInFuture && item.StartsAt <= now)
                errors.Add(new FieldError("StartsAt", "Choose a date and time in the future."));

            return errors;
        }
    }

    public static class AttendeeValidator
    {
        private static readonly Regex EmailPattern = new Regex(@"^[^@\s]+@[^@\s.]+(\.[^@\s.]+)+$");
        private static readonly Regex PhonePattern = new Regex(@"^\+?[0-9 ()/-]+$");

        public static List<FieldError> Validate(Attendee attendee)
        {
            var errors = new List<FieldError>();

            if (string.IsNullOrWhiteSpace(attendee.FullName))
                errors.Add(new FieldError("FullName", "Enter the attendee's full name."));

            if (string.IsNullOrWhiteSpace(attendee.Email))
                errors.Add(new FieldError("Email", "Enter an email address."));
            else if (!EmailPattern.IsMatch(attendee.Email.Trim()))
                errors.Add(new FieldError("Email", "The email address is not valid. Example: name@example.com"));

            // The phone number is optional.
            if (!string.IsNullOrWhiteSpace(attendee.Phone))
            {
                int digits = attendee.Phone.Count(char.IsDigit);
                if (!PhonePattern.IsMatch(attendee.Phone.Trim()) || digits < 6 || digits > 15)
                    errors.Add(new FieldError("Phone", "The phone number must have 6 to 15 digits."));
            }

            return errors;
        }
    }
}
