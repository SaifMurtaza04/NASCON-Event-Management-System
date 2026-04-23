using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using System.Data.SqlClient;

namespace nascon
{
    public partial class PayReceiptForm : Form
    {
        private int paymentId;
        private PictureBox receiptBox;
        private Guna2Button uploadBtn, submitBtn;
        private byte[] receiptBytes;
        private string connectionString = "Data Source=DESKTOP-1RG1AL0\\SQLEXPRESS;Database=nascon;Integrated Security=True";
        public PayReceiptForm(int paymentId)
        {
            InitializeComponent();
            this.paymentId = paymentId;
            this.Text = "Upload Receipt";
            this.Size = new Size(400, 400);
            SetupUI();
        }

        private void SetupUI()
        {
            receiptBox = new PictureBox
            {
                BorderStyle = BorderStyle.FixedSingle,
                Size = new Size(300, 200),
                Location = new Point(40, 30),
                SizeMode = PictureBoxSizeMode.Zoom
            };
            Controls.Add(receiptBox);

            uploadBtn = new Guna2Button
            {
                Text = "Upload PNG",
                Location = new Point(40, 250),
                Size = new Size(120, 35)
            };
            uploadBtn.Click += UploadBtn_Click;
            Controls.Add(uploadBtn);

            submitBtn = new Guna2Button
            {
                Text = "Submit Payment",
                Location = new Point(180, 250),
                Size = new Size(140, 35),
                FillColor = Color.SeaGreen,
                ForeColor = Color.White
            };
            submitBtn.Click += SubmitBtn_Click;
            Controls.Add(submitBtn);
        }

        private void UploadBtn_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog
            {
                Filter = "PNG Files|*.png"
            };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                receiptBox.Image = Image.FromFile(ofd.FileName);
                receiptBytes = File.ReadAllBytes(ofd.FileName);
            }
        }

        private void SubmitBtn_Click(object sender, EventArgs e)
        {
            if (receiptBytes == null)
            {
                MessageBox.Show("Please upload a PNG receipt.", "No Receipt", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string updateQuery = @"UPDATE Payments 
                                       SET Receipt = @receipt, Status = 'Requested' 
                                       WHERE PaymentID = @paymentId";

                SqlCommand cmd = new SqlCommand(updateQuery, con);
                cmd.Parameters.AddWithValue("@receipt", receiptBytes);
                cmd.Parameters.AddWithValue("@paymentId", paymentId);

                con.Open();
                cmd.ExecuteNonQuery();

                MessageBox.Show("Payment request submitted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }

        private void PayReceiptForm_Load(object sender, EventArgs e)
        {

        }
    }
}
