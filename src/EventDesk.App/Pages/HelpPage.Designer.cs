namespace EventDesk.App.Pages
{
    partial class HelpPage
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
            this.lblHowTitle = new System.Windows.Forms.Label();
            this.lblHow = new System.Windows.Forms.Label();
            this.lblDataTitle = new System.Windows.Forms.Label();
            this.flowData = new System.Windows.Forms.FlowLayoutPanel();
            this.btnBackup = new System.Windows.Forms.Button();
            this.btnRestore = new System.Windows.Forms.Button();
            this.btnSample = new System.Windows.Forms.Button();
            this.btnFolder = new System.Windows.Forms.Button();
            this.lblLookTitle = new System.Windows.Forms.Label();
            this.chkDark = new System.Windows.Forms.CheckBox();
            this.lblAboutTitle = new System.Windows.Forms.Label();
            this.lblAbout = new System.Windows.Forms.Label();
            this.flowData.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblHowTitle
            // 
            this.lblHowTitle.Text = "How it works";
            this.lblHowTitle.Tag = "heading";
            this.lblHowTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHowTitle.AutoSize = true;
            this.lblHowTitle.Padding = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.lblHowTitle.Name = "lblHowTitle";
            // 
            // lblHow
            // 
            this.lblHow.Text = "1.  Events: create an event with a date, a venue, seats and a base price.\r\n2.  Attendees: add people one by one, or import a CSV file with the columns FullName, Email and Phone.\r\n3.  Tickets: choose Sell ticket, pick the event, the attendee and the ticket type.\r\n4.  Check-in: type the ticket code at the door. A code works only once.\r\n5.  Reports: choose a period to see revenue, occupancy and attendance.\r\n\r\nClick a column heading to sort a table. Double-click an event or attendee to edit it.";
            this.lblHow.Tag = "card";
            this.lblHow.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHow.Size = new System.Drawing.Size(900, 176);
            this.lblHow.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.lblHow.Name = "lblHow";
            // 
            // lblDataTitle
            // 
            this.lblDataTitle.Text = "Your data";
            this.lblDataTitle.Tag = "heading";
            this.lblDataTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDataTitle.AutoSize = true;
            this.lblDataTitle.Padding = new System.Windows.Forms.Padding(0, 20, 0, 8);
            this.lblDataTitle.Name = "lblDataTitle";
            // 
            // flowData
            // 
            this.flowData.Controls.Add(this.btnBackup);
            this.flowData.Controls.Add(this.btnRestore);
            this.flowData.Controls.Add(this.btnSample);
            this.flowData.Controls.Add(this.btnFolder);
            this.flowData.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowData.Size = new System.Drawing.Size(900, 42);
            this.flowData.WrapContents = false;
            this.flowData.Name = "flowData";
            this.flowData.TabIndex = 0;
            // 
            // btnBackup
            // 
            this.btnBackup.Text = "Save backup";
            this.btnBackup.Tag = "secondary";
            this.btnBackup.Size = new System.Drawing.Size(110, 34);
            this.btnBackup.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnBackup.UseVisualStyleBackColor = false;
            this.btnBackup.Name = "btnBackup";
            this.btnBackup.TabIndex = 1;
            this.btnBackup.Click += new System.EventHandler(this.btnBackup_Click);
            // 
            // btnRestore
            // 
            this.btnRestore.Text = "Restore backup";
            this.btnRestore.Tag = "secondary";
            this.btnRestore.Size = new System.Drawing.Size(126, 34);
            this.btnRestore.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnRestore.UseVisualStyleBackColor = false;
            this.btnRestore.Name = "btnRestore";
            this.btnRestore.TabIndex = 2;
            this.btnRestore.Click += new System.EventHandler(this.btnRestore_Click);
            // 
            // btnSample
            // 
            this.btnSample.Text = "Load sample data";
            this.btnSample.Tag = "secondary";
            this.btnSample.Size = new System.Drawing.Size(140, 34);
            this.btnSample.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnSample.UseVisualStyleBackColor = false;
            this.btnSample.Name = "btnSample";
            this.btnSample.TabIndex = 3;
            this.btnSample.Click += new System.EventHandler(this.btnSample_Click);
            // 
            // btnFolder
            // 
            this.btnFolder.Text = "Open data folder";
            this.btnFolder.Tag = "secondary";
            this.btnFolder.Size = new System.Drawing.Size(136, 34);
            this.btnFolder.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnFolder.UseVisualStyleBackColor = false;
            this.btnFolder.Name = "btnFolder";
            this.btnFolder.TabIndex = 4;
            this.btnFolder.Click += new System.EventHandler(this.btnFolder_Click);
            // 
            // lblLookTitle
            // 
            this.lblLookTitle.Text = "Appearance";
            this.lblLookTitle.Tag = "heading";
            this.lblLookTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblLookTitle.AutoSize = true;
            this.lblLookTitle.Padding = new System.Windows.Forms.Padding(0, 20, 0, 8);
            this.lblLookTitle.Name = "lblLookTitle";
            // 
            // chkDark
            // 
            this.chkDark.Text = "Dark theme";
            this.chkDark.Dock = System.Windows.Forms.DockStyle.Top;
            this.chkDark.AutoSize = true;
            this.chkDark.Name = "chkDark";
            this.chkDark.TabIndex = 5;
            this.chkDark.CheckedChanged += new System.EventHandler(this.chkDark_CheckedChanged);
            // 
            // lblAboutTitle
            // 
            this.lblAboutTitle.Text = "About";
            this.lblAboutTitle.Tag = "heading";
            this.lblAboutTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblAboutTitle.AutoSize = true;
            this.lblAboutTitle.Padding = new System.Windows.Forms.Padding(0, 20, 0, 8);
            this.lblAboutTitle.Name = "lblAboutTitle";
            // 
            // lblAbout
            // 
            this.lblAbout.Text = "EventDesk 1.0\r\nVisual Programming project by Melik Terziqi and Alperen Günışık";
            this.lblAbout.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblAbout.AutoSize = true;
            this.lblAbout.Tag = "muted";
            this.lblAbout.Name = "lblAbout";
            // 
            // HelpPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Size = new System.Drawing.Size(960, 620);
            this.Controls.Add(this.lblAbout);
            this.Controls.Add(this.lblAboutTitle);
            this.Controls.Add(this.chkDark);
            this.Controls.Add(this.lblLookTitle);
            this.Controls.Add(this.flowData);
            this.Controls.Add(this.lblDataTitle);
            this.Controls.Add(this.lblHow);
            this.Controls.Add(this.lblHowTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Padding = new System.Windows.Forms.Padding(24, 16, 24, 16);
            this.AutoScroll = true;
            this.Name = "HelpPage";
            this.flowData.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblHowTitle;
        private System.Windows.Forms.Label lblHow;
        private System.Windows.Forms.Label lblDataTitle;
        private System.Windows.Forms.FlowLayoutPanel flowData;
        private System.Windows.Forms.Button btnBackup;
        private System.Windows.Forms.Button btnRestore;
        private System.Windows.Forms.Button btnSample;
        private System.Windows.Forms.Button btnFolder;
        private System.Windows.Forms.Label lblLookTitle;
        private System.Windows.Forms.CheckBox chkDark;
        private System.Windows.Forms.Label lblAboutTitle;
        private System.Windows.Forms.Label lblAbout;
    }
}
