namespace EventDesk.App.Pages
{
    partial class EventsPage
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
            this.lblCategory = new System.Windows.Forms.Label();
            this.cboCategory = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.gridEvents = new System.Windows.Forms.DataGridView();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVenue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStartsAt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSold = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCapacity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblCount = new System.Windows.Forms.Label();
            this.flowActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnCancelEvent = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gridEvents)).BeginInit();
            this.flowFilters.SuspendLayout();
            this.flowActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // flowFilters
            // 
            this.flowFilters.Controls.Add(this.lblSearch);
            this.flowFilters.Controls.Add(this.txtSearch);
            this.flowFilters.Controls.Add(this.lblCategory);
            this.flowFilters.Controls.Add(this.cboCategory);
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
            // lblCategory
            // 
            this.lblCategory.Text = "Category";
            this.lblCategory.AutoSize = true;
            this.lblCategory.Margin = new System.Windows.Forms.Padding(0, 8, 6, 0);
            this.lblCategory.Name = "lblCategory";
            // 
            // cboCategory
            // 
            this.cboCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCategory.FormattingEnabled = true;
            this.cboCategory.Size = new System.Drawing.Size(130, 25);
            this.cboCategory.Margin = new System.Windows.Forms.Padding(0, 5, 16, 0);
            this.cboCategory.Name = "cboCategory";
            this.cboCategory.TabIndex = 2;
            this.cboCategory.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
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
            this.cboStatus.Size = new System.Drawing.Size(130, 25);
            this.cboStatus.Margin = new System.Windows.Forms.Padding(0, 5, 16, 0);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.TabIndex = 3;
            this.cboStatus.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // gridEvents
            // 
            this.gridEvents.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colName,
            this.colCategory,
            this.colVenue,
            this.colStartsAt,
            this.colSold,
            this.colCapacity,
            this.colPrice,
            this.colStatus});
            this.gridEvents.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridEvents.AllowUserToAddRows = false;
            this.gridEvents.AllowUserToDeleteRows = false;
            this.gridEvents.AllowUserToResizeRows = false;
            this.gridEvents.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridEvents.ColumnHeadersHeight = 36;
            this.gridEvents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridEvents.MultiSelect = false;
            this.gridEvents.ReadOnly = true;
            this.gridEvents.RowHeadersVisible = false;
            this.gridEvents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridEvents.Name = "gridEvents";
            this.gridEvents.TabIndex = 4;
            this.gridEvents.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridEvents_CellDoubleClick);
            // 
            // colName
            // 
            this.colName.DataPropertyName = "Name";
            this.colName.FillWeight = 170F;
            this.colName.HeaderText = "Event";
            this.colName.Name = "colName";
            this.colName.ReadOnly = true;
            // 
            // colCategory
            // 
            this.colCategory.DataPropertyName = "Category";
            this.colCategory.FillWeight = 80F;
            this.colCategory.HeaderText = "Category";
            this.colCategory.Name = "colCategory";
            this.colCategory.ReadOnly = true;
            // 
            // colVenue
            // 
            this.colVenue.DataPropertyName = "Venue";
            this.colVenue.FillWeight = 95F;
            this.colVenue.HeaderText = "Venue";
            this.colVenue.Name = "colVenue";
            this.colVenue.ReadOnly = true;
            // 
            // colStartsAt
            // 
            this.colStartsAt.DataPropertyName = "StartsAt";
            this.colStartsAt.DefaultCellStyle.Format = "g";
            this.colStartsAt.FillWeight = 105F;
            this.colStartsAt.HeaderText = "Starts";
            this.colStartsAt.Name = "colStartsAt";
            this.colStartsAt.ReadOnly = true;
            // 
            // colSold
            // 
            this.colSold.DataPropertyName = "Sold";
            this.colSold.DefaultCellStyle.Format = "N0";
            this.colSold.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colSold.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colSold.FillWeight = 45F;
            this.colSold.HeaderText = "Sold";
            this.colSold.Name = "colSold";
            this.colSold.ReadOnly = true;
            // 
            // colCapacity
            // 
            this.colCapacity.DataPropertyName = "Capacity";
            this.colCapacity.DefaultCellStyle.Format = "N0";
            this.colCapacity.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colCapacity.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colCapacity.FillWeight = 45F;
            this.colCapacity.HeaderText = "Seats";
            this.colCapacity.Name = "colCapacity";
            this.colCapacity.ReadOnly = true;
            // 
            // colPrice
            // 
            this.colPrice.DataPropertyName = "BasePrice";
            this.colPrice.DefaultCellStyle.Format = "N0";
            this.colPrice.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colPrice.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colPrice.FillWeight = 72F;
            this.colPrice.HeaderText = "Price (MKD)";
            this.colPrice.Name = "colPrice";
            this.colPrice.ReadOnly = true;
            // 
            // colStatus
            // 
            this.colStatus.DataPropertyName = "Status";
            this.colStatus.FillWeight = 70F;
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
            this.flowActions.Controls.Add(this.btnNew);
            this.flowActions.Controls.Add(this.btnEdit);
            this.flowActions.Controls.Add(this.btnCancelEvent);
            this.flowActions.Controls.Add(this.btnDelete);
            this.flowActions.Controls.Add(this.btnExport);
            this.flowActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flowActions.Size = new System.Drawing.Size(900, 50);
            this.flowActions.WrapContents = false;
            this.flowActions.Padding = new System.Windows.Forms.Padding(0, 14, 0, 0);
            this.flowActions.Name = "flowActions";
            this.flowActions.TabIndex = 5;
            // 
            // btnNew
            // 
            this.btnNew.Text = "New event";
            this.btnNew.Tag = "primary";
            this.btnNew.Size = new System.Drawing.Size(110, 34);
            this.btnNew.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnNew.UseVisualStyleBackColor = false;
            this.btnNew.Name = "btnNew";
            this.btnNew.TabIndex = 6;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Text = "Edit";
            this.btnEdit.Tag = "secondary";
            this.btnEdit.Size = new System.Drawing.Size(110, 34);
            this.btnEdit.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.TabIndex = 7;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnCancelEvent
            // 
            this.btnCancelEvent.Text = "Cancel event";
            this.btnCancelEvent.Tag = "secondary";
            this.btnCancelEvent.Size = new System.Drawing.Size(110, 34);
            this.btnCancelEvent.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnCancelEvent.UseVisualStyleBackColor = false;
            this.btnCancelEvent.Name = "btnCancelEvent";
            this.btnCancelEvent.TabIndex = 8;
            this.btnCancelEvent.Click += new System.EventHandler(this.btnCancelEvent_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Text = "Delete";
            this.btnDelete.Tag = "danger";
            this.btnDelete.Size = new System.Drawing.Size(110, 34);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.TabIndex = 9;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnExport
            // 
            this.btnExport.Text = "Export CSV";
            this.btnExport.Tag = "secondary";
            this.btnExport.Size = new System.Drawing.Size(110, 34);
            this.btnExport.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Name = "btnExport";
            this.btnExport.TabIndex = 10;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // EventsPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Size = new System.Drawing.Size(960, 620);
            this.Controls.Add(this.gridEvents);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.flowActions);
            this.Controls.Add(this.flowFilters);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Padding = new System.Windows.Forms.Padding(24, 16, 24, 16);
            this.Name = "EventsPage";
            ((System.ComponentModel.ISupportInitialize)(this.gridEvents)).EndInit();
            this.flowFilters.ResumeLayout(false);
            this.flowActions.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowFilters;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cboCategory;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.DataGridView gridEvents;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVenue;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStartsAt;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSold;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCapacity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.FlowLayoutPanel flowActions;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnCancelEvent;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnExport;
    }
}
