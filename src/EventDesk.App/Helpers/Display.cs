using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using EventDesk.Core.Models;
using EventDesk.Core.Services;

namespace EventDesk.App.Helpers
{
    /// <summary>One entry of a drop-down list: the text shown and the value behind it.</summary>
    public class Option<T>
    {
        public string Text { get; private set; }
        public T Value { get; private set; }

        public Option(string text, T value)
        {
            Text = text;
            Value = value;
        }

        public override string ToString() { return Text; }
    }

    /// <summary>How values are written on screen.</summary>
    public static class Display
    {
        public static string Name(Enum value)
        {
            if (value.Equals(TicketType.Vip)) return "VIP";
            if (value.Equals(TicketStatus.CheckedIn)) return "Checked in";
            return value.ToString();
        }

        public static string Money(decimal amount)
        {
            return amount.ToString("N0") + " " + TicketPricing.Currency;
        }

        public static string Count(int number, string singular)
        {
            return number + " " + singular + (number == 1 ? "" : "s");
        }

        /// <summary>Fills a filter list with "All" followed by every value of an enum.</summary>
        public static void FillFilter<T>(ComboBox box) where T : struct
        {
            box.Items.Add(new Option<T?>("All", null));
            foreach (T value in Enum.GetValues(typeof(T)))
                box.Items.Add(new Option<T?>(Name((Enum)(object)value), value));
            box.SelectedIndex = 0;
        }

        public static void FillEnum<T>(ComboBox box) where T : struct
        {
            foreach (T value in Enum.GetValues(typeof(T)))
                box.Items.Add(new Option<T>(Name((Enum)(object)value), value));
            box.SelectedIndex = 0;
        }

        /// <summary>The chosen value, or the type's default when nothing is chosen.</summary>
        public static T Value<T>(ComboBox box)
        {
            var option = box.SelectedItem as Option<T>;
            return option == null ? default(T) : option.Value;
        }

        public static void Select<T>(ComboBox box, T value)
        {
            Option<T> match = box.Items.OfType<Option<T>>().FirstOrDefault(o => EqualityComparer<T>.Default.Equals(o.Value, value));
            if (match != null) box.SelectedItem = match;
        }
    }
}
