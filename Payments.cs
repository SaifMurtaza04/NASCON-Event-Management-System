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
    public partial class Payments : UserControl
    {
        string connectionString = "Data Source=DESKTOP-1RG1AL0\\SQLEXPRESS;Database=nascon;Integrated Security=True";

        private Guna2DataGridView dgvPayments;
        private Guna2Button btnAdd, btnDelete;

        public Payments()
        {
            InitializeComponent(); BuildUI();
            LoadPayments();
        }

        private void BuildUI()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.White;

            dgvPayments = new Guna2DataGridView
            {
                Name = "dgvPayments",
                Location = new Point(20, 70),
                Size = new Size(1000, 600),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false
            };
            this.Controls.Add(dgvPayments);

            btnAdd = new Guna2Button
            {
                Text = "Add Payment",
                Location = new Point(20, 20)
            };
            btnAdd.Click += (s, e) => ShowAddDialog();
            this.Controls.Add(btnAdd);

            btnDelete = new Guna2Button
            {
                Text = "Delete",
                Location = new Point(210, 20)
            };
            btnDelete.Click += (s, e) => DeleteSelected();
            this.Controls.Add(btnDelete);
        }

        private void LoadPayments()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(@"SELECT P.*, U.FullName FROM Payments P
                                                         JOIN Users U ON P.UserID = U.UserID", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvPayments.DataSource = dt;
            }
        }

        private void ShowAddDialog()
        {
            Form form = new Form
            {
                Width = 400,
                Height = 400,
                Text = "Add Payment"
            };

            var txtUserID = new Guna2TextBox { PlaceholderText = "User ID", Top = 20, Left = 20, Width = 330 };
            var numAmount = new NumericUpDown { Top = 70, Left = 20, Width = 330, DecimalPlaces = 2, Maximum = 1000000 };
            var cmbType = new Guna2ComboBox { Top = 120, Left = 20, Width = 330, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbType.Items.AddRange(new[] { "Registration", "Sponsorship", "Accommodation" });

            var btnSave = new Guna2Button { Text = "Save", Top = 180, Left = 20, Width = 330, Height = 40 };
            btnSave.Click += (s, e) =>
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"INSERT INTO Payments (UserID, Amount, PaymentType) VALUES (@UserID, @Amount, @Type)";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@UserID", Convert.ToInt32(txtUserID.Text));
                        cmd.Parameters.AddWithValue("@Amount", numAmount.Value);
                        cmd.Parameters.AddWithValue("@Type", cmbType.SelectedItem.ToString());
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                form.Close();
                LoadPayments();
                MessageBox.Show("Payment recorded successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            form.Controls.AddRange(new Control[] { txtUserID, numAmount, cmbType, btnSave });
            form.ShowDialog();
        }

        private void DeleteSelected()
        {
            if (dgvPayments.CurrentRow != null && !dgvPayments.CurrentRow.IsNewRow)
            {
                int id = Convert.ToInt32(dgvPayments.CurrentRow.Cells["PaymentID"].Value);
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("DELETE FROM Payments WHERE PaymentID = @ID", con);
                    cmd.Parameters.AddWithValue("@ID", id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                LoadPayments();
                MessageBox.Show("Payment deleted.");
            }
        }
        private void Payments_Load(object sender, EventArgs e)
        {
            LoadPayments();

        }
    }
}
