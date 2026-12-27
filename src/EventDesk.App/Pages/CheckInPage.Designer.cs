namespace EventDesk.App.Pages
{
    partial class CheckInPage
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
            this.lblPrompt = new System.Windows.Forms.Label();
            this.flowCode = new System.Windows.Forms.FlowLayoutPanel();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.btnCheckIn = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.lblRecent = new System.Windows.Forms.Label();
            this.gridRecent = new System.Windows.Forms.DataGridView();
            this.colCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAttendee = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEvent = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCheckedInAt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.flowActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnUndo = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gridRecent)).BeginInit();
            this.flowCode.SuspendLayout();
            this.flowActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblPrompt
            // 
            this.lblPrompt.Text = "Ticket code";
            this.lblPrompt.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPrompt.Tag = "heading";
            this.lblPrompt.AutoSize = true;
            this.lblPrompt.Padding = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.lblPrompt.Name = "lblPrompt";
            // 
            // flowCode
            // 
            this.flowCode.Controls.Add(this.txtCode);
            this.flowCode.Controls.Add(this.btnCheckIn);
            this.flowCode.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowCode.Size = new System.Drawing.Size(900, 50);
            this.flowCode.WrapContents = false;
            this.flowCode.Name = "flowCode";
            this.flowCode.TabIndex = 0;
            // 
            // txtCode
            // 
            this.txtCode.Size = new System.Drawing.Size(320, 36);
            this.txtCode.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.txtCode.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.txtCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCode.MaxLength = 20;
            this.txtCode.Name = "txtCode";
            this.txtCode.TabIndex = 1;
            this.txtCode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCode_KeyDown);
            // 
            // btnCheckIn
            // 
            this.btnCheckIn.Text = "Check in";
            this.btnCheckIn.Tag = "primary";
            this.btnCheckIn.Size = new System.Drawing.Size(120, 34);
            this.btnCheckIn.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnCheckIn.UseVisualStyleBackColor = false;
            this.btnCheckIn.Name = "btnCheckIn";
            this.btnCheckIn.TabIndex = 2;
            this.btnCheckIn.Click += new System.EventHandler(this.btnCheckIn_Click);
            // 
            // lblResult
            // 
            this.lblResult.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblResult.Size = new System.Drawing.Size(900, 72);
            this.lblResult.Text = "Type a code and press Enter.";
            this.lblResult.Tag = "card";
            this.lblResult.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblResult.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblResult.Padding = new System.Windows.Forms.Padding(16, 0, 16, 0);
            this.lblResult.Name = "lblResult";
            // 
            // lblRecent
            // 
            this.lblRecent.Text = "Latest check-ins";
            this.lblRecent.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRecent.Tag = "heading";
            this.lblRecent.AutoSize = true;
            this.lblRecent.Padding = new System.Windows.Forms.Padding(0, 20, 0, 8);
            this.lblRecent.Name = "lblRecent";
            // 
            // gridRecent
            // 
            this.gridRecent.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCode,
            this.colAttendee,
            this.colEvent,
            this.colType,
            this.colCheckedInAt});
            this.gridRecent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridRecent.AllowUserToAddRows = false;
            this.gridRecent.AllowUserToDeleteRows = false;
            this.gridRecent.AllowUserToResizeRows = false;
            this.gridRecent.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridRecent.ColumnHeadersHeight = 36;
            this.gridRecent.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridRecent.MultiSelect = false;
            this.gridRecent.ReadOnly = true;
            this.gridRecent.RowHeadersVisible = false;
            this.gridRecent.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridRecent.Name = "gridRecent";
            this.gridRecent.TabIndex = 3;
            // 
            // colCode
            // 
            this.colCode.DataPropertyName = "Code";
            this.colCode.FillWeight = 80F;
            this.colCode.HeaderText = "Code";
            this.colCode.Name = "colCode";
            this.colCode.ReadOnly = true;
            // 
            // colAttendee
            // 
            this.colAttendee.DataPropertyName = "AttendeeName";
            this.colAttendee.FillWeight = 120F;
            this.colAttendee.HeaderText = "Attendee";
            this.colAttendee.Name = "colAttendee";
            this.colAttendee.ReadOnly = true;
            // 
            // colEvent
            // 
            this.colEvent.DataPropertyName = "EventName";
            this.colEvent.FillWeight = 150F;
            this.colEvent.HeaderText = "Event";
            this.colEvent.Name = "colEvent";
            this.colEvent.ReadOnly = true;
            // 
            // colType
            // 
            this.colType.DataPropertyName = "Type";
            this.colType.FillWeight = 60F;
            this.colType.HeaderText = "Type";
            this.colType.Name = "colType";
            this.colType.ReadOnly = true;
            // 
            // colCheckedInAt
            // 
            this.colCheckedInAt.DataPropertyName = "CheckedInAt";
            this.colCheckedInAt.DefaultCellStyle.Format = "g";
            this.colCheckedInAt.FillWeight = 105F;
            this.colCheckedInAt.HeaderText = "Checked in";
            this.colCheckedInAt.Name = "colCheckedInAt";
            this.colCheckedInAt.ReadOnly = true;
            // 
            // flowActions
            // 
            this.flowActions.Controls.Add(this.btnUndo);
            this.flowActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flowActions.Size = new System.Drawing.Size(900, 50);
            this.flowActions.WrapContents = false;
            this.flowActions.Padding = new System.Windows.Forms.Padding(0, 14, 0, 0);
            this.flowActions.Name = "flowActions";
            this.flowActions.TabIndex = 4;
            // 
            // btnUndo
            // 
            this.btnUndo.Text = "Undo check-in";
            this.btnUndo.Tag = "secondary";
            this.btnUndo.Size = new System.Drawing.Size(126, 34);
            this.btnUndo.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnUndo.UseVisualStyleBackColor = false;
            this.btnUndo.Name = "btnUndo";
            this.btnUndo.TabIndex = 5;
            this.btnUndo.Click += new System.EventHandler(this.btnUndo_Click);
            // 
            // CheckInPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Size = new System.Drawing.Size(960, 620);
            this.Controls.Add(this.gridRecent);
            this.Controls.Add(this.flowActions);
            this.Controls.Add(this.lblRecent);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.flowCode);
            this.Controls.Add(this.lblPrompt);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Padding = new System.Windows.Forms.Padding(24, 16, 24, 16);
            this.Name = "CheckInPage";
            ((System.ComponentModel.ISupportInitialize)(this.gridRecent)).EndInit();
            this.flowCode.ResumeLayout(false);
            this.flowActions.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblPrompt;
        private System.Windows.Forms.FlowLayoutPanel flowCode;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.Button btnCheckIn;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label lblRecent;
        private System.Windows.Forms.DataGridView gridRecent;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAttendee;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEvent;
        private System.Windows.Forms.DataGridViewTextBoxColumn colType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCheckedInAt;
        private System.Windows.Forms.FlowLayoutPanel flowActions;
        private System.Windows.Forms.Button btnUndo;
    }
}
