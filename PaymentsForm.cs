using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using Guna.UI2.WinForms;
using System.IO;

namespace nascon
{
    public partial class PaymentsForm : UserControl
    {
        string connectionString = "Data Source=DESKTOP-1RG1AL0\\SQLEXPRESS;Database=nascon;Integrated Security=True";
        private Guna2DataGridView paymentsGrid;
        private Guna2Button payButton;

        public PaymentsForm()
        {
            InitializeComponent();
            SetupUI();
            LoadPayments();
        }

        private void SetupUI()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.White;

            paymentsGrid = new Guna2DataGridView
            {
                Location = new Point(30, 30),
                Size = new Size(700, 300),
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AllowUserToAddRows = false
            };
            Controls.Add(paymentsGrid);

            payButton = new Guna2Button
            {
                Text = "Pay",
                Size = new Size(120, 40),
                Location = new Point(30, 350),
                FillColor = Color.DodgerBlue,
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            payButton.Click += PayButton_Click;
            Controls.Add(payButton);
        }

        private void LoadPayments()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"SELECT PaymentID, EventID, Amount, Status, PaymentType 
                                 FROM Payments 
                                 WHERE UserID = @userId";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand.Parameters.AddWithValue("@userId", CurrentUser.UserID);
                DataTable dt = new DataTable();
                da.Fill(dt);
                paymentsGrid.DataSource = dt;
            }
        }

        private void PayButton_Click(object sender, EventArgs e)
        {
            if (paymentsGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a payment row to pay.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int paymentId = Convert.ToInt32(paymentsGrid.SelectedRows[0].Cells["PaymentID"].Value);
            PayReceiptForm receiptForm = new PayReceiptForm(paymentId);
            receiptForm.FormClosed += (s, args) => LoadPayments(); // Refresh after upload
            receiptForm.ShowDialog();
        }

        private void PaymentsForm_Load(object sender, EventArgs e)
        {

        }
    }
}
