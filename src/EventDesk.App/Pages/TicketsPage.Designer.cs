namespace EventDesk.App.Pages
{
    partial class TicketsPage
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
            this.flowFilters = new System.Windows.Forms.FlowLayoutPanel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblEvent = new System.Windows.Forms.Label();
            this.cboEvent = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.gridTickets = new System.Windows.Forms.DataGridView();
            this.colCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEvent = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAttendee = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPurchasedAt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblCount = new System.Windows.Forms.Label();
            this.flowActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSell = new System.Windows.Forms.Button();
            this.btnRefund = new System.Windows.Forms.Button();
            this.btnCopyCode = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gridTickets)).BeginInit();
            this.flowFilters.SuspendLayout();
            this.flowActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // flowFilters
            // 
            this.flowFilters.Controls.Add(this.lblSearch);
            this.flowFilters.Controls.Add(this.txtSearch);
            this.flowFilters.Controls.Add(this.lblEvent);
            this.flowFilters.Controls.Add(this.cboEvent);
            this.flowFilters.Controls.Add(this.lblStatus);
            this.flowFilters.Controls.Add(this.cboStatus);
            this.flowFilters.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowFilters.Size = new System.Drawing.Size(900, 48);
            this.flowFilters.WrapContents = false;
            this.flowFilters.Name = "flowFilters";
            this.flowFilters.TabIndex = 0;
            // 
            // lblSearch
            // 
            this.lblSearch.Text = "Search";
            this.lblSearch.AutoSize = true;
            this.lblSearch.Margin = new System.Windows.Forms.Padding(0, 8, 6, 0);
            this.lblSearch.Name = "lblSearch";
            // 
            // txtSearch
            // 
            this.txtSearch.Size = new System.Drawing.Size(220, 25);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(0, 5, 16, 0);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.TabIndex = 1;
            this.txtSearch.TextChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // lblEvent
            // 
            this.lblEvent.Text = "Event";
            this.lblEvent.AutoSize = true;
            this.lblEvent.Margin = new System.Windows.Forms.Padding(0, 8, 6, 0);
            this.lblEvent.Name = "lblEvent";
            // 
            // cboEvent
            // 
            this.cboEvent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEvent.FormattingEnabled = true;
            this.cboEvent.Size = new System.Drawing.Size(220, 25);
            this.cboEvent.Margin = new System.Windows.Forms.Padding(0, 5, 16, 0);
            this.cboEvent.Name = "cboEvent";
            this.cboEvent.TabIndex = 2;
            this.cboEvent.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // lblStatus
            // 
            this.lblStatus.Text = "Status";
            this.lblStatus.AutoSize = true;
            this.lblStatus.Margin = new System.Windows.Forms.Padding(0, 8, 6, 0);
            this.lblStatus.Name = "lblStatus";
            // 
            // cboStatus
            // 
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.FormattingEnabled = true;
            this.cboStatus.Size = new System.Drawing.Size(120, 25);
            this.cboStatus.Margin = new System.Windows.Forms.Padding(0, 5, 16, 0);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.TabIndex = 3;
            this.cboStatus.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // gridTickets
            // 
            this.gridTickets.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCode,
            this.colEvent,
            this.colAttendee,
            this.colType,
            this.colPrice,
            this.colPurchasedAt,
            this.colStatus});
            this.gridTickets.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridTickets.AllowUserToAddRows = false;
            this.gridTickets.AllowUserToDeleteRows = false;
            this.gridTickets.AllowUserToResizeRows = false;
            this.gridTickets.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridTickets.ColumnHeadersHeight = 36;
            this.gridTickets.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridTickets.MultiSelect = false;
            this.gridTickets.ReadOnly = true;
            this.gridTickets.RowHeadersVisible = false;
            this.gridTickets.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridTickets.Name = "gridTickets";
            this.gridTickets.TabIndex = 4;
            // 
            // colCode
            // 
            this.colCode.DataPropertyName = "Code";
            this.colCode.FillWeight = 85F;
            this.colCode.HeaderText = "Code";
            this.colCode.Name = "colCode";
            this.colCode.ReadOnly = true;
            // 
            // colEvent
            // 
            this.colEvent.DataPropertyName = "EventName";
            this.colEvent.FillWeight = 150F;
            this.colEvent.HeaderText = "Event";
            this.colEvent.Name = "colEvent";
            this.colEvent.ReadOnly = true;
            // 
            // colAttendee
            // 
            this.colAttendee.DataPropertyName = "AttendeeName";
            this.colAttendee.FillWeight = 110F;
            this.colAttendee.HeaderText = "Attendee";
            this.colAttendee.Name = "colAttendee";
            this.colAttendee.ReadOnly = true;
            // 
            // colType
            // 
            this.colType.DataPropertyName = "Type";
            this.colType.FillWeight = 60F;
            this.colType.HeaderText = "Type";
            this.colType.Name = "colType";
            this.colType.ReadOnly = true;
            // 
            // colPrice
            // 
            this.colPrice.DataPropertyName = "PricePaid";
            this.colPrice.DefaultCellStyle.Format = "N0";
            this.colPrice.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colPrice.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colPrice.FillWeight = 68F;
            this.colPrice.HeaderText = "Paid (MKD)";
            this.colPrice.Name = "colPrice";
            this.colPrice.ReadOnly = true;
            // 
            // colPurchasedAt
            // 
            this.colPurchasedAt.DataPropertyName = "PurchasedAt";
            this.colPurchasedAt.DefaultCellStyle.Format = "g";
            this.colPurchasedAt.FillWeight = 105F;
            this.colPurchasedAt.HeaderText = "Sold on";
            this.colPurchasedAt.Name = "colPurchasedAt";
            this.colPurchasedAt.ReadOnly = true;
            // 
            // colStatus
            // 
            this.colStatus.DataPropertyName = "Status";
            this.colStatus.FillWeight = 75F;
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            // 
            // lblCount
            // 
            this.lblCount.Text = "";
            this.lblCount.AutoSize = true;
            this.lblCount.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblCount.Tag = "muted";
            this.lblCount.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.lblCount.Margin = new System.Windows.Forms.Padding(0, 8, 6, 0);
            this.lblCount.Name = "lblCount";
            // 
            // flowActions
            // 
            this.flowActions.Controls.Add(this.btnSell);
            this.flowActions.Controls.Add(this.btnRefund);
            this.flowActions.Controls.Add(this.btnCopyCode);
            this.flowActions.Controls.Add(this.btnExport);
            this.flowActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flowActions.Size = new System.Drawing.Size(900, 50);
            this.flowActions.WrapContents = false;
            this.flowActions.Padding = new System.Windows.Forms.Padding(0, 14, 0, 0);
            this.flowActions.Name = "flowActions";
            this.flowActions.TabIndex = 5;
            // 
            // btnSell
            // 
            this.btnSell.Text = "Sell ticket";
            this.btnSell.Tag = "primary";
            this.btnSell.Size = new System.Drawing.Size(110, 34);
            this.btnSell.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnSell.UseVisualStyleBackColor = false;
            this.btnSell.Name = "btnSell";
            this.btnSell.TabIndex = 6;
            this.btnSell.Click += new System.EventHandler(this.btnSell_Click);
            // 
            // btnRefund
            // 
            this.btnRefund.Text = "Refund";
            this.btnRefund.Tag = "danger";
            this.btnRefund.Size = new System.Drawing.Size(110, 34);
            this.btnRefund.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnRefund.UseVisualStyleBackColor = false;
            this.btnRefund.Name = "btnRefund";
            this.btnRefund.TabIndex = 7;
            this.btnRefund.Click += new System.EventHandler(this.btnRefund_Click);
            // 
            // btnCopyCode
            // 
            this.btnCopyCode.Text = "Copy code";
            this.btnCopyCode.Tag = "secondary";
            this.btnCopyCode.Size = new System.Drawing.Size(110, 34);
            this.btnCopyCode.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnCopyCode.UseVisualStyleBackColor = false;
            this.btnCopyCode.Name = "btnCopyCode";
            this.btnCopyCode.TabIndex = 8;
            this.btnCopyCode.Click += new System.EventHandler(this.btnCopyCode_Click);
            // 
            // btnExport
            // 
            this.btnExport.Text = "Export CSV";
            this.btnExport.Tag = "secondary";
            this.btnExport.Size = new System.Drawing.Size(110, 34);
            this.btnExport.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Name = "btnExport";
            this.btnExport.TabIndex = 9;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // TicketsPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Size = new System.Drawing.Size(960, 620);
            this.Controls.Add(this.gridTickets);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.flowActions);
            this.Controls.Add(this.flowFilters);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Padding = new System.Windows.Forms.Padding(24, 16, 24, 16);
            this.Name = "TicketsPage";
            ((System.ComponentModel.ISupportInitialize)(this.gridTickets)).EndInit();
            this.flowFilters.ResumeLayout(false);
            this.flowActions.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowFilters;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblEvent;
        private System.Windows.Forms.ComboBox cboEvent;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.DataGridView gridTickets;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEvent;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAttendee;
        private System.Windows.Forms.DataGridViewTextBoxColumn colType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPurchasedAt;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.FlowLayoutPanel flowActions;
        private System.Windows.Forms.Button btnSell;
        private System.Windows.Forms.Button btnRefund;
        private System.Windows.Forms.Button btnCopyCode;
        private System.Windows.Forms.Button btnExport;
    }
}
