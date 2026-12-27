namespace EventDesk.App.Dialogs
{
    partial class SellTicketForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.errors = new System.Windows.Forms.ErrorProvider(this.components);
            this.tblFields = new System.Windows.Forms.TableLayoutPanel();
            this.lblEvent = new System.Windows.Forms.Label();
            this.cboEvent = new System.Windows.Forms.ComboBox();
            this.lblAttendee = new System.Windows.Forms.Label();
            this.cboAttendee = new System.Windows.Forms.ComboBox();
            this.lblType = new System.Windows.Forms.Label();
            this.cboType = new System.Windows.Forms.ComboBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.txtPrice = new System.Windows.Forms.Label();
            this.flowButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.errors)).BeginInit();
            this.tblFields.SuspendLayout();
            this.flowButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // errors
            // 
            this.errors.ContainerControl = this;
            this.errors.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            // 
            // tblFields
            // 
            this.tblFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 136F));
            this.tblFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblFields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblFields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblFields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblFields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblFields.Controls.Add(this.lblEvent, 0, 0);
            this.tblFields.Controls.Add(this.cboEvent, 1, 0);
            this.tblFields.Controls.Add(this.lblAttendee, 0, 1);
            this.tblFields.Controls.Add(this.cboAttendee, 1, 1);
            this.tblFields.Controls.Add(this.lblType, 0, 2);
            this.tblFields.Controls.Add(this.cboType, 1, 2);
            this.tblFields.Controls.Add(this.lblPrice, 0, 3);
            this.tblFields.Controls.Add(this.txtPrice, 1, 3);
            this.tblFields.ColumnCount = 2;
            this.tblFields.RowCount = 5;
            this.tblFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblFields.Padding = new System.Windows.Forms.Padding(24, 20, 8, 0);
            this.tblFields.Name = "tblFields";
            this.tblFields.TabIndex = 0;
            // 
            // lblEvent
            // 
            this.lblEvent.Text = "Event";
            this.lblEvent.AutoSize = true;
            this.lblEvent.Margin = new System.Windows.Forms.Padding(0, 9, 12, 0);
            this.lblEvent.Name = "lblEvent";
            // 
            // cboEvent
            // 
            this.cboEvent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEvent.FormattingEnabled = true;
            this.cboEvent.Size = new System.Drawing.Size(280, 25);
            this.cboEvent.Margin = new System.Windows.Forms.Padding(0, 5, 24, 5);
            this.cboEvent.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboEvent.Name = "cboEvent";
            this.cboEvent.TabIndex = 1;
            this.cboEvent.SelectedIndexChanged += new System.EventHandler(this.Selection_Changed);
            // 
            // lblAttendee
            // 
            this.lblAttendee.Text = "Attendee";
            this.lblAttendee.AutoSize = true;
            this.lblAttendee.Margin = new System.Windows.Forms.Padding(0, 9, 12, 0);
            this.lblAttendee.Name = "lblAttendee";
            // 
            // cboAttendee
            // 
            this.cboAttendee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAttendee.FormattingEnabled = true;
            this.cboAttendee.Size = new System.Drawing.Size(280, 25);
            this.cboAttendee.Margin = new System.Windows.Forms.Padding(0, 5, 24, 5);
            this.cboAttendee.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboAttendee.Name = "cboAttendee";
            this.cboAttendee.TabIndex = 2;
            // 
            // lblType
            // 
            this.lblType.Text = "Ticket type";
            this.lblType.AutoSize = true;
            this.lblType.Margin = new System.Windows.Forms.Padding(0, 9, 12, 0);
            this.lblType.Name = "lblType";
            // 
            // cboType
            // 
            this.cboType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboType.FormattingEnabled = true;
            this.cboType.Size = new System.Drawing.Size(280, 25);
            this.cboType.Margin = new System.Windows.Forms.Padding(0, 5, 24, 5);
            this.cboType.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboType.Name = "cboType";
            this.cboType.TabIndex = 3;
            this.cboType.SelectedIndexChanged += new System.EventHandler(this.Selection_Changed);
            // 
            // lblPrice
            // 
            this.lblPrice.Text = "Price";
            this.lblPrice.AutoSize = true;
            this.lblPrice.Margin = new System.Windows.Forms.Padding(0, 9, 12, 0);
            this.lblPrice.Name = "lblPrice";
            // 
            // txtPrice
            // 
            this.txtPrice.AutoSize = true;
            this.txtPrice.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.txtPrice.Text = "-";
            this.txtPrice.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.txtPrice.Margin = new System.Windows.Forms.Padding(0, 5, 24, 5);
            this.txtPrice.Name = "txtPrice";
            // 
            // flowButtons
            // 
            this.flowButtons.Controls.Add(this.btnCancel);
            this.flowButtons.Controls.Add(this.btnSave);
            this.flowButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flowButtons.Size = new System.Drawing.Size(500, 62);
            this.flowButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flowButtons.Padding = new System.Windows.Forms.Padding(24, 12, 24, 12);
            this.flowButtons.Name = "flowButtons";
            this.flowButtons.TabIndex = 4;
            // 
            // btnCancel
            // 
            this.btnCancel.Text = "Cancel";
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Size = new System.Drawing.Size(100, 34);
            this.btnCancel.Tag = "secondary";
            this.btnCancel.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.TabIndex = 5;
            // 
            // btnSave
            // 
            this.btnSave.Text = "Sell ticket";
            this.btnSave.Tag = "primary";
            this.btnSave.Size = new System.Drawing.Size(120, 34);
            this.btnSave.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Name = "btnSave";
            this.btnSave.TabIndex = 6;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // SellTicketForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(500, 262);
            this.Controls.Add(this.tblFields);
            this.Controls.Add(this.flowButtons);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Sell ticket";
            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancel;
            this.Name = "SellTicketForm";
            ((System.ComponentModel.ISupportInitialize)(this.errors)).EndInit();
            this.tblFields.ResumeLayout(false);
            this.flowButtons.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.ErrorProvider errors;
        private System.Windows.Forms.TableLayoutPanel tblFields;
        private System.Windows.Forms.Label lblEvent;
        private System.Windows.Forms.ComboBox cboEvent;
        private System.Windows.Forms.Label lblAttendee;
        private System.Windows.Forms.ComboBox cboAttendee;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.ComboBox cboType;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label txtPrice;
        private System.Windows.Forms.FlowLayoutPanel flowButtons;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSave;
    }
}
