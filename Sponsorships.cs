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
    public partial class Sponsorships : UserControl
    {
        string connectionString = "Data Source=DESKTOP-1RG1AL0\\SQLEXPRESS;Database=nascon;Integrated Security=True";

        private Guna2DataGridView dgvSponsors;
        private Guna2Button btnAdd, btnEdit, btnDelete;
        public Sponsorships()
        {
            InitializeComponent();
            BuildUI();
            LoadSponsors();
        }
        private void BuildUI()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.White;

            dgvSponsors = new Guna2DataGridView
            {
                Name = "dgvSponsors",
                Location = new Point(20, 70),
                Size = new Size(1000, 600),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false
            };
            this.Controls.Add(dgvSponsors);

            btnAdd = new Guna2Button
            {
                Text = "Add Sponsor",
                Location = new Point(20, 20)
            };
            btnAdd.Click += (s, e) => ShowAddSponsorDialog();
            this.Controls.Add(btnAdd);

            btnEdit = new Guna2Button
            {
                Text = "Edit",
                Location = new Point(210, 20)
            };
            btnEdit.Click += (s, e) => EditSelectedSponsor();
            this.Controls.Add(btnEdit);

            btnDelete = new Guna2Button
            {
                Text = "Delete",
                Location = new Point(400, 20)
            };
            btnDelete.Click += (s, e) => DeleteSelectedSponsor();
            this.Controls.Add(btnDelete);
        }

        private void LoadSponsors()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Sponsors", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvSponsors.DataSource = dt;
            }
        }

        private void ShowAddSponsorDialog()
        {
            Form form = new Form
            {
                Width = 400,
                Height = 500,
                Text = "Add Sponsor"
            };

            var txtCompany = new Guna2TextBox { PlaceholderText = "Company Name", Top = 20, Left = 20, Width = 330 };
            var txtPackage = new Guna2TextBox { PlaceholderText = "Package", Top = 70, Left = 20, Width = 330 };
            var numAmount = new NumericUpDown { Top = 120, Left = 20, Width = 330, DecimalPlaces = 2, Maximum = 1000000 };
            var txtContact = new Guna2TextBox { PlaceholderText = "Contact Person", Top = 170, Left = 20, Width = 330 };
            var txtEmail = new Guna2TextBox { PlaceholderText = "Contact Email", Top = 220, Left = 20, Width = 330 };

            var btnSave = new Guna2Button { Text = "Save", Top = 280, Left = 20, Width = 330, Height = 40 };
            btnSave.Click += (s, e) =>
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"INSERT INTO Sponsors (CompanyName, Package, AmountPaid, ContactPerson, ContactEmail) 
                                     VALUES (@CompanyName, @Package, @Amount, @ContactPerson, @ContactEmail)";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@CompanyName", txtCompany.Text);
                        cmd.Parameters.AddWithValue("@Package", txtPackage.Text);
                        cmd.Parameters.AddWithValue("@Amount", numAmount.Value);
                        cmd.Parameters.AddWithValue("@ContactPerson", txtContact.Text);
                        cmd.Parameters.AddWithValue("@ContactEmail", txtEmail.Text);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                form.Close();
                LoadSponsors();
                MessageBox.Show("Sponsor added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            form.Controls.AddRange(new Control[] { txtCompany, txtPackage, numAmount, txtContact, txtEmail, btnSave });
            form.ShowDialog();
        }

        private void EditSelectedSponsor()
        {
            if (dgvSponsors.CurrentRow != null && !dgvSponsors.CurrentRow.IsNewRow)
            {
                try
                {
                    dgvSponsors.EndEdit();

                    int sponsorId = Convert.ToInt32(dgvSponsors.CurrentRow.Cells["SponsorID"].Value);
                    string company = dgvSponsors.CurrentRow.Cells["CompanyName"].Value?.ToString() ?? "";
                    string package = dgvSponsors.CurrentRow.Cells["Package"].Value?.ToString() ?? "";
                    decimal amount = Convert.ToDecimal(dgvSponsors.CurrentRow.Cells["AmountPaid"].Value ?? 0);
                    string contact = dgvSponsors.CurrentRow.Cells["ContactPerson"].Value?.ToString() ?? "";
                    string email = dgvSponsors.CurrentRow.Cells["ContactEmail"].Value?.ToString() ?? "";

                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        string query = @"UPDATE Sponsors SET CompanyName = @CompanyName, Package = @Package, AmountPaid = @Amount, 
                                         ContactPerson = @ContactPerson, ContactEmail = @ContactEmail WHERE SponsorID = @SponsorID";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@SponsorID", sponsorId);
                            cmd.Parameters.AddWithValue("@CompanyName", company);
                            cmd.Parameters.AddWithValue("@Package", package);
                            cmd.Parameters.AddWithValue("@Amount", amount);
                            cmd.Parameters.AddWithValue("@ContactPerson", contact);
                            cmd.Parameters.AddWithValue("@ContactEmail", email);
                            con.Open();
                            cmd.ExecuteNonQuery();
                        }
                    }
                    LoadSponsors();
                    MessageBox.Show("Sponsor updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error while editing: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void DeleteSelectedSponsor()
        {
            if (dgvSponsors.CurrentRow != null && !dgvSponsors.CurrentRow.IsNewRow)
            {
                int sponsorId = Convert.ToInt32(dgvSponsors.CurrentRow.Cells["SponsorID"].Value);
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("DELETE FROM Sponsors WHERE SponsorID = @SponsorID", con);
                    cmd.Parameters.AddWithValue("@SponsorID", sponsorId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                LoadSponsors();
                MessageBox.Show("Sponsor deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Please select a sponsor to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Sponsorships_Load(object sender, EventArgs e)
        {
            LoadSponsors();

        }
    }
}
