using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace EventDesk.App.Helpers
{
    /// <summary>A list that lets a DataGridView sort when the user clicks a column heading.</summary>
    public class SortableBindingList<T> : BindingList<T>
    {
        private PropertyDescriptor _sortProperty;
        private ListSortDirection _sortDirection;

        public SortableBindingList(IEnumerable<T> items) : base(items.ToList()) { }

        protected override bool SupportsSortingCore { get { return true; } }
        protected override bool IsSortedCore { get { return _sortProperty != null; } }
        protected override PropertyDescriptor SortPropertyCore { get { return _sortProperty; } }
        protected override ListSortDirection SortDirectionCore { get { return _sortDirection; } }

        protected override void ApplySortCore(PropertyDescriptor property, ListSortDirection direction)
        {
            _sortProperty = property;
            _sortDirection = direction;

            Func<T, object> key = item => property.GetValue(item);
            List<T> sorted = direction == ListSortDirection.Ascending
                ? Items.OrderBy(key).ToList()
                : Items.OrderByDescending(key).ToList();
            for (int i = 0; i < sorted.Count; i++) Items[i] = sorted[i];
            OnListChanged(new ListChangedEventArgs(ListChangedType.Reset, -1));
        }

        protected override void RemoveSortCore()
        {
            _sortProperty = null;
        }
    }
}
