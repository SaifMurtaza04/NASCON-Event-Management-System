using System;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace nascon
{
    public partial class admindash : Form
    {
        private Guna2Panel sidePanel;
        private Panel mainPanel;

        public admindash()
        {
            InitializeComponent();
            SetupUI();
        }

        private void admindash_Load(object sender, EventArgs e)
        {
            // Optional: actions on load
        }

        private void SetupUI()
        {
            // Form settings
            this.Text = "NASCON Admin Dashboard";
            this.Size = new System.Drawing.Size(1250, 700);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Main Content Panel
            mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = System.Drawing.Color.White
            };
            this.Controls.Add(mainPanel);

            // Sidebar Panel
            sidePanel = new Guna2Panel
            {
                Size = new System.Drawing.Size(180, 600),
                Dock = DockStyle.Left,
                FillColor = System.Drawing.Color.FromArgb(36, 45, 60)
            };
            this.Controls.Add(sidePanel);

            // Sidebar Buttons
            AddSidebarButton("👥 Manage Users", 30, (s, e) => LoadUserControl(new usermanage()));
            AddSidebarButton("🎪 Manage Events", 90, (s, e) => LoadUserControl(new EventManage()));
            AddSidebarButton("🏛️ Venue Scheduling", 150, (s, e) => LoadUserControl(new ManageVenuesForm()));
            AddSidebarButton("🤝 Sponsorships", 210, (s, e) => LoadUserControl(new Sponsorships()));
            AddSidebarButton("🛏️ Accommodations", 270, (s, e) => LoadUserControl(new accomodation()));
            AddSidebarButton("💳 Payments", 330, (s, e) => LoadUserControl(new Payments()));
            AddSidebarButton("📥 Review Payments", 510, (s, e) => LoadUserControl(new AdminPaymentReviewForm()));
            AddSidebarButton("⚖ Judges Panel", 390, (s, e) => LoadUserControl(new JudgesPanel()));
            AddSidebarButton("📈 Reports & Analytics", 450, (s, e) => LoadUserControl(new Reports()));
        }

        private void AddSidebarButton(string text, int top, EventHandler clickHandler)
        {
            Guna2Button btn = new Guna2Button
            {
                Text = text,
                Size = new System.Drawing.Size(160, 40),
                Location = new System.Drawing.Point(10, top),
                FillColor = System.Drawing.Color.FromArgb(36, 45, 60),
                ForeColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Segoe UI", 10),
                HoverState = { FillColor = System.Drawing.Color.FromArgb(52, 61, 75) },
                Cursor = Cursors.Hand
            };
            btn.Click += clickHandler;
            sidePanel.Controls.Add(btn);
        }

        private void LoadUserControl(UserControl uc)
        {
            mainPanel.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            uc.Margin = new Padding(20, 20, 20, 20);
            mainPanel.Controls.Add(uc);
        }

        private void admindash_Load_1(object sender, EventArgs e)
        {

        }

        //private void admindash_Load(object sender, EventArgs e)
        //{
        //    // Optional: anything you want to do when the form loads
        //}


    }
}