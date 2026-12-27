namespace EventDesk.App
{
    partial class MainForm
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
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.btnEvents = new System.Windows.Forms.Button();
            this.btnAttendees = new System.Windows.Forms.Button();
            this.btnTickets = new System.Windows.Forms.Button();
            this.btnCheckIn = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnHelp = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSaved = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlSidebar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.Controls.Add(this.btnHelp);
            this.pnlSidebar.Controls.Add(this.btnReports);
            this.pnlSidebar.Controls.Add(this.btnCheckIn);
            this.pnlSidebar.Controls.Add(this.btnTickets);
            this.pnlSidebar.Controls.Add(this.btnAttendees);
            this.pnlSidebar.Controls.Add(this.btnEvents);
            this.pnlSidebar.Controls.Add(this.btnDashboard);
            this.pnlSidebar.Controls.Add(this.lblBrand);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Size = new System.Drawing.Size(200, 680);
            this.pnlSidebar.Tag = "sidebar";
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.TabIndex = 0;
            // 
            // lblBrand
            // 
            this.lblBrand.Text = "EventDesk";
            this.lblBrand.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBrand.Size = new System.Drawing.Size(200, 72);
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblBrand.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.lblBrand.Tag = "brand";
            this.lblBrand.Name = "lblBrand";
            // 
            // btnDashboard
            // 
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnDashboard.Size = new System.Drawing.Size(200, 44);
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnDashboard.Tag = "nav";
            this.btnDashboard.UseVisualStyleBackColor = false;
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.TabIndex = 1;
            this.btnDashboard.Click += new System.EventHandler(this.NavButton_Click);
            // 
            // btnEvents
            // 
            this.btnEvents.Text = "Events";
            this.btnEvents.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnEvents.Size = new System.Drawing.Size(200, 44);
            this.btnEvents.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEvents.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnEvents.Tag = "nav";
            this.btnEvents.UseVisualStyleBackColor = false;
            this.btnEvents.Name = "btnEvents";
            this.btnEvents.TabIndex = 2;
            this.btnEvents.Click += new System.EventHandler(this.NavButton_Click);
            // 
            // btnAttendees
            // 
            this.btnAttendees.Text = "Attendees";
            this.btnAttendees.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnAttendees.Size = new System.Drawing.Size(200, 44);
            this.btnAttendees.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAttendees.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnAttendees.Tag = "nav";
            this.btnAttendees.UseVisualStyleBackColor = false;
            this.btnAttendees.Name = "btnAttendees";
            this.btnAttendees.TabIndex = 3;
            this.btnAttendees.Click += new System.EventHandler(this.NavButton_Click);
            // 
            // btnTickets
            // 
            this.btnTickets.Text = "Tickets";
            this.btnTickets.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnTickets.Size = new System.Drawing.Size(200, 44);
            this.btnTickets.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTickets.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnTickets.Tag = "nav";
            this.btnTickets.UseVisualStyleBackColor = false;
            this.btnTickets.Name = "btnTickets";
            this.btnTickets.TabIndex = 4;
            this.btnTickets.Click += new System.EventHandler(this.NavButton_Click);
            // 
            // btnCheckIn
            // 
            this.btnCheckIn.Text = "Check-in";
            this.btnCheckIn.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnCheckIn.Size = new System.Drawing.Size(200, 44);
            this.btnCheckIn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCheckIn.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnCheckIn.Tag = "nav";
            this.btnCheckIn.UseVisualStyleBackColor = false;
            this.btnCheckIn.Name = "btnCheckIn";
            this.btnCheckIn.TabIndex = 5;
            this.btnCheckIn.Click += new System.EventHandler(this.NavButton_Click);
            // 
            // btnReports
            // 
            this.btnReports.Text = "Reports";
            this.btnReports.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnReports.Size = new System.Drawing.Size(200, 44);
            this.btnReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReports.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnReports.Tag = "nav";
            this.btnReports.UseVisualStyleBackColor = false;
            this.btnReports.Name = "btnReports";
            this.btnReports.TabIndex = 6;
            this.btnReports.Click += new System.EventHandler(this.NavButton_Click);
            // 
            // btnHelp
            // 
            this.btnHelp.Text = "Help and data";
            this.btnHelp.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnHelp.Size = new System.Drawing.Size(200, 44);
            this.btnHelp.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHelp.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnHelp.Tag = "nav";
            this.btnHelp.UseVisualStyleBackColor = false;
            this.btnHelp.Name = "btnHelp";
            this.btnHelp.TabIndex = 7;
            this.btnHelp.Click += new System.EventHandler(this.NavButton_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Size = new System.Drawing.Size(980, 64);
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.lblTitle.Name = "lblTitle";
            // 
            // lblSaved
            // 
            this.lblSaved.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblSaved.Size = new System.Drawing.Size(980, 28);
            this.lblSaved.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSaved.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.lblSaved.Tag = "muted";
            this.lblSaved.Text = "Loading…";
            this.lblSaved.Name = "lblSaved";
            // 
            // pnlContent
            // 
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.TabIndex = 8;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1180, 720);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.lblSaved);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.MinimumSize = new System.Drawing.Size(1000, 640);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "EventDesk";
            this.Name = "MainForm";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.pnlSidebar.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnEvents;
        private System.Windows.Forms.Button btnAttendees;
        private System.Windows.Forms.Button btnTickets;
        private System.Windows.Forms.Button btnCheckIn;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnHelp;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSaved;
        private System.Windows.Forms.Panel pnlContent;
    }
}
