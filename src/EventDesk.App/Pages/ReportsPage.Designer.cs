namespace EventDesk.App.Pages
{
    partial class ReportsPage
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
            this.lblFrom = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.btnExport = new System.Windows.Forms.Button();
            this.lblSummary = new System.Windows.Forms.Label();
            this.tblCharts = new System.Windows.Forms.TableLayoutPanel();
            this.chartRevenue = new EventDesk.App.Controls.BarChart();
            this.chartTypes = new EventDesk.App.Controls.BarChart();
            this.pnlGap = new System.Windows.Forms.Panel();
            this.gridReport = new System.Windows.Forms.DataGridView();
            this.colEvent = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStartsAt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSold = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCapacity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOccupancy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCheckedIn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRefunded = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRevenue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.gridReport)).BeginInit();
            this.flowFilters.SuspendLayout();
            this.tblCharts.SuspendLayout();
            this.SuspendLayout();
            // 
            // flowFilters
            // 
            this.flowFilters.Controls.Add(this.lblFrom);
            this.flowFilters.Controls.Add(this.dtpFrom);
            this.flowFilters.Controls.Add(this.lblTo);
            this.flowFilters.Controls.Add(this.dtpTo);
            this.flowFilters.Controls.Add(this.btnExport);
            this.flowFilters.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowFilters.Size = new System.Drawing.Size(900, 48);
            this.flowFilters.WrapContents = false;
            this.flowFilters.Name = "flowFilters";
            this.flowFilters.TabIndex = 0;
            // 
            // lblFrom
            // 
            this.lblFrom.Text = "Events from";
            this.lblFrom.AutoSize = true;
            this.lblFrom.Margin = new System.Windows.Forms.Padding(0, 8, 6, 0);
            this.lblFrom.Name = "lblFrom";
            // 
            // dtpFrom
            // 
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Size = new System.Drawing.Size(130, 25);
            this.dtpFrom.Margin = new System.Windows.Forms.Padding(0, 5, 16, 0);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.TabIndex = 1;
            this.dtpFrom.ValueChanged += new System.EventHandler(this.Range_Changed);
            // 
            // lblTo
            // 
            this.lblTo.Text = "to";
            this.lblTo.AutoSize = true;
            this.lblTo.Margin = new System.Windows.Forms.Padding(0, 8, 6, 0);
            this.lblTo.Name = "lblTo";
            // 
            // dtpTo
            // 
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Size = new System.Drawing.Size(130, 25);
            this.dtpTo.Margin = new System.Windows.Forms.Padding(0, 5, 16, 0);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.TabIndex = 2;
            this.dtpTo.ValueChanged += new System.EventHandler(this.Range_Changed);
            // 
            // btnExport
            // 
            this.btnExport.Text = "Export CSV";
            this.btnExport.Tag = "secondary";
            this.btnExport.Size = new System.Drawing.Size(110, 34);
            this.btnExport.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Name = "btnExport";
            this.btnExport.TabIndex = 3;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // lblSummary
            // 
            this.lblSummary.Text = "";
            this.lblSummary.AutoSize = true;
            this.lblSummary.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSummary.Tag = "heading";
            this.lblSummary.Padding = new System.Windows.Forms.Padding(0, 4, 0, 12);
            this.lblSummary.Margin = new System.Windows.Forms.Padding(0, 8, 6, 0);
            this.lblSummary.Name = "lblSummary";
            // 
            // tblCharts
            // 
            this.tblCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 62F));
            this.tblCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.tblCharts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblCharts.Controls.Add(this.chartRevenue, 0, 0);
            this.tblCharts.Controls.Add(this.chartTypes, 1, 0);
            this.tblCharts.ColumnCount = 2;
            this.tblCharts.RowCount = 1;
            this.tblCharts.Dock = System.Windows.Forms.DockStyle.Top;
            this.tblCharts.Size = new System.Drawing.Size(900, 290);
            this.tblCharts.Name = "tblCharts";
            this.tblCharts.TabIndex = 4;
            // 
            // chartRevenue
            // 
            this.chartRevenue.Caption = "Revenue by event (MKD)";
            this.chartRevenue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartRevenue.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.chartRevenue.Name = "chartRevenue";
            this.chartRevenue.TabIndex = 5;
            // 
            // chartTypes
            // 
            this.chartTypes.Caption = "Tickets by type";
            this.chartTypes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartTypes.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.chartTypes.Name = "chartTypes";
            this.chartTypes.TabIndex = 6;
            // 
            // pnlGap
            // 
            this.pnlGap.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlGap.Size = new System.Drawing.Size(900, 16);
            this.pnlGap.Name = "pnlGap";
            this.pnlGap.TabIndex = 7;
            // 
            // gridReport
            // 
            this.gridReport.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colEvent,
            this.colStartsAt,
            this.colSold,
            this.colCapacity,
            this.colOccupancy,
            this.colCheckedIn,
            this.colRefunded,
            this.colRevenue});
            this.gridReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridReport.AllowUserToAddRows = false;
            this.gridReport.AllowUserToDeleteRows = false;
            this.gridReport.AllowUserToResizeRows = false;
            this.gridReport.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridReport.ColumnHeadersHeight = 36;
            this.gridReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridReport.MultiSelect = false;
            this.gridReport.ReadOnly = true;
            this.gridReport.RowHeadersVisible = false;
            this.gridReport.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridReport.Name = "gridReport";
            this.gridReport.TabIndex = 8;
            // 
            // colEvent
            // 
            this.colEvent.DataPropertyName = "EventName";
            this.colEvent.FillWeight = 160F;
            this.colEvent.HeaderText = "Event";
            this.colEvent.Name = "colEvent";
            this.colEvent.ReadOnly = true;
            // 
            // colStartsAt
            // 
            this.colStartsAt.DataPropertyName = "StartsAt";
            this.colStartsAt.DefaultCellStyle.Format = "g";
            this.colStartsAt.FillWeight = 110F;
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
            this.colSold.FillWeight = 50F;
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
            this.colCapacity.FillWeight = 50F;
            this.colCapacity.HeaderText = "Seats";
            this.colCapacity.Name = "colCapacity";
            this.colCapacity.ReadOnly = true;
            // 
            // colOccupancy
            // 
            this.colOccupancy.DataPropertyName = "Occupancy";
            this.colOccupancy.DefaultCellStyle.Format = "P0";
            this.colOccupancy.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colOccupancy.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colOccupancy.FillWeight = 50F;
            this.colOccupancy.HeaderText = "Full";
            this.colOccupancy.Name = "colOccupancy";
            this.colOccupancy.ReadOnly = true;
            // 
            // colCheckedIn
            // 
            this.colCheckedIn.DataPropertyName = "CheckedIn";
            this.colCheckedIn.DefaultCellStyle.Format = "N0";
            this.colCheckedIn.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colCheckedIn.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colCheckedIn.FillWeight = 65F;
            this.colCheckedIn.HeaderText = "Checked in";
            this.colCheckedIn.Name = "colCheckedIn";
            this.colCheckedIn.ReadOnly = true;
            // 
            // colRefunded
            // 
            this.colRefunded.DataPropertyName = "Refunded";
            this.colRefunded.DefaultCellStyle.Format = "N0";
            this.colRefunded.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colRefunded.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colRefunded.FillWeight = 62F;
            this.colRefunded.HeaderText = "Refunded";
            this.colRefunded.Name = "colRefunded";
            this.colRefunded.ReadOnly = true;
            // 
            // colRevenue
            // 
            this.colRevenue.DataPropertyName = "Revenue";
            this.colRevenue.DefaultCellStyle.Format = "N0";
            this.colRevenue.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colRevenue.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colRevenue.FillWeight = 85F;
            this.colRevenue.HeaderText = "Revenue (MKD)";
            this.colRevenue.Name = "colRevenue";
            this.colRevenue.ReadOnly = true;
            // 
            // ReportsPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Size = new System.Drawing.Size(960, 620);
            this.Controls.Add(this.gridReport);
            this.Controls.Add(this.pnlGap);
            this.Controls.Add(this.tblCharts);
            this.Controls.Add(this.lblSummary);
            this.Controls.Add(this.flowFilters);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Padding = new System.Windows.Forms.Padding(24, 16, 24, 16);
            this.Name = "ReportsPage";
            ((System.ComponentModel.ISupportInitialize)(this.gridReport)).EndInit();
            this.flowFilters.ResumeLayout(false);
            this.tblCharts.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowFilters;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.TableLayoutPanel tblCharts;
        private EventDesk.App.Controls.BarChart chartRevenue;
        private EventDesk.App.Controls.BarChart chartTypes;
        private System.Windows.Forms.Panel pnlGap;
        private System.Windows.Forms.DataGridView gridReport;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEvent;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStartsAt;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSold;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCapacity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOccupancy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCheckedIn;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRefunded;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRevenue;
    }
}
