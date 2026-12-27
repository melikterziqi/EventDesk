namespace EventDesk.App.Pages
{
    partial class AttendeesPage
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
            this.gridAttendees = new System.Windows.Forms.DataGridView();
            this.colFullName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTickets = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSpent = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblCount = new System.Windows.Forms.Label();
            this.flowActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnImport = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gridAttendees)).BeginInit();
            this.flowFilters.SuspendLayout();
            this.flowActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // flowFilters
            // 
            this.flowFilters.Controls.Add(this.lblSearch);
            this.flowFilters.Controls.Add(this.txtSearch);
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
            this.txtSearch.Size = new System.Drawing.Size(300, 25);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(0, 5, 16, 0);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.TabIndex = 1;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // gridAttendees
            // 
            this.gridAttendees.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colFullName,
            this.colEmail,
            this.colPhone,
            this.colTickets,
            this.colSpent});
            this.gridAttendees.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridAttendees.AllowUserToAddRows = false;
            this.gridAttendees.AllowUserToDeleteRows = false;
            this.gridAttendees.AllowUserToResizeRows = false;
            this.gridAttendees.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridAttendees.ColumnHeadersHeight = 36;
            this.gridAttendees.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridAttendees.MultiSelect = false;
            this.gridAttendees.ReadOnly = true;
            this.gridAttendees.RowHeadersVisible = false;
            this.gridAttendees.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridAttendees.Name = "gridAttendees";
            this.gridAttendees.TabIndex = 2;
            this.gridAttendees.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridAttendees_CellDoubleClick);
            // 
            // colFullName
            // 
            this.colFullName.DataPropertyName = "FullName";
            this.colFullName.FillWeight = 130F;
            this.colFullName.HeaderText = "Name";
            this.colFullName.Name = "colFullName";
            this.colFullName.ReadOnly = true;
            // 
            // colEmail
            // 
            this.colEmail.DataPropertyName = "Email";
            this.colEmail.FillWeight = 150F;
            this.colEmail.HeaderText = "Email";
            this.colEmail.Name = "colEmail";
            this.colEmail.ReadOnly = true;
            // 
            // colPhone
            // 
            this.colPhone.DataPropertyName = "Phone";
            this.colPhone.FillWeight = 100F;
            this.colPhone.HeaderText = "Phone";
            this.colPhone.Name = "colPhone";
            this.colPhone.ReadOnly = true;
            // 
            // colTickets
            // 
            this.colTickets.DataPropertyName = "Tickets";
            this.colTickets.DefaultCellStyle.Format = "N0";
            this.colTickets.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colTickets.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colTickets.FillWeight = 50F;
            this.colTickets.HeaderText = "Tickets";
            this.colTickets.Name = "colTickets";
            this.colTickets.ReadOnly = true;
            // 
            // colSpent
            // 
            this.colSpent.DataPropertyName = "TotalSpent";
            this.colSpent.DefaultCellStyle.Format = "N0";
            this.colSpent.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colSpent.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colSpent.FillWeight = 70F;
            this.colSpent.HeaderText = "Spent (MKD)";
            this.colSpent.Name = "colSpent";
            this.colSpent.ReadOnly = true;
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
            this.flowActions.Controls.Add(this.btnDelete);
            this.flowActions.Controls.Add(this.btnImport);
            this.flowActions.Controls.Add(this.btnExport);
            this.flowActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flowActions.Size = new System.Drawing.Size(900, 50);
            this.flowActions.WrapContents = false;
            this.flowActions.Padding = new System.Windows.Forms.Padding(0, 14, 0, 0);
            this.flowActions.Name = "flowActions";
            this.flowActions.TabIndex = 3;
            // 
            // btnNew
            // 
            this.btnNew.Text = "New attendee";
            this.btnNew.Tag = "primary";
            this.btnNew.Size = new System.Drawing.Size(126, 34);
            this.btnNew.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnNew.UseVisualStyleBackColor = false;
            this.btnNew.Name = "btnNew";
            this.btnNew.TabIndex = 4;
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
            this.btnEdit.TabIndex = 5;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Text = "Delete";
            this.btnDelete.Tag = "danger";
            this.btnDelete.Size = new System.Drawing.Size(110, 34);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.TabIndex = 6;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnImport
            // 
            this.btnImport.Text = "Import CSV";
            this.btnImport.Tag = "secondary";
            this.btnImport.Size = new System.Drawing.Size(110, 34);
            this.btnImport.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnImport.UseVisualStyleBackColor = false;
            this.btnImport.Name = "btnImport";
            this.btnImport.TabIndex = 7;
            this.btnImport.Click += new System.EventHandler(this.btnImport_Click);
            // 
            // btnExport
            // 
            this.btnExport.Text = "Export CSV";
            this.btnExport.Tag = "secondary";
            this.btnExport.Size = new System.Drawing.Size(110, 34);
            this.btnExport.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Name = "btnExport";
            this.btnExport.TabIndex = 8;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // AttendeesPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Size = new System.Drawing.Size(960, 620);
            this.Controls.Add(this.gridAttendees);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.flowActions);
            this.Controls.Add(this.flowFilters);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Padding = new System.Windows.Forms.Padding(24, 16, 24, 16);
            this.Name = "AttendeesPage";
            ((System.ComponentModel.ISupportInitialize)(this.gridAttendees)).EndInit();
            this.flowFilters.ResumeLayout(false);
            this.flowActions.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowFilters;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.DataGridView gridAttendees;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFullName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTickets;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSpent;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.FlowLayoutPanel flowActions;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnImport;
        private System.Windows.Forms.Button btnExport;
    }
}
