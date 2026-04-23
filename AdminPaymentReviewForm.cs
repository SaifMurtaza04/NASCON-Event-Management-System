using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using Microsoft.Data.SqlClient;

namespace nascon
{
    public partial class AdminPaymentReviewForm : UserControl
    {
        string connectionString = "Data Source=DESKTOP-1RG1AL0\\SQLEXPRESS;Database=nascon;Integrated Security=True";

        private Guna2DataGridView paymentsGrid;
        private PictureBox receiptPreview;
        private Guna2Button approveBtn;

        public AdminPaymentReviewForm()
        {
            InitializeComponent();
            SetupUI();
            LoadPayments();
        }

        private void SetupUI()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.White;

            // 🟦 Guna2DataGridView setup
            paymentsGrid = new Guna2DataGridView
            {
                Dock = DockStyle.Left,
                Width = 600,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ThemeStyle = {
                    RowsStyle = {
                        Height = 40,
                        SelectionBackColor = Color.FromArgb(100, 88, 255),
                        Font = new Font("Segoe UI", 10),
                        ForeColor = Color.Black,
                        BackColor = Color.White
                    },
                    HeaderStyle = {
                        BackColor = Color.FromArgb(36, 45, 60),
                        ForeColor = Color.White,
                        Font = new Font("Segoe UI", 10, FontStyle.Bold),
                        Height = 45
                    },
                    AlternatingRowsStyle = {
                        BackColor = Color.WhiteSmoke
                    }
                }
            };
            paymentsGrid.SelectionChanged += PaymentsGrid_SelectionChanged;

            receiptPreview = new PictureBox
            {
                Location = new Point(620, 50),
                Size = new Size(400, 300),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom
            };

            approveBtn = new Guna2Button
            {
                Text = "Approve Payment",
                Size = new Size(200, 45),
                Location = new Point(720, 380),
                FillColor = Color.SeaGreen,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            approveBtn.Click += ApproveBtn_Click;

            this.Controls.Add(paymentsGrid);
            this.Controls.Add(receiptPreview);
            this.Controls.Add(approveBtn);
        }

        private void LoadPayments()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT 
                PaymentID, 
                'Participant' AS PaymentType,
                UserID AS PayerID,
                EventID, 
                Amount, 
                Status,
                NULL AS ReceiptPath 
            FROM Payments 
            WHERE Status = 'Requested'

            UNION ALL

            SELECT 
                PaymentID, 
                'Sponsor' AS PaymentType,
                SponsorID AS PayerID,
                NULL AS EventID,
                Amount, 
                Status,
                ReceiptPath 
            FROM SponsorshipPayments 
            WHERE Status = 'Pending Verification'";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                paymentsGrid.DataSource = dt;
            }
        }


        private void PaymentsGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (paymentsGrid.SelectedRows.Count > 0)
            {
                int paymentId = Convert.ToInt32(paymentsGrid.SelectedRows[0].Cells["PaymentID"].Value);
                LoadReceipt(paymentId);
            }
        }

        private void LoadReceipt(int paymentId)
        {
            if (paymentsGrid.SelectedRows.Count == 0)
                return;

            string paymentType = paymentsGrid.SelectedRows[0].Cells["PaymentType"].Value.ToString();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd;
                if (paymentType == "Participant")
                {
                    cmd = new SqlCommand("SELECT Receipt FROM Payments WHERE PaymentID = @id", con);
                }
                else // Sponsor
                {
                    cmd = new SqlCommand("SELECT ReceiptPath FROM SponsorshipPayments WHERE PaymentID = @id", con);
                }

                cmd.Parameters.AddWithValue("@id", paymentId);
                con.Open();
                object result = cmd.ExecuteScalar();
                con.Close();

                if (result != null && result != DBNull.Value)
                {
                    if (paymentType == "Participant")
                    {
                        byte[] imgData = (byte[])result;
                        using (MemoryStream ms = new MemoryStream(imgData))
                        {
                            receiptPreview.Image = Image.FromStream(ms);
                        }
                    }
                    else // Sponsor
                    {
                        string path = result.ToString();
                        if (File.Exists(path))
                        {
                            receiptPreview.Image = Image.FromFile(path);
                        }
                        else
                        {
                            receiptPreview.Image = null;
                        }
                    }
                }
                else
                {
                    receiptPreview.Image = null;
                }
            }
        }


        private void ApproveBtn_Click(object sender, EventArgs e)
        {
            if (paymentsGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a payment first.");
                return;
            }

            int paymentId = Convert.ToInt32(paymentsGrid.SelectedRows[0].Cells["PaymentID"].Value);
            string paymentType = paymentsGrid.SelectedRows[0].Cells["PaymentType"].Value.ToString();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query;
                if (paymentType == "Participant")
                {
                    query = "UPDATE Payments SET Status = 'Paid' WHERE PaymentID = @id";
                }
                else
                {
                    query = "UPDATE SponsorshipPayments SET Status = 'Verified' WHERE PaymentID = @id";
                }

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", paymentId);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            MessageBox.Show("Payment approved.");
            LoadPayments();
            receiptPreview.Image = null;
        }


        private void AdminPaymentReviewForm_Load(object sender, EventArgs e)
        {
            // Optional load logic
        }
    }
}
