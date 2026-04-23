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
    public partial class accomodation : UserControl
    {
        string connectionString = "Data Source=DESKTOP-1RG1AL0\\SQLEXPRESS;Database=nascon;Integrated Security=True";
        private Guna2DataGridView dgvAccommodation;
        private Guna2Button btnAdd, btnEdit, btnDelete;
        public accomodation()
        {
            InitializeComponent();
            BuildUI();
            LoadAccommodations();
        }
        private void BuildUI()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.White;

            dgvAccommodation = new Guna2DataGridView
            {
                Name = "dgvAccommodation",
                Location = new Point(20, 70),
                Size = new Size(1000, 600),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false
            };
            this.Controls.Add(dgvAccommodation);

            btnAdd = new Guna2Button
            {
                Text = "Add",
                Location = new Point(20, 20)
            };
            btnAdd.Click += (s, e) => ShowAddDialog();
            this.Controls.Add(btnAdd);

            btnEdit = new Guna2Button
            {
                Text = "Edit",
                Location = new Point(210, 20)
            };
            btnEdit.Click += (s, e) => EditSelected();
            this.Controls.Add(btnEdit);

            btnDelete = new Guna2Button
            {
                Text = "Delete",
                Location = new Point(400, 20)
            };
            btnDelete.Click += (s, e) => DeleteSelected();
            this.Controls.Add(btnDelete);
        }

        private void LoadAccommodations()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(@"SELECT A.*, U.FullName AS ParticipantName
                                                         FROM Accommodations A
                                                         JOIN Users U ON A.ParticipantID = U.UserID", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvAccommodation.DataSource = dt;
            }
        }

        private void ShowAddDialog()
        {
            Form form = new Form
            {
                Width = 400,
                Height = 400,
                Text = "Add Accommodation"
            };

            var txtParticipantId = new Guna2TextBox { PlaceholderText = "Participant ID", Top = 20, Left = 20, Width = 330 };
            var txtRoom = new Guna2TextBox { PlaceholderText = "Room Number", Top = 70, Left = 20, Width = 330 };
            var numPeople = new NumericUpDown { Top = 120, Left = 20, Width = 330, Minimum = 1, Maximum = 10 };
            var txtBudget = new Guna2TextBox { PlaceholderText = "Budget Category", Top = 170, Left = 20, Width = 330 };

            var btnSave = new Guna2Button { Text = "Save", Top = 230, Left = 20, Width = 330, Height = 40 };
            btnSave.Click += (s, e) =>
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"INSERT INTO Accommodations (ParticipantID, RoomNumber, NumberOfPeople, BudgetCategory)
                                     VALUES (@ParticipantID, @Room, @People, @Budget)";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ParticipantID", Convert.ToInt32(txtParticipantId.Text));
                        cmd.Parameters.AddWithValue("@Room", txtRoom.Text);
                        cmd.Parameters.AddWithValue("@People", numPeople.Value);
                        cmd.Parameters.AddWithValue("@Budget", txtBudget.Text);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                form.Close();
                LoadAccommodations();
                MessageBox.Show("Accommodation added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            form.Controls.AddRange(new Control[] { txtParticipantId, txtRoom, numPeople, txtBudget, btnSave });
            form.ShowDialog();
        }

        private void EditSelected()
        {
            if (dgvAccommodation.CurrentRow != null && !dgvAccommodation.CurrentRow.IsNewRow)
            {
                try
                {
                    int id = Convert.ToInt32(dgvAccommodation.CurrentRow.Cells["AccommodationID"].Value);
                    int pid = Convert.ToInt32(dgvAccommodation.CurrentRow.Cells["ParticipantID"].Value);
                    string room = dgvAccommodation.CurrentRow.Cells["RoomNumber"].Value?.ToString() ?? "";
                    int people = Convert.ToInt32(dgvAccommodation.CurrentRow.Cells["NumberOfPeople"].Value);
                    string budget = dgvAccommodation.CurrentRow.Cells["BudgetCategory"].Value?.ToString() ?? "";

                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        string query = @"UPDATE Accommodations 
                                         SET ParticipantID = @PID, RoomNumber = @Room, NumberOfPeople = @People, BudgetCategory = @Budget
                                         WHERE AccommodationID = @ID";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@ID", id);
                            cmd.Parameters.AddWithValue("@PID", pid);
                            cmd.Parameters.AddWithValue("@Room", room);
                            cmd.Parameters.AddWithValue("@People", people);
                            cmd.Parameters.AddWithValue("@Budget", budget);
                            con.Open();
                            cmd.ExecuteNonQuery();
                        }
                    }
                    LoadAccommodations();
                    MessageBox.Show("Accommodation updated.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void DeleteSelected()
        {
            if (dgvAccommodation.CurrentRow != null && !dgvAccommodation.CurrentRow.IsNewRow)
            {
                int id = Convert.ToInt32(dgvAccommodation.CurrentRow.Cells["AccommodationID"].Value);
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("DELETE FROM Accommodations WHERE AccommodationID = @ID", con);
                    cmd.Parameters.AddWithValue("@ID", id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                LoadAccommodations();
                MessageBox.Show("Accommodation deleted.");
            }
        }

        private void UC_ManageAccommodation_Load(object sender, EventArgs e)
        {
            LoadAccommodations();
        }
        private void accomodation_Load(object sender, EventArgs e)
        {

        }
    }
}
