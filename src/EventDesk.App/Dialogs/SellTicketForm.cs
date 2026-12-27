using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using EventDesk.App.Helpers;
using EventDesk.Core.Models;
using EventDesk.Core.Services;

namespace EventDesk.App.Dialogs
{
    public partial class SellTicketForm : Form
    {
        private readonly AppServices _services;

        public Ticket SoldTicket { get; private set; }

        /// <summary>False when there is no open event or no attendee, so a sale is impossible.</summary>
        public bool HasChoices
        {
            get { return cboEvent.Items.Count > 0 && cboAttendee.Items.Count > 0; }
        }

        public SellTicketForm(AppServices services)
        {
            InitializeComponent();
            _services = services;
            Theme.Apply(this);

            foreach (EventRow row in services.Events.Search(status: EventStatus.Upcoming).Where(r => r.Sold < r.Capacity))
                cboEvent.Items.Add(new Option<EventRow>(row.Name + " (" + (row.Capacity - row.Sold) + " left)", row));
            foreach (Attendee attendee in services.Attendees.GetAll())
                cboAttendee.Items.Add(new Option<Guid>(attendee.ToString(), attendee.Id));
            Display.FillEnum<TicketType>(cboType);

            if (cboEvent.Items.Count > 0) cboEvent.SelectedIndex = 0;
            // The attendee stays empty on purpose: a preselected name is easily sold to by mistake.
        }

        private void Selection_Changed(object sender, EventArgs e)
        {
            var row = Display.Value<EventRow>(cboEvent);
            if (row != null)
                txtPrice.Text = Display.Money(TicketPricing.GetPrice(row.BasePrice, Display.Value<TicketType>(cboType)));
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            Guid eventId = Display.Value<EventRow>(cboEvent).Id;
            Guid attendeeId = Display.Value<Guid>(cboAttendee);
            var type = Display.Value<TicketType>(cboType);
            await Ui.SaveFormAsync(this, errors, new Dictionary<string, Control>(),
                async () => SoldTicket = await _services.Tickets.SellAsync(eventId, attendeeId, type));
        }
    }
}
