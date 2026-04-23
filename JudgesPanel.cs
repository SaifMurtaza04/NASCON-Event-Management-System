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
    public partial class JudgesPanel : UserControl
    {
        string connectionString = "Data Source=DESKTOP-1RG1AL0\\SQLEXPRESS;Database=nascon;Integrated Security=True";

        private Guna2DataGridView dgvJudges;
        private Guna2Button btnAdd, btnDelete;
        public JudgesPanel()
        {
            InitializeComponent();
            BuildUI();
            LoadJudges();
        }
        

        private void BuildUI()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.White;

            dgvJudges = new Guna2DataGridView
            {
                Name = "dgvJudges",
                Location = new Point(20, 70),
                Size = new Size(1000, 600),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false
            };
            this.Controls.Add(dgvJudges);

            btnAdd = new Guna2Button
            {
                Text = "Add Judge",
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

        private void LoadJudges()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"SELECT ej.EventJudgeID, e.EventName, u.FullName AS JudgeName
                                 FROM EventJudges ej
                                 JOIN Events e ON ej.EventID = e.EventID
                                 JOIN Users u ON ej.JudgeID = u.UserID";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvJudges.DataSource = dt;
            }
        }

        private void ShowAddDialog()
        {
            Form form = new Form
            {
                Width = 400,
                Height = 300,
                Text = "Assign Judge to Event"
            };

            var txtEventID = new Guna2TextBox { PlaceholderText = "Event ID", Top = 20, Left = 20, Width = 330 };
            var txtJudgeID = new Guna2TextBox { PlaceholderText = "Judge User ID", Top = 60, Left = 20, Width = 330 };

            var btnSave = new Guna2Button { Text = "Save", Top = 110, Left = 20, Width = 330, Height = 40 };
            btnSave.Click += (s, e) =>
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "INSERT INTO EventJudges (EventID, JudgeID) VALUES (@EventID, @JudgeID)";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@EventID", Convert.ToInt32(txtEventID.Text));
                        cmd.Parameters.AddWithValue("@JudgeID", Convert.ToInt32(txtJudgeID.Text));
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                form.Close();
                LoadJudges();
                MessageBox.Show("Judge assigned successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            form.Controls.AddRange(new Control[] { txtEventID, txtJudgeID, btnSave });
            form.ShowDialog();
        }

        private void DeleteSelected()
        {
            if (dgvJudges.CurrentRow != null && !dgvJudges.CurrentRow.IsNewRow)
            {
                int id = Convert.ToInt32(dgvJudges.CurrentRow.Cells["EventJudgeID"].Value);
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("DELETE FROM EventJudges WHERE EventJudgeID = @ID", con);
                    cmd.Parameters.AddWithValue("@ID", id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                LoadJudges();
                MessageBox.Show("Judge assignment deleted.");
            }
        }
        private void JudgesPanel_Load(object sender, EventArgs e)
        {
            LoadJudges();

        }
    }
}
