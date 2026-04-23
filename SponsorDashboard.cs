using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace nascon
{
    public partial class SponsorDashboard : Form
    {
        private Guna2Panel sidePanel;
        private Panel mainPanel;

        public SponsorDashboard()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            // Form settings
            this.Text = "Sponsor Dashboard";
            this.Size = new Size(1250, 700);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Main Content Panel
            mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };
            this.Controls.Add(mainPanel);

            // Sidebar Panel
            sidePanel = new Guna2Panel
            {
                Size = new Size(180, 500),
                Dock = DockStyle.Left,
                FillColor = Color.FromArgb(36, 45, 60)
            };
            this.Controls.Add(sidePanel);

            // Sidebar Buttons for Sponsor
            AddSidebarButton("📦 Browse Packages", 30, (s, e) => LoadUserControl(new BrowseSponsorshipForm()));
            AddSidebarButton("📜 My Contracts", 90, (s, e) => LoadUserControl(new MyContractsUserControl()));
            AddSidebarButton("💳 Payments", 150, (s, e) => LoadUserControl(new SponsorPaymentsForm()));
            //AddSidebarButton("📈 Brand Promotions", 210, (s, e) => LoadUserControl(new BrandPromotionsForm()));
            //AddSidebarButton("📊 Sponsorship Reports", 270, (s, e) => LoadUserControl(new SponsorshipReportsForm()));
        }

        private void AddSidebarButton(string text, int top, EventHandler clickHandler)
        {
            Guna2Button btn = new Guna2Button
            {
                Text = text,
                Size = new Size(160, 40),
                Location = new Point(10, top),
                FillColor = Color.FromArgb(36, 45, 60),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                HoverState = { FillColor = Color.FromArgb(52, 61, 75) },
                Cursor = Cursors.Hand
            };
            btn.Click += clickHandler;
            sidePanel.Controls.Add(btn);
        }

        private void LoadUserControl(UserControl uc)
        {
            mainPanel.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            uc.Margin = new Padding(20, 20, 20, 20);  // Optional padding
            mainPanel.Controls.Add(uc);
        }

        private void SponsorDashboard_Load(object sender, EventArgs e)
        {
            // Optional load logic
        }
    }
}
