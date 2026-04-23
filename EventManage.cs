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
    public partial class EventManage : UserControl
    {
        string connectionString = "Data Source=DESKTOP-1RG1AL0\\SQLEXPRESS;Database=nascon;Integrated Security=True";

        private Guna2TextBox txtSearch;
        private Guna2Button btnSearch, btnEdit, btnDelete, btnRefresh, btnAdd;
        private Guna2DataGridView dgvEvents;
        public EventManage()
        {
            InitializeComponent();
            BuildUI();
            LoadEvents();
        }
        private void BuildUI()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.White;

            // Search Box
            txtSearch = new Guna2TextBox
            {
                PlaceholderText = "Enter Event ID",
                Location = new Point(20, 20),
                Width = 200
            };

            btnSearch = new Guna2Button
            {
                Text = "Search",
                Location = new Point(240, 20),
                Width = 100
            };
            btnSearch.Click += (s, e) => SearchEvent(txtSearch.Text);

            btnAdd = new Guna2Button
            {
                Text = "Add Event",
                Location = new Point(360, 20),
                Width = 120
            };
            btnAdd.Click += (s, e) => LoadCreateEventForm();

            btnEdit = new Guna2Button
            {
                Text = "Edit Selected",
                Location = new Point(20, 400),
                Width = 200
            };
            btnEdit.Click += (s, e) => EditSelectedEvent();

            btnDelete = new Guna2Button
            {
                Text = "Delete Selected",
                Location = new Point(240, 400),
                Width = 200
            };
            btnDelete.Click += (s, e) => DeleteSelectedEvent();

            btnRefresh = new Guna2Button
            {
                Text = "Refresh",
                Location = new Point(460, 400),
                Width = 200
            };
            btnRefresh.Click += (s, e) => LoadEvents();

            dgvEvents = new Guna2DataGridView
            {
                Name = "dgvEvents",
                Location = new Point(20, 70),
                Size = new Size(1000, 300),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false
            };

            Controls.AddRange(new Control[] { txtSearch, btnSearch, btnAdd, btnEdit, btnDelete, btnRefresh, dgvEvents });
        }
        private void LoadCreateEventForm()
        {
            this.Controls.Clear();
            var createEvent = new CreateEventForm(); // Assumes createevent is a UserControl
            createEvent.Dock = DockStyle.Fill;
            this.Controls.Add(createEvent);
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

        private void ShowAddEventDialog()
        {
            Form form = new Form
            {
                Width = 400,
                Height = 500,
                Text = "Add New Event"
            };

            var txtName = new TextBox { PlaceholderText = "Event Name", Top = 20, Left = 20, Width = 330 };
            var txtDesc = new TextBox { PlaceholderText = "Description", Top = 60, Left = 20, Width = 330 };
            var txtCat = new TextBox { PlaceholderText = "Category", Top = 100, Left = 20, Width = 330 };
            var numMax = new NumericUpDown { Top = 140, Left = 20, Width = 330, Minimum = 1, Maximum = 1000 };
            var numFee = new NumericUpDown { Top = 180, Left = 20, Width = 330, DecimalPlaces = 2, Minimum = 0, Maximum = 100000 };
            var dtDate = new DateTimePicker { Top = 220, Left = 20, Width = 330 };
            var txtVenueId = new TextBox { PlaceholderText = "Venue ID", Top = 260, Left = 20, Width = 330 };
            var txtOrganizerId = new TextBox { PlaceholderText = "Organizer ID", Top = 300, Left = 20, Width = 330 };

            var btnSave = new Button { Text = "Save", Top = 350, Left = 20, Width = 330, Height = 40 };
            btnSave.Click += (s, e) =>
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"INSERT INTO Events 
                        (EventName, Description, Category, MaxParticipants, RegistrationFee, Date, VenueID, OrganizerID)
                        VALUES 
                        (@EventName, @Description, @Category, @MaxParticipants, @Fee, @Date, @VenueID, @OrganizerID)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@EventName", txtName.Text);
                        cmd.Parameters.AddWithValue("@Description", txtDesc.Text);
                        cmd.Parameters.AddWithValue("@Category", txtCat.Text);
                        cmd.Parameters.AddWithValue("@MaxParticipants", (int)numMax.Value);
                        cmd.Parameters.AddWithValue("@Fee", numFee.Value);
                        cmd.Parameters.AddWithValue("@Date", dtDate.Value);
                        cmd.Parameters.AddWithValue("@VenueID", Convert.ToInt32(txtVenueId.Text));
                        cmd.Parameters.AddWithValue("@OrganizerID", Convert.ToInt32(txtOrganizerId.Text));

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                form.Close();
                LoadEvents();
                MessageBox.Show("Event added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            form.Controls.AddRange(new Control[] { txtName, txtDesc, txtCat, numMax, numFee, dtDate, txtVenueId, txtOrganizerId, btnSave });
            form.ShowDialog();
        }

        private void EditSelectedEvent()
        {
            if (dgvEvents.CurrentRow != null && !dgvEvents.CurrentRow.IsNewRow)
            {
                try
                {
                    dgvEvents.EndEdit();

                    int eventId = Convert.ToInt32(dgvEvents.CurrentRow.Cells["EventID"].Value);
                    string eventName = dgvEvents.CurrentRow.Cells["EventName"].Value?.ToString() ?? "";
                    string description = dgvEvents.CurrentRow.Cells["Description"].Value?.ToString() ?? "";
                    string category = dgvEvents.CurrentRow.Cells["Category"].Value?.ToString() ?? "";
                    int maxParticipants = Convert.ToInt32(dgvEvents.CurrentRow.Cells["MaxParticipants"].Value ?? 0);
                    decimal fee = Convert.ToDecimal(dgvEvents.CurrentRow.Cells["RegistrationFee"].Value ?? 0);
                    DateTime date = Convert.ToDateTime(dgvEvents.CurrentRow.Cells["Date"].Value ?? DateTime.Now);

                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        SqlCommand cmd = new SqlCommand(@"
                        UPDATE Events 
                        SET EventName = @EventName, 
                            Description = @Description, 
                            Category = @Category, 
                            MaxParticipants = @MaxParticipants, 
                            RegistrationFee = @Fee,
                            Date = @Date
                        WHERE EventID = @EventID", con);

                        cmd.Parameters.AddWithValue("@EventID", eventId);
                        cmd.Parameters.AddWithValue("@EventName", eventName);
                        cmd.Parameters.AddWithValue("@Description", description);
                        cmd.Parameters.AddWithValue("@Category", category);
                        cmd.Parameters.AddWithValue("@MaxParticipants", maxParticipants);
                        cmd.Parameters.AddWithValue("@Fee", fee);
                        cmd.Parameters.AddWithValue("@Date", date);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Event updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadEvents();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error while editing: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select a valid event row to edit.", "No Row Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void DeleteSelectedEvent()
        {
            if (dgvEvents.CurrentRow != null && !dgvEvents.CurrentRow.IsNewRow)
            {
                int eventId = Convert.ToInt32(dgvEvents.CurrentRow.Cells["EventID"].Value);
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM Events WHERE EventID = @EventID", con);
                    cmd.Parameters.AddWithValue("@EventID", eventId);
                    cmd.ExecuteNonQuery();
                }
                LoadEvents();
                MessageBox.Show("Event deleted successfully.");
            }
            else
            {
                MessageBox.Show("Please select an event to delete.");
            }
        }
        private void EventManage_Load(object sender, EventArgs e)
        {

        }
    }
}
