using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using EventDesk.App.Helpers;
using EventDesk.Core.Models;

namespace EventDesk.App.Dialogs
{
    public partial class AttendeeEditForm : Form
    {
        private readonly Attendee _attendee;
        private readonly Func<Attendee, Task> _save;

        public AttendeeEditForm(Attendee attendee, string title, Func<Attendee, Task> save)
        {
            InitializeComponent();
            _attendee = attendee;
            _save = save;
            Text = title;
            Theme.Apply(this);

            txtFullName.Text = attendee.FullName;
            txtEmail.Text = attendee.Email;
            txtPhone.Text = attendee.Phone;
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            _attendee.FullName = txtFullName.Text;
            _attendee.Email = txtEmail.Text;
            _attendee.Phone = txtPhone.Text;

            var fields = new Dictionary<string, Control>
            {
                { "FullName", txtFullName }, { "Email", txtEmail }, { "Phone", txtPhone }
            };
            await Ui.SaveFormAsync(this, errors, fields, () => _save(_attendee));
        }
    }
}
