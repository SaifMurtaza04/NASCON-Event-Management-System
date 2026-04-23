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
    public partial class TeamRegistrationForm : UserControl
    {
        string connectionString = "Data Source=DESKTOP-1RG1AL0\\SQLEXPRESS;Database=nascon;Integrated Security=True";
        private int eventId;

        private Label titleLabel;
        private Guna2TextBox teamNameTextBox;
        private Guna2TextBox memberUsernameTextBox;
        private Guna2Button addMemberButton;
        private ListBox membersListBox;
        private Guna2Button registerButton;
        private Guna2Button backButton;
        private List<string> usernames = new List<string>();
        public TeamRegistrationForm(int eventId)
        {
            this.eventId = eventId;
            InitializeComponent();
            SetupUI();
        }
        private void SetupUI()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.White;

            titleLabel = new Label
            {
                Text = $"Register Team for Event ID: {eventId}",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(30, 30),
                AutoSize = true
            };

            teamNameTextBox = new Guna2TextBox
            {
                PlaceholderText = "Enter Team Name",
                Location = new Point(30, 70),
                Width = 300
            };

            memberUsernameTextBox = new Guna2TextBox
            {
                PlaceholderText = "Enter participant username",
                Location = new Point(30, 120),
                Width = 200
            };

            addMemberButton = new Guna2Button
            {
                Text = "Add Member",
                Location = new Point(240, 120),
                Size = new Size(90, 30)
            };
            addMemberButton.Click += AddMemberButton_Click;

            membersListBox = new ListBox
            {
                Location = new Point(30, 160),
                Size = new Size(300, 100)
            };

            registerButton = new Guna2Button
            {
                Text = "Register Team",
                Location = new Point(30, 280),
                Size = new Size(150, 40),
                FillColor = Color.SeaGreen,
                ForeColor = Color.White
            };
            registerButton.Click += RegisterButton_Click;

            backButton = new Guna2Button
            {
                Text = "⬅ Back",
                Location = new Point(200, 280),
                Size = new Size(100, 40),
                FillColor = Color.Gray,
                ForeColor = Color.White
            };
            backButton.Click += BackButton_Click;

            Controls.AddRange(new Control[] {
                titleLabel, teamNameTextBox, memberUsernameTextBox,
                addMemberButton, membersListBox,
                registerButton, backButton
            });
        }

        private void AddMemberButton_Click(object sender, EventArgs e)
        {
            string username = memberUsernameTextBox.Text.Trim();
            if (!string.IsNullOrEmpty(username) && !usernames.Contains(username, StringComparer.OrdinalIgnoreCase))
            {
                usernames.Add(username);
                membersListBox.Items.Add(username);
                memberUsernameTextBox.Clear();
            }
            else
            {
                MessageBox.Show("Username is empty or already added.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void RegisterButton_Click(object sender, EventArgs e)
        {
            string teamName = teamNameTextBox.Text.Trim();
            if (string.IsNullOrEmpty(teamName) || usernames.Count == 0)
            {
                MessageBox.Show("Enter a team name and at least one member username.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlTransaction transaction = con.BeginTransaction();

                try
                {
                    List<int> participantIds = new List<int>();

                    // Add current user first
                    participantIds.Add(CurrentUser.UserID);

                    // Resolve usernames to UserIDs
                    foreach (string username in usernames)
                    {
                        SqlCommand getUserCmd = new SqlCommand(
                            "SELECT UserID FROM Users WHERE Username = @uname AND Role = 'Participant'", con, transaction);
                        getUserCmd.Parameters.AddWithValue("@uname", username);
                        object result = getUserCmd.ExecuteScalar();

                        if (result == null)
                            throw new Exception($"User '{username}' does not exist or is not a Participant.");

                        participantIds.Add(Convert.ToInt32(result));
                    }

                    // Check for duplicates in EventRegistrations (including TeamMembers)
                    foreach (int pid in participantIds)
                    {
                        SqlCommand checkCmd = new SqlCommand(
                            @"SELECT COUNT(*) FROM EventRegistrations er
                      LEFT JOIN TeamMembers tm ON er.RegistrationID = tm.RegistrationID
                      WHERE er.EventID = @eid AND (
                          (er.ParticipantID = @pid) OR 
                          (tm.ParticipantID = @pid)
                      )", con, transaction);
                        checkCmd.Parameters.AddWithValue("@eid", eventId);
                        checkCmd.Parameters.AddWithValue("@pid", pid);

                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (count > 0)
                            throw new Exception($"Participant ID {pid} is already registered for this event.");
                    }

                    // Insert into EventRegistrations
                    SqlCommand regCmd = new SqlCommand(
                        "INSERT INTO EventRegistrations (EventID, TeamName) OUTPUT INSERTED.RegistrationID VALUES (@eventId, @teamName)",
                        con, transaction);
                    regCmd.Parameters.AddWithValue("@eventId", eventId);
                    regCmd.Parameters.AddWithValue("@teamName", teamName);
                    int registrationId = Convert.ToInt32(regCmd.ExecuteScalar());

                    // Insert all members into TeamMembers
                    foreach (int pid in participantIds)
                    {
                        SqlCommand insertCmd = new SqlCommand(
                            "INSERT INTO TeamMembers (RegistrationID, ParticipantID) VALUES (@rid, @pid)", con, transaction);
                        insertCmd.Parameters.AddWithValue("@rid", registrationId);
                        insertCmd.Parameters.AddWithValue("@pid", pid);
                        insertCmd.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    MessageBox.Show("Team registered successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Team registration failed:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        // Helper method to check duplicate registration and insert into TeamMembers
        private void CheckAndInsertParticipant(SqlConnection con, SqlTransaction transaction, int registrationId, int participantId)
        {
            SqlCommand checkCmd = new SqlCommand(
                @"SELECT COUNT(*) FROM EventRegistrations er
          LEFT JOIN TeamMembers tm ON er.RegistrationID = tm.RegistrationID
          WHERE er.EventID = @eid AND (
                (er.ParticipantID = @pid) OR 
                (tm.ParticipantID = @pid)
            )", con, transaction);
            checkCmd.Parameters.AddWithValue("@eid", eventId);
            checkCmd.Parameters.AddWithValue("@pid", participantId);

            int count = Convert.ToInt32(checkCmd.ExecuteScalar());
            if (count > 0)
                throw new Exception($"Participant with ID {participantId} is already registered for this event.");

            SqlCommand insertCmd = new SqlCommand(
                "INSERT INTO TeamMembers (RegistrationID, ParticipantID) VALUES (@rid, @pid)", con, transaction);
            insertCmd.Parameters.AddWithValue("@rid", registrationId);
            insertCmd.Parameters.AddWithValue("@pid", participantId);
            insertCmd.ExecuteNonQuery();
        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            var browse = new BrowseEventsForm(); // Add arguments if required
            browse.Dock = DockStyle.Fill;

            Control parent = this.Parent;
            parent.Controls.Clear();
            parent.Controls.Add(browse);
        }

        private void TeamRegistrationForm_Load(object sender, EventArgs e)
        {

        }
    }
}
