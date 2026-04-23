using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace nascon
{
    public partial class PartcipantDashboard : Form
    {
        private Guna2Panel sidePanel;
        private Panel mainPanel;
        public PartcipantDashboard()
        {
            InitializeComponent();
            SetupUI();

        }
        private void SetupUI()
        {
            // Form settings
            this.Text = "Participant Dashboard";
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
                Size = new System.Drawing.Size(180, 500),
                Dock = DockStyle.Left,
                FillColor = System.Drawing.Color.FromArgb(36, 45, 60)
            };
            this.Controls.Add(sidePanel);

            // Sidebar Buttons
            AddSidebarButton("🎯 Browse Events", 30, (s, e) => LoadUserControl(new BrowseEventsForm()));
            AddSidebarButton("📝 My Registrations", 90, (s, e) => LoadUserControl(new MyRegistrationsForm()));
            AddSidebarButton("💳 Payments", 150, (s, e) => LoadUserControl(new PaymentsForm()));
            AddSidebarButton("🏨 Accommodation", 210, (s, e) => LoadUserControl(new AccommodationForm()));
            AddSidebarButton("📅 My Schedule", 270, (s, e) => LoadUserControl(new ParticipantScheduleForm()));
            AddSidebarButton("🏆 Results / Leaderboard", 330, (s, e) => LoadUserControl(new LeaderboardForm()));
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
            uc.Margin = new Padding(20, 20, 20, 20);  // Optional padding
            mainPanel.Controls.Add(uc);
        }

        private void PartcipantDashboard_Load(object sender, EventArgs e)
        {

        }
    }
}
