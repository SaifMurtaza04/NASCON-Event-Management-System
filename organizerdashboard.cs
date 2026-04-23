using System;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace nascon
{
    public partial class organizerdashboard : Form
    {
        private Guna2Panel sidePanel;
        private Panel mainPanel;

        public organizerdashboard()
        {
            InitializeComponent();
            SetupUI(); // Set up sidebar and panel layout
        }

        // Optional load event
        private void organizerdashboard_Load(object sender, EventArgs e) { }

        private void SetupUI()
        {
            // Form settings
            this.Text = "Organizer Dashboard";
            this.Size = new System.Drawing.Size(1000, 700);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Main Content Panel (add this first!)
            mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = System.Drawing.Color.White
            };
            this.Controls.Add(mainPanel); // Add first

            // Left Sidebar
            sidePanel = new Guna2Panel
            {
                Size = new System.Drawing.Size(180, 500),
                Dock = DockStyle.Left,
                FillColor = System.Drawing.Color.FromArgb(36, 45, 60)
            };
            this.Controls.Add(sidePanel); // Add second — to ensure it overlays properly

            // Sidebar Buttons
            AddSidebarButton("📝 Create Event", 30, (s, e) => LoadUserControl(new CreateEventForm()));
            AddSidebarButton("📋 Manage Events", 90, (s, e) => LoadUserControl(new ManageEventsForm()));
            AddSidebarButton("🏛️ Manage Venues", 150, (s, e) => LoadUserControl(new ManageVenuesForm()));
            AddSidebarButton("📅 View Schedule", 210, (s, e) => LoadUserControl(new ViewScheduleControl()));
            AddSidebarButton("📅 View Reports", 270, (s, e) => LoadUserControl(new viewreports()));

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
            uc.Margin = new Padding(20, 20, 20, 20);  // Optional
            mainPanel.Controls.Add(uc);
        }
    }
}
