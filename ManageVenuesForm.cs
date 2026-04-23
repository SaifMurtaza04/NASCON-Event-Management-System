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
    public partial class ManageVenuesForm : UserControl
    {
        private string connectionString = "Data Source=DESKTOP-1RG1AL0\\SQLEXPRESS;Database=nascon;Integrated Security=True";

        private Guna2TextBox txtSearch;
        private Guna2Button btnSearch, btnEdit, btnDelete, btnRefresh;
        private Guna2DataGridView dgvVenues;
        public ManageVenuesForm()
        {
            InitializeComponent();
            BuildUI();
            LoadVenues();

        }
        private void BuildUI()
        {
            // Search Box
            txtSearch = new Guna2TextBox
            {
                PlaceholderText = "Enter Venue Name",
                Location = new System.Drawing.Point(20, 20),
                Width = 200
            };

            btnSearch = new Guna2Button
            {
                Text = "Search",
                Location = new System.Drawing.Point(350, 20)
            };
            btnSearch.Click += (s, e) => SearchVenue(txtSearch.Text);

            // Buttons
            btnEdit = new Guna2Button
            {
                Text = "Edit Selected",
                Location = new System.Drawing.Point(20, 400),
                Width = 200
            };
            btnEdit.Click += (s, e) => EditSelectedVenue();

            btnDelete = new Guna2Button
            {
                Text = "Delete Selected",
                Location = new System.Drawing.Point(285, 400),
                Width = 200
            };
            btnDelete.Click += (s, e) => DeleteSelectedVenue();

            btnRefresh = new Guna2Button
            {
                Text = "Refresh",
                Location = new System.Drawing.Point(550, 400),
                Width = 200
            };
            btnRefresh.Click += (s, e) => LoadVenues();

            // Data Grid View
            dgvVenues = new Guna2DataGridView
            {
                Name = "dgvVenues",
                Location = new System.Drawing.Point(20, 70),
                Size = new System.Drawing.Size(740, 310),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            Controls.AddRange(new Control[] { txtSearch, btnSearch, btnEdit, btnDelete, btnRefresh, dgvVenues });
        }

        private void LoadVenues()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Venues", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvVenues.DataSource = dt;
            }
        }

        private void SearchVenue(string venueName)
        {
            if (string.IsNullOrWhiteSpace(venueName))
            {
                MessageBox.Show("Please enter a venue name to search.");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Venues WHERE VenueName LIKE @name", con);
                da.SelectCommand.Parameters.AddWithValue("@name", "%" + venueName + "%");
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvVenues.DataSource = dt;
            }
        }

        private void EditSelectedVenue()
        {
            if (dgvVenues.SelectedRows.Count > 0)
            {
                int venueId = Convert.ToInt32(dgvVenues.SelectedRows[0].Cells["VenueID"].Value);
                string name = dgvVenues.SelectedRows[0].Cells["VenueName"].Value.ToString();
                int capacity = Convert.ToInt32(dgvVenues.SelectedRows[0].Cells["Capacity"].Value);

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(@"
                        UPDATE Venues
                        SET VenueName = @name, Capacity = @capacity
                        WHERE VenueID = @id", con);

                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@capacity", capacity);
                    cmd.Parameters.AddWithValue("@id", venueId);
                    cmd.ExecuteNonQuery();
                }

                LoadVenues();
                MessageBox.Show("Venue updated successfully.");
            }
            else
            {
                MessageBox.Show("Please select a venue to edit.");
            }
        }

        private void DeleteSelectedVenue()
        {
            if (dgvVenues.SelectedRows.Count > 0)
            {
                int venueId = Convert.ToInt32(dgvVenues.SelectedRows[0].Cells["VenueID"].Value);

                DialogResult result = MessageBox.Show(
                    "Deleting this venue will also delete all associated events, registrations, scores, and judges. Continue?",
                    "Confirm Deletion",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        con.Open();

                        // Transaction to ensure atomic operation (all or nothing)
                        using (SqlTransaction transaction = con.BeginTransaction())
                        {
                            try
                            {
                                // 1. Delete EventScores linked to registrations of events at this venue
                                SqlCommand deleteScores = new SqlCommand(@"
                            DELETE FROM EventScores
                            WHERE RegistrationID IN (
                                SELECT RegistrationID
                                FROM EventRegistrations
                                WHERE EventID IN (
                                    SELECT EventID FROM Events WHERE VenueID = @venueId
                                )
                            )", con, transaction);
                                deleteScores.Parameters.AddWithValue("@venueId", venueId);
                                deleteScores.ExecuteNonQuery();

                                // 2. Delete EventRegistrations for those events
                                SqlCommand deleteRegs = new SqlCommand(@"
                            DELETE FROM EventRegistrations
                            WHERE EventID IN (
                                SELECT EventID FROM Events WHERE VenueID = @venueId
                            )", con, transaction);
                                deleteRegs.Parameters.AddWithValue("@venueId", venueId);
                                deleteRegs.ExecuteNonQuery();

                                // 3. Delete EventJudges for those events
                                SqlCommand deleteJudges = new SqlCommand(@"
                            DELETE FROM EventJudges
                            WHERE EventID IN (
                                SELECT EventID FROM Events WHERE VenueID = @venueId
                            )", con, transaction);
                                deleteJudges.Parameters.AddWithValue("@venueId", venueId);
                                deleteJudges.ExecuteNonQuery();

                                // 4. Delete Events for the venue
                                SqlCommand deleteEvents = new SqlCommand(@"
                            DELETE FROM Events WHERE VenueID = @venueId", con, transaction);
                                deleteEvents.Parameters.AddWithValue("@venueId", venueId);
                                deleteEvents.ExecuteNonQuery();

                                // 5. Delete the Venue
                                SqlCommand deleteVenue = new SqlCommand(@"
                            DELETE FROM Venues WHERE VenueID = @venueId", con, transaction);
                                deleteVenue.Parameters.AddWithValue("@venueId", venueId);
                                deleteVenue.ExecuteNonQuery();

                                // Commit transaction if all commands execute successfully
                                transaction.Commit();
                            }
                            catch (Exception ex)
                            {
                                // Rollback if any error occurs
                                transaction.Rollback();
                                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }

                    LoadVenues(); // Refresh the venue list
                    MessageBox.Show("Venue, events, registrations, scores, and judges deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Please select a venue to delete.");
            }
        }





        private void ManageVenuesForm_Load(object sender, EventArgs e)
        {

        }

        private void ManageVenuesForm_Load_1(object sender, EventArgs e)
        {

        }
    }
}
