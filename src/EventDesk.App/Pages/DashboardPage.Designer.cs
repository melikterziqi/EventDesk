namespace EventDesk.App.Pages
{
    partial class DashboardPage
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
            this.tblCards = new System.Windows.Forms.TableLayoutPanel();
            this.cardUpcoming = new EventDesk.App.Controls.StatCard();
            this.cardTickets = new EventDesk.App.Controls.StatCard();
            this.cardRevenue = new EventDesk.App.Controls.StatCard();
            this.cardCheckIn = new EventDesk.App.Controls.StatCard();
            this.tblBody = new System.Windows.Forms.TableLayoutPanel();
            this.lblNext = new System.Windows.Forms.Label();
            this.lblSales = new System.Windows.Forms.Label();
            this.gridNext = new System.Windows.Forms.DataGridView();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStartsAt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSold = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCapacity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.chartSales = new EventDesk.App.Controls.BarChart();
            ((System.ComponentModel.ISupportInitialize)(this.gridNext)).BeginInit();
            this.tblCards.SuspendLayout();
            this.tblBody.SuspendLayout();
            this.SuspendLayout();
            // 
            // tblCards
            // 
            this.tblCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tblCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tblCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tblCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tblCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblCards.Controls.Add(this.cardUpcoming, 0, 0);
            this.tblCards.Controls.Add(this.cardTickets, 1, 0);
            this.tblCards.Controls.Add(this.cardRevenue, 2, 0);
            this.tblCards.Controls.Add(this.cardCheckIn, 3, 0);
            this.tblCards.ColumnCount = 4;
            this.tblCards.RowCount = 1;
            this.tblCards.Dock = System.Windows.Forms.DockStyle.Top;
            this.tblCards.Size = new System.Drawing.Size(900, 104);
            this.tblCards.Name = "tblCards";
            this.tblCards.TabIndex = 0;
            // 
            // cardUpcoming
            // 
            this.cardUpcoming.Caption = "Upcoming events";
            this.cardUpcoming.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardUpcoming.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.cardUpcoming.Name = "cardUpcoming";
            this.cardUpcoming.TabIndex = 1;
            // 
            // cardTickets
            // 
            this.cardTickets.Caption = "Tickets sold";
            this.cardTickets.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardTickets.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.cardTickets.Name = "cardTickets";
            this.cardTickets.TabIndex = 2;
            // 
            // cardRevenue
            // 
            this.cardRevenue.Caption = "Revenue";
            this.cardRevenue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardRevenue.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.cardRevenue.Name = "cardRevenue";
            this.cardRevenue.TabIndex = 3;
            // 
            // cardCheckIn
            // 
            this.cardCheckIn.Caption = "Attendance at past events";
            this.cardCheckIn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardCheckIn.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cardCheckIn.Name = "cardCheckIn";
            this.cardCheckIn.TabIndex = 4;
            // 
            // tblBody
            // 
            this.tblBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tblBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tblBody.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tblBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblBody.Controls.Add(this.lblNext, 0, 0);
            this.tblBody.Controls.Add(this.lblSales, 1, 0);
            this.tblBody.Controls.Add(this.gridNext, 0, 1);
            this.tblBody.Controls.Add(this.chartSales, 1, 1);
            this.tblBody.ColumnCount = 2;
            this.tblBody.RowCount = 2;
            this.tblBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblBody.Name = "tblBody";
            this.tblBody.TabIndex = 5;
            // 
            // lblNext
            // 
            this.lblNext.Text = "Next events";
            this.lblNext.Tag = "heading";
            this.lblNext.AutoSize = true;
            this.lblNext.Margin = new System.Windows.Forms.Padding(0, 20, 0, 8);
            this.lblNext.Name = "lblNext";
            // 
            // lblSales
            // 
            this.lblSales.Text = "Seats sold for upcoming events";
            this.lblSales.Tag = "heading";
            this.lblSales.AutoSize = true;
            this.lblSales.Margin = new System.Windows.Forms.Padding(16, 20, 0, 8);
            this.lblSales.Name = "lblSales";
            // 
            // gridNext
            // 
            this.gridNext.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colName,
            this.colStartsAt,
            this.colSold,
            this.colCapacity});
            this.gridNext.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridNext.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.gridNext.AllowUserToAddRows = false;
            this.gridNext.AllowUserToDeleteRows = false;
            this.gridNext.AllowUserToResizeRows = false;
            this.gridNext.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridNext.ColumnHeadersHeight = 36;
            this.gridNext.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridNext.MultiSelect = false;
            this.gridNext.ReadOnly = true;
            this.gridNext.RowHeadersVisible = false;
            this.gridNext.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridNext.Name = "gridNext";
            this.gridNext.TabIndex = 6;
            // 
            // colName
            // 
            this.colName.DataPropertyName = "Name";
            this.colName.FillWeight = 150F;
            this.colName.HeaderText = "Event";
            this.colName.Name = "colName";
            this.colName.ReadOnly = true;
            // 
            // colStartsAt
            // 
            this.colStartsAt.DataPropertyName = "StartsAt";
            this.colStartsAt.DefaultCellStyle.Format = "g";
            this.colStartsAt.FillWeight = 100F;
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
            // chartSales
            // 
            this.chartSales.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartSales.Margin = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.chartSales.Name = "chartSales";
            this.chartSales.TabIndex = 7;
            // 
            // DashboardPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Size = new System.Drawing.Size(960, 620);
            this.Controls.Add(this.tblBody);
            this.Controls.Add(this.tblCards);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Padding = new System.Windows.Forms.Padding(24, 16, 24, 16);
            this.Name = "DashboardPage";
            ((System.ComponentModel.ISupportInitialize)(this.gridNext)).EndInit();
            this.tblCards.ResumeLayout(false);
            this.tblBody.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tblCards;
        private EventDesk.App.Controls.StatCard cardUpcoming;
        private EventDesk.App.Controls.StatCard cardTickets;
        private EventDesk.App.Controls.StatCard cardRevenue;
        private EventDesk.App.Controls.StatCard cardCheckIn;
        private System.Windows.Forms.TableLayoutPanel tblBody;
        private System.Windows.Forms.Label lblNext;
        private System.Windows.Forms.Label lblSales;
        private System.Windows.Forms.DataGridView gridNext;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStartsAt;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSold;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCapacity;
        private EventDesk.App.Controls.BarChart chartSales;
    }
}
