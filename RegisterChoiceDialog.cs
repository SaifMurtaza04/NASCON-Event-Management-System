using System;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace nascon
{
    public partial class RegisterChoiceDialog : Form
    {
        private Label lblEventName;
        private Guna2Button btnIndividual;
        private Guna2Button btnTeam;
        private int eventId;

        // Property to hold the selected registration option
        public string SelectedOption { get; private set; }

        public RegisterChoiceDialog(int eventId, string eventName)
        {
            this.eventId = eventId; // Store eventId
            InitializeComponent();
            SetupUI(eventName); // Call SetupUI to initialize controls
        }

        private void SetupUI(string eventName)
        {
            // Set up form properties
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(300, 200);
            this.Text = "Register Choice";

            // Initialize and configure the label
            lblEventName = new Label();
            lblEventName.Text = "Event: " + eventName;
            lblEventName.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            lblEventName.Size = new Size(260, 30);
            lblEventName.Location = new Point(12, 9);
            lblEventName.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblEventName);

            // Initialize and configure the Individual button
            btnIndividual = new Guna2Button();
            btnIndividual.Text = "Register as Individual";
            btnIndividual.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnIndividual.FillColor = Color.FromArgb(72, 133, 255); // Blue color
            btnIndividual.Size = new Size(260, 40);
            btnIndividual.Location = new Point(12, 50);
            btnIndividual.Click += new EventHandler(btnIndividual_Click);
            this.Controls.Add(btnIndividual);

            // Initialize and configure the Team button
            btnTeam = new Guna2Button();
            btnTeam.Text = "Register as Team";
            btnTeam.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnTeam.FillColor = Color.FromArgb(72, 133, 255); // Blue color
            btnTeam.Size = new Size(260, 40);
            btnTeam.Location = new Point(12, 100);
            btnTeam.Click += new EventHandler(btnTeam_Click);
            this.Controls.Add(btnTeam);
        }

        private void btnIndividual_Click(object sender, EventArgs e)
        {
            SelectedOption = "Individual"; // Set the selected option to "Individual"
            this.DialogResult = DialogResult.OK; // Set the dialog result to OK
            this.Close(); // Close the form after selection
        }

        private void btnTeam_Click(object sender, EventArgs e)
        {
            SelectedOption = "Team"; // Set the selected option to "Team"
            this.DialogResult = DialogResult.OK; // Set the dialog result to OK
            this.Close(); // Close the form after selection
        }

        // Optional: Handling form closing if user clicks the close button
        private void RegisterChoiceDialog_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (this.DialogResult != DialogResult.OK)
            {
                // If DialogResult is not set, set it to Cancel (can be customized)
                this.DialogResult = DialogResult.Cancel;
            }
        }
    }
}
