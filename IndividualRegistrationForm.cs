using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using System.Data.SqlClient;


namespace nascon
{
    public partial class IndividualRegistrationForm : UserControl
    {
        string connectionString = "Data Source=DESKTOP-1RG1AL0\\SQLEXPRESS;Database=nascon;Integrated Security=True";
        private int eventId;

        // Guna UI Components
        private Label eventLabel;
        private Guna2Button registerBtn;
        private Guna2Button backButton;

        public IndividualRegistrationForm(int eventId)
        {
            this.eventId = eventId;
            InitializeComponent();
            SetupUI();
            Load += IndividualRegistrationForm_Load;
        }

        private void IndividualRegistrationForm_Load(object sender, EventArgs e)
        {
            eventLabel.Text = $"Registering for Event ID: {eventId}";
        }
        private void SetupUI()
        {
            this.BackColor = Color.White;
            this.Dock = DockStyle.Fill;

            eventLabel = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(30, 30),
                AutoSize = true
            };

            registerBtn = new Guna2Button
            {
                Text = "Register",
                Size = new Size(150, 40),
                Location = new Point(30, 90),
                Font = new Font("Segoe UI", 10),
                FillColor = Color.SeaGreen,
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            registerBtn.Click += registerBtn_Click;

            backButton = new Guna2Button
            {
                Text = "⬅ Back",
                Size = new Size(100, 35),
                Location = new Point(30, 150),
                Font = new Font("Segoe UI", 10),
                FillColor = Color.Gray,
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            backButton.Click += backButton_Click;

            Controls.Add(eventLabel);
            Controls.Add(registerBtn);
            Controls.Add(backButton);
        }

        private void registerBtn_Click(object sender, EventArgs e)
        {
            int participantId = CurrentUser.UserID;

            if (participantId <= 0)
            {
                MessageBox.Show("Please log in first before registering.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();

                    // Check if already registered
                    string checkQuery = "SELECT COUNT(*) FROM EventRegistrations WHERE EventID = @eventId AND ParticipantID = @participantId";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                    checkCmd.Parameters.AddWithValue("@eventId", eventId);
                    checkCmd.Parameters.AddWithValue("@participantId", participantId);

                    int existingCount = (int)checkCmd.ExecuteScalar();

                    if (existingCount > 0)
                    {
                        MessageBox.Show("You are already registered for this event.", "Already Registered", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Register user
                    string regQuery = "INSERT INTO EventRegistrations (EventID, ParticipantID, TeamName) " +
                                      "VALUES (@eventId, @participantId, NULL); SELECT SCOPE_IDENTITY();";
                    SqlCommand regCmd = new SqlCommand(regQuery, con);
                    regCmd.Parameters.AddWithValue("@eventId", eventId);
                    regCmd.Parameters.AddWithValue("@participantId", participantId);

                    int registrationId = Convert.ToInt32(regCmd.ExecuteScalar());

                    // Get Registration Fee from Events
                    string feeQuery = "SELECT RegistrationFee FROM Events WHERE EventID = @eventId";
                    SqlCommand feeCmd = new SqlCommand(feeQuery, con);
                    feeCmd.Parameters.AddWithValue("@eventId", eventId);

                    decimal feeAmount = Convert.ToDecimal(feeCmd.ExecuteScalar());

                    // Insert Payment Entry
                    string paymentQuery = @"INSERT INTO Payments (UserID, EventID, Amount, PaymentType, Status) 
                        VALUES (@userId, @eventId, @amount, 'Registration', 'Pending')";
                    SqlCommand paymentCmd = new SqlCommand(paymentQuery, con);
                    paymentCmd.Parameters.AddWithValue("@userId", participantId);
                    paymentCmd.Parameters.AddWithValue("@eventId", eventId);
                    paymentCmd.Parameters.AddWithValue("@amount", feeAmount);


                    paymentCmd.ExecuteNonQuery();

                    MessageBox.Show("You have been successfully registered as an individual! Payment added to your profile.",
                                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Registration failed.\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }




        private void backButton_Click(object sender, EventArgs e)
        {
            Control parent = this.Parent;
            if (parent != null)
            {
                parent.Controls.Clear();
                BrowseEventsForm browseEventsForm = new BrowseEventsForm();
                browseEventsForm.Dock = DockStyle.Fill;
                parent.Controls.Add(browseEventsForm);
            }
        }


    }
}
