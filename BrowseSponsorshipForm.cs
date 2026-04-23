using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace nascon
{
    public partial class BrowseSponsorshipForm : UserControl
    {
        // SQL Connection string (replace with your actual connection string)
        private string connectionString = "Data Source=DESKTOP-1RG1AL0\\SQLEXPRESS;Database=nascon;Integrated Security=True";

        public BrowseSponsorshipForm()
        {
            InitializeComponent();
            LoadSponsorshipPackages();
        }


        private Guna2DataGridView gridSponsorshipPackages;
        private Guna2Button btnSelectPackage;

        // Load the sponsorship packages from the database
        private void LoadSponsorshipPackages()
        {
            string query = "SELECT PackageID, PackageName, Benefits, Price, Availability FROM SponsorshipPackages";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    SqlDataAdapter dataAdapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    dataAdapter.Fill(dt);

                    // Bind the DataTable to the DataGridView
                    gridSponsorshipPackages.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading sponsorship packages: " + ex.Message);
                }
            }
        }

        // Event handler for the "Select Package" button
        private void btnSelectPackage_Click(object sender, EventArgs e)
        {
            if (gridSponsorshipPackages.SelectedRows.Count > 0)
            {
                int selectedPackageID = Convert.ToInt32(gridSponsorshipPackages.SelectedRows[0].Cells["PackageID"].Value);

                // Open the contract form for the selected package
                SponsorshipContractForm contractForm = new SponsorshipContractForm(selectedPackageID);
                contractForm.Show();
            }
            else
            {
                MessageBox.Show("Please select a sponsorship package to proceed.");
            }
        }

        private void gridSponsorshipPackages_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
