using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace nascon
{
    public partial class SponsorshipContractForm : Form
    {
        private int packageID;
        private string connectionString = "Data Source=DESKTOP-1RG1AL0\\SQLEXPRESS;Database=nascon;Integrated Security=True"; // Replace with your connection string
        private string packageName;
        private string benefits;
        private decimal price;

        // Publicly define UI Controls
        public Guna2HtmlLabel labelPackageName;
        public Guna2HtmlLabel labelBenefits;
        public Guna2HtmlLabel labelPrice;
        public Guna2TextBox textBoxTerms; // Guna2TextBox used for terms text
        public Guna2CheckBox checkBoxAgree;
        public Guna2Button btnSignContract;

        public SponsorshipContractForm(int packageID)
        {
            this.packageID = packageID;
            InitializeComponent();
            InitializeControls();
            LoadContractDetails();
        }

        // Function to Set up UI Controls
        private void InitializeControls()
        {
            // Initialize all controls here and set properties

            labelPackageName = CreateLabel("Package Name: ", new System.Drawing.Point(30, 50));
            labelBenefits = CreateLabel("Benefits: ", new System.Drawing.Point(30, 100));
            labelPrice = CreateLabel("Price: ", new System.Drawing.Point(30, 150));

            textBoxTerms = new Guna2TextBox // Using Guna2TextBox for terms
            {
                Text = "Please read the terms and conditions before signing the contract.",
                Location = new System.Drawing.Point(30, 200),
                Size = new System.Drawing.Size(300, 100),
                ReadOnly = true,
                Multiline = true
            };
            this.Controls.Add(textBoxTerms);

            checkBoxAgree = new Guna2CheckBox
            {
                Text = "I agree.",
                Location = new System.Drawing.Point(30, 320),
                Checked = false
            };
            checkBoxAgree.CheckedChanged += CheckBoxAgree_CheckedChanged;
            this.Controls.Add(checkBoxAgree);

            btnSignContract = new Guna2Button
            {
                Text = "Sign Contract",
                Location = new System.Drawing.Point(30, 360),
                Size = new System.Drawing.Size(200, 40),
                Enabled = false
            };
            btnSignContract.Click += BtnSignContract_Click;
            this.Controls.Add(btnSignContract);
        }

        // Helper method to create labels
        private Guna2HtmlLabel CreateLabel(string text, System.Drawing.Point location)
        {
            Guna2HtmlLabel label = new Guna2HtmlLabel
            {
                Text = text,
                Font = new System.Drawing.Font("Segoe UI", 10),
                Location = location
            };
            this.Controls.Add(label);
            return label;
        }

        private void LoadContractDetails()
        {
            string query = "SELECT PackageName, Benefits, Price FROM SponsorshipPackages WHERE PackageID = @PackageID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@PackageID", packageID);

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        packageName = reader["PackageName"].ToString();
                        benefits = reader["Benefits"].ToString();
                        price = Convert.ToDecimal(reader["Price"]);

                        // Update the UI with the package details
                        labelPackageName.Text = "Package Name: " + packageName;
                        labelBenefits.Text = "Benefits: " + benefits;
                        labelPrice.Text = "Price: " + price.ToString("C2"); // Display price as currency
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading package details: " + ex.Message);
                }
            }
        }

        private void CheckBoxAgree_CheckedChanged(object sender, EventArgs e)
        {
            btnSignContract.Enabled = checkBoxAgree.Checked; // Enable the "Sign Contract" button only if the checkbox is checked
        }

        private void BtnSignContract_Click(object sender, EventArgs e)
        {
            if (!checkBoxAgree.Checked)
            {
                MessageBox.Show("Please agree to the terms and conditions before signing the contract.");
                return;
            }

            // Save the contract to the database
            SaveContract();
            CreatePendingPayment();

            // Show confirmation message
            MessageBox.Show("Contract signed successfully!");

            // Optionally, navigate to payment page or any other next steps
            this.Close(); // Close this form and proceed with the next form
        }
        private void CreatePendingPayment()
        {
            string insertPaymentQuery = "INSERT INTO SponsorshipPayments (SponsorID, PackageID, Amount, PaymentDate, Status) " +
                                        "VALUES (@SponsorID, @PackageID, @Amount, @PaymentDate, @Status)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(insertPaymentQuery, conn);

                    int sponsorID = GetCurrentSponsorID();

                    cmd.Parameters.AddWithValue("@SponsorID", sponsorID);
                    cmd.Parameters.AddWithValue("@PackageID", packageID);
                    cmd.Parameters.AddWithValue("@Amount", price); // Use the loaded price from the package
                    cmd.Parameters.AddWithValue("@PaymentDate", DBNull.Value); // NULL until paid
                    cmd.Parameters.AddWithValue("@Status", "Pending");

                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error creating pending payment: " + ex.Message);
                }
            }
        }
        private void SaveContract()
        {
            string insertContractQuery = "INSERT INTO SponsorshipContracts (SponsorID, PackageID, ContractDate, Status) " +
                                         "VALUES (@SponsorID, @PackageID, @ContractDate, @Status)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(insertContractQuery, conn);

                    // Assume you have a method to get the current SponsorID (or you can pass it from the parent form)
                    int sponsorID = GetCurrentSponsorID(); // Implement this method to fetch the sponsor's ID

                    cmd.Parameters.AddWithValue("@SponsorID", sponsorID);
                    cmd.Parameters.AddWithValue("@PackageID", packageID);
                    cmd.Parameters.AddWithValue("@ContractDate", DateTime.Now);
                    cmd.Parameters.AddWithValue("@Status", "Signed");

                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error saving contract: " + ex.Message);
                }
            }
        }

        private int GetCurrentSponsorID()
        {
            return CurrentUser.UserID; // Replace with actual property or method from CurrentUser class

            // Logic to fetch the current SponsorID from the logged-in sponsor's session or context
            // For example:
            return 1; // Replace with actual logic to get the sponsor's ID
        }

        private void SponsorshipContractForm_Load(object sender, EventArgs e)
        {
            // Additional form load logic (if needed)
        }
    }
}
