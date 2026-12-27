using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;

namespace EventDesk.App.Helpers
{
    public static class GridHelper
    {
        /// <summary>Call once per table: uses the columns from the designer and shows readable names for enums.</summary>
        public static void Prepare(DataGridView grid)
        {
            grid.AutoGenerateColumns = false;
            grid.CellFormatting += (sender, e) =>
            {
                if (e.Value is Enum)
                {
                    e.Value = Display.Name((Enum)e.Value);
                    e.FormattingApplied = true;
                }
            };
        }

        /// <summary>Shows new rows but keeps the user's sorting and selected record.</summary>
        public static void Show<T>(DataGridView grid, IEnumerable<T> rows, Func<T, object> key) where T : class
        {
            T selected = Selected<T>(grid);
            object selectedKey = selected == null ? null : key(selected);
            DataGridViewColumn sortColumn = grid.SortedColumn;
            ListSortDirection direction = grid.SortOrder == SortOrder.Descending
                ? ListSortDirection.Descending : ListSortDirection.Ascending;

            grid.DataSource = new SortableBindingList<T>(rows);
            if (sortColumn != null) grid.Sort(sortColumn, direction);

            if (selectedKey != null) Select<T>(grid, item => selectedKey.Equals(key(item)));
        }

        /// <summary>Selects the first row that matches, if there is one.</summary>
        public static void Select<T>(DataGridView grid, Func<T, bool> matches) where T : class
        {
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (!matches((T)row.DataBoundItem)) continue;
                grid.CurrentCell = row.Cells[0];
                return;
            }
        }

        public static T Selected<T>(DataGridView grid) where T : class
        {
            return grid.CurrentRow == null ? null : grid.CurrentRow.DataBoundItem as T;
        }
    }
}
