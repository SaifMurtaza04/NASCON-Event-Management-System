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
    public partial class usermanage : UserControl
    {
        string connectionString = "Data Source=DESKTOP-1RG1AL0\\SQLEXPRESS;Database=nascon;Integrated Security=True";

        private Guna2TextBox txtSearch;
        private Guna2Button btnSearch, btnEdit, btnDelete, btnRefresh;
        private Guna2DataGridView dgvUsers;

        public usermanage()
        {
            InitializeComponent();
            BuildUI();
            LoadUsers();
        }
        private void BuildUI()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.White;

            // Search Box
            txtSearch = new Guna2TextBox
            {
                PlaceholderText = "Enter User ID",
                Location = new Point(20, 20),
                Width = 200
            };

            btnSearch = new Guna2Button
            {
                Text = "Search",
                Location = new Point(240, 20),
                Width = 100
            };
            btnSearch.Click += (s, e) => SearchUser(txtSearch.Text);

            btnEdit = new Guna2Button
            {
                Text = "Edit Selected",
                Location = new Point(20, 440),
                Width = 200
            };
            btnEdit.Click += (s, e) => EditSelectedUser();

            btnDelete = new Guna2Button
            {
                Text = "Delete Selected",
                Location = new Point(285, 440),
                Width = 200
            };
            btnDelete.Click += (s, e) => DeleteSelectedUser();

            btnRefresh = new Guna2Button
            {
                Text = "Refresh",
                Location = new Point(550, 440),
                Width = 200
            };
            btnRefresh.Click += (s, e) => LoadUsers();

            dgvUsers = new Guna2DataGridView
            {
                Name = "dgvUsers",
                Location = new Point(20, 70),
                Size = new Size(850, 350),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false
            };

            Controls.AddRange(new Control[] { txtSearch, btnSearch, btnEdit, btnDelete, btnRefresh, dgvUsers });
        }

        private void LoadUsers()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Users", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvUsers.DataSource = dt;
            }
        }

        private void SearchUser(string userId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Users WHERE UserID = @UserID", con);
                da.SelectCommand.Parameters.AddWithValue("@UserID", userId);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvUsers.DataSource = dt;
            }
        }

        private void DeleteSelectedUser()
        {
            if (dgvUsers.SelectedRows.Count > 0)
            {
                int userId = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["UserID"].Value);
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM Users WHERE UserID = @UserID", con);
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    cmd.ExecuteNonQuery();
                }
                LoadUsers();
                MessageBox.Show("User deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Please select a user to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void EditSelectedUser()
        {
            if (dgvUsers.CurrentRow != null && !dgvUsers.CurrentRow.IsNewRow)
            {
                dgvUsers.EndEdit();

                int userId = Convert.ToInt32(dgvUsers.CurrentRow.Cells["UserID"].Value);
                string fullName = dgvUsers.CurrentRow.Cells["FullName"].Value?.ToString();
                string role = dgvUsers.CurrentRow.Cells["Role"].Value?.ToString();
                string email = dgvUsers.CurrentRow.Cells["Email"].Value?.ToString();

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("UPDATE Users SET FullName = @FullName, Role = @Role, Email = @Email WHERE UserID = @UserID", con);
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    cmd.Parameters.AddWithValue("@FullName", fullName);
                    cmd.Parameters.AddWithValue("@Role", role);
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("User updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers();
            }
            else
            {
                MessageBox.Show("Please select a valid user row before editing.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void usermanage_Load(object sender, EventArgs e)
        {

        }
    }
}
