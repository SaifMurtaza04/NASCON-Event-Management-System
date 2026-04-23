using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace nascon
{
    public partial class SponsorPaymentsForm : UserControl
    {
        private string connectionString = "Data Source=DESKTOP-1RG1AL0\\SQLEXPRESS;Database=nascon;Integrated Security=True";

        private Guna2DataGridView paymentsGrid;
        private Guna2Button uploadReceiptButton;
        private Guna2PictureBox receiptPreview;
        private int selectedPaymentId = -1;

        public SponsorPaymentsForm()
        {
            InitializeComponent();
            InitializeControls();
            LoadPayments();
        }

        private void InitializeControls()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.White;

            paymentsGrid = new Guna2DataGridView
            {
                Location = new Point(30, 30),
                Size = new Size(700, 300),
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            paymentsGrid.CellClick += PaymentsGrid_CellClick;
            this.Controls.Add(paymentsGrid);

            uploadReceiptButton = new Guna2Button
            {
                Text = "Upload Receipt",
                Location = new Point(30, 350),
                Size = new Size(180, 40),
                FillColor = Color.MediumSeaGreen,
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            uploadReceiptButton.Click += UploadReceiptButton_Click;
            this.Controls.Add(uploadReceiptButton);

            receiptPreview = new Guna2PictureBox
            {
                Location = new Point(800, 30),
                Size = new Size(180, 120),
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderRadius = 8,
            };
            this.Controls.Add(receiptPreview);
        }

        private void LoadPayments()
        {
            string query = @"
                SELECT sp.PaymentID, pk.PackageName, sp.Amount, sp.PaymentDate, sp.Status
                FROM SponsorshipPayments sp
                INNER JOIN SponsorshipPackages pk ON sp.PackageID = pk.PackageID
                WHERE sp.SponsorID = @SponsorID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@SponsorID", CurrentUser.UserID);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    paymentsGrid.DataSource = table;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading payments: " + ex.Message);
                }
            }
        }

        private void PaymentsGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedPaymentId = Convert.ToInt32(paymentsGrid.Rows[e.RowIndex].Cells["PaymentID"].Value);
                LoadReceiptPreview(selectedPaymentId);
            }
        }

        private void UploadReceiptButton_Click(object sender, EventArgs e)
        {
            if (selectedPaymentId == -1)
            {
                MessageBox.Show("Please select a payment to upload receipt for.");
                return;
            }

            OpenFileDialog ofd = new OpenFileDialog
            {
                Filter = "PNG Image (*.png)|*.png"
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string fileName = Path.GetFileName(ofd.FileName);
                string receiptsFolder = Path.Combine(Application.StartupPath, "Receipts");
                string destinationPath = Path.Combine(receiptsFolder, fileName);

                try
                {
                    Directory.CreateDirectory(receiptsFolder);
                    File.Copy(ofd.FileName, destinationPath, true);

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        string update = @"
                            UPDATE SponsorshipPayments 
                            SET ReceiptPath = @path, Status = 'Pending Verification' 
                            WHERE PaymentID = @id";

                        SqlCommand cmd = new SqlCommand(update, conn);
                        cmd.Parameters.AddWithValue("@path", destinationPath);
                        cmd.Parameters.AddWithValue("@id", selectedPaymentId);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Receipt uploaded successfully!");
                    LoadReceiptPreview(selectedPaymentId);
                    LoadPayments();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error uploading receipt: " + ex.Message);
                }
            }
        }

        private void LoadReceiptPreview(int paymentId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT ReceiptPath FROM SponsorshipPayments WHERE PaymentID = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", paymentId);

                try
                {
                    conn.Open();
                    string path = cmd.ExecuteScalar()?.ToString();

                    if (!string.IsNullOrEmpty(path) && File.Exists(path))
                    {
                        receiptPreview.Image = Image.FromFile(path);
                    }
                    else
                    {
                        receiptPreview.Image = null;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading receipt preview: " + ex.Message);
                }
            }
        }
    }
}
