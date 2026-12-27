using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using EventDesk.App.Helpers;
using EventDesk.Core.Models;

namespace EventDesk.App.Dialogs
{
    /// <summary>Used for new and existing events; the caller decides what saving means.</summary>
    public partial class EventEditForm : Form
    {
        private readonly EventItem _item;
        private readonly Func<EventItem, Task> _save;

        public EventEditForm(EventItem item, string title, Func<EventItem, Task> save)
        {
            InitializeComponent();
            _item = item;
            _save = save;
            Text = title;
            Theme.Apply(this);

            Display.FillEnum<EventCategory>(cboCategory);
            Display.Select(cboCategory, item.Category);
            txtName.Text = item.Name;
            txtVenue.Text = item.Venue;
            dtpStartsAt.Value = item.StartsAt;
            numCapacity.Value = item.Capacity;
            numPrice.Value = item.BasePrice;
            txtDescription.Text = item.Description;
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            DateTime start = dtpStartsAt.Value;
            _item.Name = txtName.Text;
            _item.Category = Display.Value<EventCategory>(cboCategory);
            _item.Venue = txtVenue.Text;
            _item.StartsAt = new DateTime(start.Year, start.Month, start.Day, start.Hour, start.Minute, 0);
            _item.Capacity = (int)numCapacity.Value;
            _item.BasePrice = numPrice.Value;
            _item.Description = txtDescription.Text;

            var fields = new Dictionary<string, Control>
            {
                { "Name", txtName }, { "Venue", txtVenue }, { "StartsAt", dtpStartsAt },
                { "Capacity", numCapacity }, { "BasePrice", numPrice }
            };
            await Ui.SaveFormAsync(this, errors, fields, () => _save(_item));
        }
    }
}
