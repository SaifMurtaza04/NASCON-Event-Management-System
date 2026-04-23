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
using Microsoft.Data.SqlClient;
namespace nascon
{
    public partial class MyRegistrationsForm : UserControl
    {
        private Guna2DataGridView dgvMyRegistrations;

        private string connectionString = "Data Source=DESKTOP-1RG1AL0\\SQLEXPRESS;Database=nascon;Integrated Security=True";

        public MyRegistrationsForm()
        {
            InitializeComponent();
            BuildUI();
            LoadMyRegistrations();
        }

        private void BuildUI()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.White;

            Label titleLabel = new Label
            {
                Text = "📋 My Registered Events",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };
            this.Controls.Add(titleLabel);

            dgvMyRegistrations = new Guna2DataGridView
            {
                Name = "dgvMyRegistrations",
                Location = new Point(20, 60),
                Size = new Size(900, 400),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BorderStyle = BorderStyle.Fixed3D
            };

            this.Controls.Add(dgvMyRegistrations);
        }

        private void LoadMyRegistrations()
        {
            int userId = CurrentUser.UserID; // Use your session's current user ID

            string query = @"
                SELECT DISTINCT
    E.EventName,
    E.Category,
    FORMAT(E.Date, 'yyyy-MM-dd HH:mm') AS DateTime,
    ER.RegistrationType,
    ISNULL(ER.TeamName, 'Individual') AS TeamName,
    E.Date  
FROM EventRegistrations ER
INNER JOIN Events E ON ER.EventID = E.EventID
LEFT JOIN TeamMembers TM ON ER.RegistrationID = TM.RegistrationID
WHERE 
    ER.ParticipantID = @UserID OR TM.ParticipantID = @UserID
ORDER BY E.Date DESC;

            ";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand.Parameters.AddWithValue("@UserID", userId);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvMyRegistrations.DataSource = dt;
            }
        }

        private void MyRegistrationsForm_Load(object sender, EventArgs e)
        {
            LoadMyRegistrations(); // Optional in case you want to refresh on load
        }
    }
}
