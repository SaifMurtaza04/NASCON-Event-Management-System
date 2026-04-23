using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace nascon
{
    public partial class LeaderboardForm : UserControl
    {
        private string connectionString = "Data Source=DESKTOP-1RG1AL0\\SQLEXPRESS;Database=nascon;Integrated Security=True";
        private Guna.UI2.WinForms.Guna2DataGridView dgvLeaderboard;

        // Assume we have a way to get the current user's ID, e.g., CurrentUser.UserID
        private int currentUserID = CurrentUser.UserID;

        public LeaderboardForm()
        {
            InitializeComponent();
            SetupUI();
            LoadLeaderboard();
        }

        private void SetupUI()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.White;

            // DataGridView for displaying leaderboard
            dgvLeaderboard = new Guna.UI2.WinForms.Guna2DataGridView
            {
                Location = new Point(20, 60),
                Size = new Size(750, 300),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ThemeStyle = {
                    AlternatingRowsStyle = { BackColor = Color.White },
                    HeaderStyle = {
                        BackColor = Color.FromArgb(100, 88, 255),
                        ForeColor = Color.White,
                        Font = new Font("Segoe UI", 10, FontStyle.Bold)
                    },
                    RowsStyle = {
                        BackColor = Color.White,
                        ForeColor = Color.Black,
                        Font = new Font("Segoe UI", 10)
                    }
                }
            };
            this.Controls.Add(dgvLeaderboard);
        }

        // Load leaderboard for all events user is registered for (as individual or team)
        private void LoadLeaderboard()
        {
            string query = @"
                SELECT 
                    E.EventName,
                    CASE 
                        WHEN ER.TeamName IS NULL THEN U.Username -- Individual participant
                        ELSE ER.TeamName -- Team participant
                    END AS Participant,
                    SUM(ES.Score) AS TotalScore
                FROM EventScores ES
                INNER JOIN EventRegistrations ER ON ES.RegistrationID = ER.RegistrationID
                INNER JOIN Users U ON ER.ParticipantID = U.UserID
                INNER JOIN Events E ON ER.EventID = E.EventID
                LEFT JOIN TeamMembers TM ON ER.RegistrationID = TM.RegistrationID
                WHERE ER.ParticipantID = @UserID OR TM.ParticipantID = @UserID
                GROUP BY E.EventName, ER.TeamName, U.Username
                ORDER BY E.EventName, TotalScore DESC";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand.Parameters.AddWithValue("@UserID", currentUserID);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvLeaderboard.DataSource = dt;
            }
        }
    }
}
