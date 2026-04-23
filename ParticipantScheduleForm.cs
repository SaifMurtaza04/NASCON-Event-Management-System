using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Guna.UI2.WinForms;

namespace nascon
{
    public partial class ParticipantScheduleForm : UserControl
    {
        private string connectionString = "Data Source=DESKTOP-1RG1AL0\\SQLEXPRESS;Database=nascon;Integrated Security=True";
        private Guna2DataGridView dgvSchedule;
        public ParticipantScheduleForm()
        {
            InitializeComponent();
            SetupUI();
            LoadSchedule(CurrentUser.UserID);
        }
        private void SetupUI()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.White;

            Label lblTitle = new Label
            {
                Text = "📅 My Event Schedule",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };
            this.Controls.Add(lblTitle);

            dgvSchedule = new Guna2DataGridView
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
            this.Controls.Add(dgvSchedule);
        }

        private void LoadSchedule(int userId)
        {
            string query = @"
        SELECT 
            E.EventName,
            E.Category,
            FORMAT(E.Date, 'yyyy-MM-dd hh:mm tt') AS ScheduledDate,
            V.VenueName,
            ER.TeamName,
            CASE 
                WHEN ER.ParticipantID = @UserID THEN 'Individual'
                ELSE 'Team'
            END AS RegistrationType
        FROM EventRegistrations ER
        INNER JOIN Events E ON ER.EventID = E.EventID
        INNER JOIN Venues V ON E.VenueID = V.VenueID
        LEFT JOIN TeamMembers TM ON ER.RegistrationID = TM.RegistrationID
        WHERE 
            (ER.ParticipantID = @UserID) 
            OR 
            (TM.ParticipantID = @UserID)
        GROUP BY 
            E.EventName, E.Category, E.Date, V.VenueName, ER.TeamName, ER.ParticipantID, ER.RegistrationID
        ORDER BY E.Date";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand.Parameters.AddWithValue("@UserID", userId);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvSchedule.DataSource = dt;
            }
        }

        private void ParticipantScheduleForm_Load(object sender, EventArgs e)
        {

        }
    }
}
