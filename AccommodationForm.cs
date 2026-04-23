using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Guna.UI2.WinForms;

namespace nascon
{
    public partial class AccommodationForm : UserControl
    {
        private string connectionString = "Data Source=DESKTOP-1RG1AL0\\SQLEXPRESS;Database=nascon;Integrated Security=True";
        private Guna2DataGridView dgvAccommodations;
        private Guna2ComboBox cmbBudgetCategory;
        private Guna2TextBox txtNumPeople;
        private Guna2Button btnRequest;

        public AccommodationForm()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.White;

            Label titleLabel = new Label
            {
                Text = "🛏️ Request Accommodation",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };
            this.Controls.Add(titleLabel);

            Label lblNumPeople = new Label
            {
                Text = "Number of People:",
                Location = new Point(20, 80),
                AutoSize = true
            };
            this.Controls.Add(lblNumPeople);

            txtNumPeople = new Guna2TextBox
            {
                Location = new Point(160, 75),
                Width = 150,
                PlaceholderText = "Enter number"
            };
            this.Controls.Add(txtNumPeople);

            Label lblBudget = new Label
            {
                Text = "Budget Category:",
                Location = new Point(340, 80),
                AutoSize = true
            };
            this.Controls.Add(lblBudget);

            cmbBudgetCategory = new Guna2ComboBox
            {
                Location = new Point(470, 75),
                Width = 150,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbBudgetCategory.Items.AddRange(new string[] { "Economy", "Standard", "Deluxe" });
            this.Controls.Add(cmbBudgetCategory);

            btnRequest = new Guna2Button
            {
                Text = "Request Accommodation",
                Location = new Point(640, 75),
                Width = 180,
                Height = 36,
                BorderRadius = 10,
                FillColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White
            };
            btnRequest.Click += BtnRequest_Click;
            this.Controls.Add(btnRequest);

            dgvAccommodations = new Guna2DataGridView
            {
                Location = new Point(20, 130),
                Size = new Size(800, 320),
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ThemeStyle = {
                    AlternatingRowsStyle = { BackColor = Color.White },
                    HeaderStyle = {
                        BackColor = Color.FromArgb(0, 120, 215),
                        ForeColor = Color.White,
                        Font = new Font("Segoe UI", 10, FontStyle.Bold),
                        Height = 30
                    },
                    RowsStyle = {
                        BackColor = Color.White,
                        ForeColor = Color.Black,
                        SelectionBackColor = Color.FromArgb(0, 120, 215),
                        SelectionForeColor = Color.White
                    }
                }
            };
            this.Controls.Add(dgvAccommodations);
        }

        private void BtnRequest_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtNumPeople.Text, out int numPeople) || numPeople <= 0)
            {
                MessageBox.Show("Please enter a valid number of people.");
                return;
            }

            if (cmbBudgetCategory.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a budget category.");
                return;
            }

            string budget = cmbBudgetCategory.SelectedItem.ToString();
            int participantId = CurrentUser.UserID;

            AssignAccommodation(participantId, numPeople, budget);
            LoadAccommodations(participantId);
        }

        private void AssignAccommodation(int participantId, int numberOfPeople, string budgetCategory)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string roomQuery = @"
                    SELECT TOP 1 RoomNumber FROM Rooms
                    WHERE Capacity >= @NumberOfPeople AND BudgetCategory = @BudgetCategory AND IsOccupied = 0
                    ORDER BY Capacity ASC";

                SqlCommand roomCmd = new SqlCommand(roomQuery, con);
                roomCmd.Parameters.AddWithValue("@NumberOfPeople", numberOfPeople);
                roomCmd.Parameters.AddWithValue("@BudgetCategory", budgetCategory);

                object roomObj = roomCmd.ExecuteScalar();

                if (roomObj != null)
                {
                    string roomNumber = roomObj.ToString();

                    string insertQuery = @"
                        INSERT INTO Accommodations (ParticipantID, RoomNumber, NumberOfPeople, BudgetCategory)
                        VALUES (@ParticipantID, @RoomNumber, @NumberOfPeople, @BudgetCategory)";

                    SqlCommand insertCmd = new SqlCommand(insertQuery, con);
                    insertCmd.Parameters.AddWithValue("@ParticipantID", participantId);
                    insertCmd.Parameters.AddWithValue("@RoomNumber", roomNumber);
                    insertCmd.Parameters.AddWithValue("@NumberOfPeople", numberOfPeople);
                    insertCmd.Parameters.AddWithValue("@BudgetCategory", budgetCategory);
                    insertCmd.ExecuteNonQuery();

                    SqlCommand updateCmd = new SqlCommand("UPDATE Rooms SET IsOccupied = 1 WHERE RoomNumber = @RoomNumber", con);
                    updateCmd.Parameters.AddWithValue("@RoomNumber", roomNumber);
                    updateCmd.ExecuteNonQuery();

                    MessageBox.Show($"Room {roomNumber} assigned successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("No available rooms match your criteria.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void LoadAccommodations(int participantId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT RoomNumber, NumberOfPeople, BudgetCategory
                    FROM Accommodations
                    WHERE ParticipantID = @ParticipantID";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand.Parameters.AddWithValue("@ParticipantID", participantId);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvAccommodations.DataSource = dt;
            }
        }

        private void AccommodationForm_Load(object sender, EventArgs e)
        {
            LoadAccommodations(CurrentUser.UserID);
        }
    }
}
