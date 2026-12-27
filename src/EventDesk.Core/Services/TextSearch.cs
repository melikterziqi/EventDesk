using System;
using System.Linq;

namespace EventDesk.Core.Services
{
    public static class TextSearch
    {
        /// <summary>True when every typed word occurs in at least one field, ignoring upper and lower case.</summary>
        public static bool Matches(string query, params string[] fields)
        {
            if (string.IsNullOrWhiteSpace(query)) return true;
            string[] words = query.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            return words.All(word => fields.Any(field =>
                field != null && field.IndexOf(word, StringComparison.CurrentCultureIgnoreCase) >= 0));
        }
    }
}
