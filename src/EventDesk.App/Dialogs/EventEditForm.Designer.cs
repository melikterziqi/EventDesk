namespace EventDesk.App.Dialogs
{
    partial class EventEditForm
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
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cboCategory = new System.Windows.Forms.ComboBox();
            this.lblVenue = new System.Windows.Forms.Label();
            this.txtVenue = new System.Windows.Forms.TextBox();
            this.lblStartsAt = new System.Windows.Forms.Label();
            this.dtpStartsAt = new System.Windows.Forms.DateTimePicker();
            this.lblCapacity = new System.Windows.Forms.Label();
            this.numCapacity = new System.Windows.Forms.NumericUpDown();
            this.lblPrice = new System.Windows.Forms.Label();
            this.numPrice = new System.Windows.Forms.NumericUpDown();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.flowButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numCapacity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).BeginInit();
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
            this.tblFields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblFields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblFields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblFields.Controls.Add(this.lblName, 0, 0);
            this.tblFields.Controls.Add(this.txtName, 1, 0);
            this.tblFields.Controls.Add(this.lblCategory, 0, 1);
            this.tblFields.Controls.Add(this.cboCategory, 1, 1);
            this.tblFields.Controls.Add(this.lblVenue, 0, 2);
            this.tblFields.Controls.Add(this.txtVenue, 1, 2);
            this.tblFields.Controls.Add(this.lblStartsAt, 0, 3);
            this.tblFields.Controls.Add(this.dtpStartsAt, 1, 3);
            this.tblFields.Controls.Add(this.lblCapacity, 0, 4);
            this.tblFields.Controls.Add(this.numCapacity, 1, 4);
            this.tblFields.Controls.Add(this.lblPrice, 0, 5);
            this.tblFields.Controls.Add(this.numPrice, 1, 5);
            this.tblFields.Controls.Add(this.lblDescription, 0, 6);
            this.tblFields.Controls.Add(this.txtDescription, 1, 6);
            this.tblFields.ColumnCount = 2;
            this.tblFields.RowCount = 8;
            this.tblFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblFields.Padding = new System.Windows.Forms.Padding(24, 20, 8, 0);
            this.tblFields.Name = "tblFields";
            this.tblFields.TabIndex = 0;
            // 
            // lblName
            // 
            this.lblName.Text = "Name";
            this.lblName.AutoSize = true;
            this.lblName.Margin = new System.Windows.Forms.Padding(0, 9, 12, 0);
            this.lblName.Name = "lblName";
            // 
            // txtName
            // 
            this.txtName.Size = new System.Drawing.Size(280, 25);
            this.txtName.MaxLength = 100;
            this.txtName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtName.Margin = new System.Windows.Forms.Padding(0, 5, 24, 5);
            this.txtName.Name = "txtName";
            this.txtName.TabIndex = 1;
            // 
            // lblCategory
            // 
            this.lblCategory.Text = "Category";
            this.lblCategory.AutoSize = true;
            this.lblCategory.Margin = new System.Windows.Forms.Padding(0, 9, 12, 0);
            this.lblCategory.Name = "lblCategory";
            // 
            // cboCategory
            // 
            this.cboCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCategory.FormattingEnabled = true;
            this.cboCategory.Size = new System.Drawing.Size(280, 25);
            this.cboCategory.Margin = new System.Windows.Forms.Padding(0, 5, 24, 5);
            this.cboCategory.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboCategory.Name = "cboCategory";
            this.cboCategory.TabIndex = 2;
            // 
            // lblVenue
            // 
            this.lblVenue.Text = "Venue";
            this.lblVenue.AutoSize = true;
            this.lblVenue.Margin = new System.Windows.Forms.Padding(0, 9, 12, 0);
            this.lblVenue.Name = "lblVenue";
            // 
            // txtVenue
            // 
            this.txtVenue.Size = new System.Drawing.Size(280, 25);
            this.txtVenue.MaxLength = 100;
            this.txtVenue.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtVenue.Margin = new System.Windows.Forms.Padding(0, 5, 24, 5);
            this.txtVenue.Name = "txtVenue";
            this.txtVenue.TabIndex = 3;
            // 
            // lblStartsAt
            // 
            this.lblStartsAt.Text = "Starts";
            this.lblStartsAt.AutoSize = true;
            this.lblStartsAt.Margin = new System.Windows.Forms.Padding(0, 9, 12, 0);
            this.lblStartsAt.Name = "lblStartsAt";
            // 
            // dtpStartsAt
            // 
            this.dtpStartsAt.CustomFormat = "dd MMMM yyyy   HH:mm";
            this.dtpStartsAt.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpStartsAt.Size = new System.Drawing.Size(280, 25);
            this.dtpStartsAt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpStartsAt.Margin = new System.Windows.Forms.Padding(0, 5, 24, 5);
            this.dtpStartsAt.Name = "dtpStartsAt";
            this.dtpStartsAt.TabIndex = 4;
            // 
            // lblCapacity
            // 
            this.lblCapacity.Text = "Seats";
            this.lblCapacity.AutoSize = true;
            this.lblCapacity.Margin = new System.Windows.Forms.Padding(0, 9, 12, 0);
            this.lblCapacity.Name = "lblCapacity";
            // 
            // numCapacity
            // 
            this.numCapacity.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numCapacity.ThousandsSeparator = true;
            this.numCapacity.Size = new System.Drawing.Size(280, 25);
            this.numCapacity.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.numCapacity.Margin = new System.Windows.Forms.Padding(0, 5, 24, 5);
            this.numCapacity.Name = "numCapacity";
            this.numCapacity.TabIndex = 5;
            // 
            // lblPrice
            // 
            this.lblPrice.Text = "Base price (MKD)";
            this.lblPrice.AutoSize = true;
            this.lblPrice.Margin = new System.Windows.Forms.Padding(0, 9, 12, 0);
            this.lblPrice.Name = "lblPrice";
            // 
            // numPrice
            // 
            this.numPrice.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numPrice.ThousandsSeparator = true;
            this.numPrice.Size = new System.Drawing.Size(280, 25);
            this.numPrice.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.numPrice.Margin = new System.Windows.Forms.Padding(0, 5, 24, 5);
            this.numPrice.Name = "numPrice";
            this.numPrice.TabIndex = 6;
            // 
            // lblDescription
            // 
            this.lblDescription.Text = "Description";
            this.lblDescription.AutoSize = true;
            this.lblDescription.Margin = new System.Windows.Forms.Padding(0, 9, 12, 0);
            this.lblDescription.Name = "lblDescription";
            // 
            // txtDescription
            // 
            this.txtDescription.Size = new System.Drawing.Size(280, 80);
            this.txtDescription.Multiline = true;
            this.txtDescription.MaxLength = 1000;
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescription.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDescription.Margin = new System.Windows.Forms.Padding(0, 5, 24, 5);
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.TabIndex = 7;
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
            this.flowButtons.TabIndex = 8;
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
            this.btnCancel.TabIndex = 9;
            // 
            // btnSave
            // 
            this.btnSave.Text = "Save event";
            this.btnSave.Tag = "primary";
            this.btnSave.Size = new System.Drawing.Size(120, 34);
            this.btnSave.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Name = "btnSave";
            this.btnSave.TabIndex = 10;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // EventEditForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(500, 404);
            this.Controls.Add(this.tblFields);
            this.Controls.Add(this.flowButtons);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Event";
            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancel;
            this.Name = "EventEditForm";
            ((System.ComponentModel.ISupportInitialize)(this.numCapacity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errors)).EndInit();
            this.tblFields.ResumeLayout(false);
            this.flowButtons.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.ErrorProvider errors;
        private System.Windows.Forms.TableLayoutPanel tblFields;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cboCategory;
        private System.Windows.Forms.Label lblVenue;
        private System.Windows.Forms.TextBox txtVenue;
        private System.Windows.Forms.Label lblStartsAt;
        private System.Windows.Forms.DateTimePicker dtpStartsAt;
        private System.Windows.Forms.Label lblCapacity;
        private System.Windows.Forms.NumericUpDown numCapacity;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.NumericUpDown numPrice;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.FlowLayoutPanel flowButtons;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSave;
    }
}
