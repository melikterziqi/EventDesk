namespace EventDesk.App.Dialogs
{
    partial class AttendeeEditForm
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
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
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
            this.tblFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblFields.Controls.Add(this.lblFullName, 0, 0);
            this.tblFields.Controls.Add(this.txtFullName, 1, 0);
            this.tblFields.Controls.Add(this.lblEmail, 0, 1);
            this.tblFields.Controls.Add(this.txtEmail, 1, 1);
            this.tblFields.Controls.Add(this.lblPhone, 0, 2);
            this.tblFields.Controls.Add(this.txtPhone, 1, 2);
            this.tblFields.ColumnCount = 2;
            this.tblFields.RowCount = 4;
            this.tblFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblFields.Padding = new System.Windows.Forms.Padding(24, 20, 8, 0);
            this.tblFields.Name = "tblFields";
            this.tblFields.TabIndex = 0;
            // 
            // lblFullName
            // 
            this.lblFullName.Text = "Full name";
            this.lblFullName.AutoSize = true;
            this.lblFullName.Margin = new System.Windows.Forms.Padding(0, 9, 12, 0);
            this.lblFullName.Name = "lblFullName";
            // 
            // txtFullName
            // 
            this.txtFullName.Size = new System.Drawing.Size(280, 25);
            this.txtFullName.MaxLength = 100;
            this.txtFullName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFullName.Margin = new System.Windows.Forms.Padding(0, 5, 24, 5);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.TabIndex = 1;
            // 
            // lblEmail
            // 
            this.lblEmail.Text = "Email";
            this.lblEmail.AutoSize = true;
            this.lblEmail.Margin = new System.Windows.Forms.Padding(0, 9, 12, 0);
            this.lblEmail.Name = "lblEmail";
            // 
            // txtEmail
            // 
            this.txtEmail.Size = new System.Drawing.Size(280, 25);
            this.txtEmail.MaxLength = 150;
            this.txtEmail.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtEmail.Margin = new System.Windows.Forms.Padding(0, 5, 24, 5);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.TabIndex = 2;
            // 
            // lblPhone
            // 
            this.lblPhone.Text = "Phone (optional)";
            this.lblPhone.AutoSize = true;
            this.lblPhone.Margin = new System.Windows.Forms.Padding(0, 9, 12, 0);
            this.lblPhone.Name = "lblPhone";
            // 
            // txtPhone
            // 
            this.txtPhone.Size = new System.Drawing.Size(280, 25);
            this.txtPhone.MaxLength = 30;
            this.txtPhone.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPhone.Margin = new System.Windows.Forms.Padding(0, 5, 24, 5);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.TabIndex = 3;
            // 
            // flowButtons
            // 
            this.flowButtons.Controls.Add(this.btnCancel);
            this.flowButtons.Controls.Add(this.btnSave);
            this.flowButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flowButtons.Size = new System.Drawing.Size(460, 62);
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
            this.btnSave.Text = "Save attendee";
            this.btnSave.Tag = "primary";
            this.btnSave.Size = new System.Drawing.Size(120, 34);
            this.btnSave.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Name = "btnSave";
            this.btnSave.TabIndex = 6;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // AttendeeEditForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(460, 216);
            this.Controls.Add(this.tblFields);
            this.Controls.Add(this.flowButtons);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Attendee";
            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancel;
            this.Name = "AttendeeEditForm";
            ((System.ComponentModel.ISupportInitialize)(this.errors)).EndInit();
            this.tblFields.ResumeLayout(false);
            this.flowButtons.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.ErrorProvider errors;
        private System.Windows.Forms.TableLayoutPanel tblFields;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.FlowLayoutPanel flowButtons;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSave;
    }
}
