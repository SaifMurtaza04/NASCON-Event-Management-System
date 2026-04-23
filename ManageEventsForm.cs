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
    public partial class ManageEventsForm : UserControl
    {
        private string connectionString = "Data Source=DESKTOP-1RG1AL0\\SQLEXPRESS;Database=nascon;Integrated Security=True";

        private Guna2TextBox txtSearch;
        private Guna2Button btnSearch, btnEdit, btnDelete, btnRefresh ;
        private Guna2DataGridView dgvEvents;

        public ManageEventsForm()
        {
            InitializeComponent();
            BuildUI();
            LoadEvents();  // Calling LoadGrid to initialize the 'dgv' DataGridView.
        }
        private void BuildUI()
        {
            // Search Box
            txtSearch = new Guna2TextBox
            {
                PlaceholderText = "Enter Event ID",
                Location = new System.Drawing.Point(20, 20),
                Width = 200
            };

            btnSearch = new Guna2Button
            {
                Text = "Search",
                Location = new System.Drawing.Point(350, 20)
            };
            btnSearch.Click += (s, e) => SearchEvent(txtSearch.Text);

            // Buttons
            btnEdit = new Guna2Button
            {
                Text = "Edit Selected",
                Location = new System.Drawing.Point(20, 400),
                Width = 200

            };
            btnEdit.Click += (s, e) => EditSelectedEvent();

            btnDelete = new Guna2Button
            {
                Text = "Delete Selected",
                Location = new System.Drawing.Point(285, 400),
                Width = 200

            };
            btnDelete.Click += (s, e) => DeleteSelectedEvent();
            

            btnRefresh = new Guna2Button
            {
                Text = "Refresh",
                Location = new System.Drawing.Point(550, 400),
                Width = 200
            };
            btnRefresh.Click += (s, e) => LoadEvents();

            // Data Grid View
            dgvEvents = new Guna2DataGridView
            {
                Name = "dgvEvents",
                Location = new System.Drawing.Point(20, 70),
                Size = new System.Drawing.Size(740, 350),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            Controls.AddRange(new Control[] { txtSearch, btnSearch, btnEdit, btnDelete, btnRefresh, dgvEvents });
        }

        private void LoadEvents()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Events", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvEvents.DataSource = dt;
            }
        }

        private void SearchEvent(string eventId)
        {
            if (!int.TryParse(eventId, out int id))
            {
                MessageBox.Show("Please enter a valid numeric Event ID.");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Events WHERE EventID = @id", con);
                da.SelectCommand.Parameters.AddWithValue("@id", id);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvEvents.DataSource = dt;
            }
        }

        private void DeleteSelectedEvent()
        {
            if (dgvEvents.SelectedRows.Count > 0)
            {
                int eventId = Convert.ToInt32(dgvEvents.SelectedRows[0].Cells["EventID"].Value);

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    SqlCommand cmd1 = new SqlCommand("DELETE FROM EventRegistrations WHERE EventID = @EventID", con);
                    cmd1.Parameters.AddWithValue("@EventID", eventId);
                    cmd1.ExecuteNonQuery();

                    SqlCommand cmd2 = new SqlCommand("DELETE FROM Events WHERE EventID = @EventID", con);
                    cmd2.Parameters.AddWithValue("@EventID", eventId);
                    cmd2.ExecuteNonQuery();
                }

                LoadEvents();
                MessageBox.Show("Event deleted successfully.");
            }
            else
            {
                MessageBox.Show("Please select an event to delete.");
            }
        }

        private void EditSelectedEvent()
        {
            if (dgvEvents.SelectedRows.Count > 0)
            {
                int eventId = Convert.ToInt32(dgvEvents.SelectedRows[0].Cells["EventID"].Value);
                string name = dgvEvents.SelectedRows[0].Cells["EventName"].Value.ToString();
                string desc = dgvEvents.SelectedRows[0].Cells["Description"].Value.ToString();
                int max = Convert.ToInt32(dgvEvents.SelectedRows[0].Cells["MaxParticipants"].Value);
                decimal fee = Convert.ToDecimal(dgvEvents.SelectedRows[0].Cells["RegistrationFee"].Value);
                string category = dgvEvents.SelectedRows[0].Cells["Category"].Value.ToString();

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(@"
                        UPDATE Events
                        SET EventName = @name, Description = @desc, MaxParticipants = @max,
                            RegistrationFee = @fee, Category = @cat
                        WHERE EventID = @id", con);

                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@desc", desc);
                    cmd.Parameters.AddWithValue("@max", max);
                    cmd.Parameters.AddWithValue("@fee", fee);
                    cmd.Parameters.AddWithValue("@cat", category);
                    cmd.Parameters.AddWithValue("@id", eventId);
                    cmd.ExecuteNonQuery();
                }

                LoadEvents();
                MessageBox.Show("Event updated successfully.");
            }
            else
            {
                MessageBox.Show("Please select an event to edit.");
            }
        }

        private void ManageEventsForm_Load(object sender, EventArgs e)
        {
            // This event is currently empty, but if needed, you can use it for form load logic.
        }

        private void ManageEventsForm_Load_1(object sender, EventArgs e)
        {
            // Duplicate empty load handler, you can remove this if not needed.
        }
    }
}
