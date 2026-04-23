using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using Guna.UI2.WinForms;

namespace nascon
{
    public partial class ViewScheduleControl : UserControl
    {
        private string connectionString = "Data Source=DESKTOP-1RG1AL0\\SQLEXPRESS;Database=nascon;Integrated Security=True";

        private Guna2TextBox txtSearch;
        private Guna2Button btnSearch, btnRefresh;
        private Guna2ComboBox cmbSort;
        private Guna2DataGridView dgvSchedule;
        public ViewScheduleControl()
        {
            InitializeComponent();
            BuildUI();
            LoadSchedule();

        }
        private void BuildUI()
        {
            // Search Box
            txtSearch = new Guna2TextBox
            {
                PlaceholderText = "Enter Event Name",
                Location = new System.Drawing.Point(20, 20),
                Width = 200
            };

            btnSearch = new Guna2Button
            {
                Text = "Search",
                Location = new System.Drawing.Point(240, 20),
                Width = 100
            };
            btnSearch.Click += (s, e) => SearchEvent(txtSearch.Text);

            // Sort ComboBox
            cmbSort = new Guna2ComboBox
            {
                Location = new System.Drawing.Point(360, 20),
                Width = 180,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbSort.Items.AddRange(new string[] { "Sort by Date (Ascending)", "Sort by Date (Descending)" });
            cmbSort.SelectedIndexChanged += (s, e) => SortSchedule(cmbSort.SelectedIndex);

            btnRefresh = new Guna2Button
            {
                Text = "Refresh",
                Location = new System.Drawing.Point(560, 20),
                Width = 100
            };
            btnRefresh.Click += (s, e) => LoadSchedule();

            dgvSchedule = new Guna2DataGridView
            {
                Name = "dgvSchedule",
                Location = new System.Drawing.Point(20, 70),
                Size = new System.Drawing.Size(740, 330),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true
            };

            Controls.AddRange(new Control[] { txtSearch, btnSearch, cmbSort, btnRefresh, dgvSchedule });
        }

        private void LoadSchedule(string queryOverride = null)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                // STEP 1: Auto-generate schedule from stored procedure
                using (SqlCommand cmd = new SqlCommand("AutoGenerateEventSchedule", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.ExecuteNonQuery();
                }

                // STEP 2: Load schedule
                string query = queryOverride ?? @"
            SELECT E.EventName, E.Date, V.VenueName
            FROM Events E
            INNER JOIN Venues V ON E.VenueID = V.VenueID
            ORDER BY E.Date ASC";

                using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvSchedule.DataSource = dt;
                }
            }
        }


        private void SearchEvent(string eventName)
        {
            if (string.IsNullOrWhiteSpace(eventName))
            {
                MessageBox.Show("Please enter an event name to search.");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT E.EventName, E.Date, V.VenueName
                    FROM Events E
                    INNER JOIN Venues V ON E.VenueID = V.VenueID
                    WHERE E.EventName LIKE @name
                    ORDER BY E.Date";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand.Parameters.AddWithValue("@name", "%" + eventName + "%");
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvSchedule.DataSource = dt;
            }
        }

        private void SortSchedule(int sortIndex)
        {
            string orderClause = sortIndex == 1 ? "DESC" : "ASC";
            string query = $@"
                SELECT E.EventName, E.Date, V.VenueName
                FROM Events E
                INNER JOIN Venues V ON E.VenueID = V.VenueID
                ORDER BY E.Date {orderClause}";

            LoadSchedule(query);
        }
        
        private void ViewScheduleControl_Load(object sender, EventArgs e)
        {

        }
    }
}
