using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Guna.UI2.WinForms; // Add the Guna2 namespace

namespace nascon
{
    public partial class MyContractsUserControl : UserControl
    {
        private string connectionString = "Data Source=DESKTOP-1RG1AL0\\SQLEXPRESS;Database=nascon;Integrated Security=True"; // Replace with your connection string
        private Guna2DataGridView contractsGrid; // Using Guna2DataGridView

        public MyContractsUserControl()
        {
            InitializeComponent();
            InitializeControls();
            LoadContracts();
        }

        // Setup controls
        private void InitializeControls()
        {
            contractsGrid = new Guna2DataGridView
            {
                Location = new System.Drawing.Point(30, 50),
                Size = new System.Drawing.Size(600, 300),
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ThemeStyle = { AlternatingRowsStyle = { BackColor = System.Drawing.Color.LightGray } }
            };
            contractsGrid.CellDoubleClick += ContractsGrid_CellDoubleClick;  // To handle row double-click

            this.Controls.Add(contractsGrid);
        }

        // Load contracts from database
        private void LoadContracts()
        {
            string query = @"
        SELECT sc.ContractID, sp.PackageName, sc.ContractDate, sc.Status
        FROM SponsorshipContracts sc
        INNER JOIN SponsorshipPackages sp ON sc.PackageID = sp.PackageID
        WHERE sc.SponsorID = @SponsorID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@SponsorID", GetCurrentSponsorID()); // Use CurrentUser to fetch SponsorID

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable contractsTable = new DataTable();
                    adapter.Fill(contractsTable);

                    contractsGrid.DataSource = contractsTable;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading contracts: " + ex.Message);
                }
            }
        }

        // Fetch current SponsorID from the CurrentUser class
        private int GetCurrentSponsorID()
        {
            return CurrentUser.UserID; // Adjust as per your CurrentUser class properties
        }

        // Handle double-click event to show contract details
        private void ContractsGrid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Fetch contract details for the selected row
                int contractID = (int)contractsGrid.Rows[e.RowIndex].Cells["ContractID"].Value;
                ShowContractDetails(contractID);
            }
        }

        // Show contract details in a custom Guna form or a Guna popup (Guna2MessageBox is also available)
        private void ShowContractDetails(int contractID)
        {
            string query = @"
        SELECT sp.PackageName, sp.Benefits, sp.Price, sc.ContractDate, sc.Status
        FROM SponsorshipContracts sc
        INNER JOIN SponsorshipPackages sp ON sc.PackageID = sp.PackageID
        WHERE sc.ContractID = @ContractID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ContractID", contractID);

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        string packageName = reader["PackageName"].ToString();
                        string benefits = reader["Benefits"].ToString();
                        decimal price = Convert.ToDecimal(reader["Price"]);
                        DateTime contractDate = Convert.ToDateTime(reader["ContractDate"]);
                        string status = reader["Status"].ToString();

                        // Using Guna2MessageBox or custom form for displaying details
                        // Create a new instance of Guna2MessageDialog
                        Guna2MessageDialog messageDialog = new Guna2MessageDialog();

                        // Set the message and title
                        messageDialog.Text = $"Contract ID: {contractID}\nPackage: {packageName}\n" +
                                             $"Benefits: {benefits}\nPrice: {price:C2}\nDate: {contractDate}\nStatus: {status}";

                        // Set the buttons and icon
                        messageDialog.Buttons = Guna.UI2.WinForms.MessageDialogButtons.OK; // Use Guna's MessageDialogButtons
                        messageDialog.Icon = Guna.UI2.WinForms.MessageDialogIcon.Information; // Use Guna's MessageDialogIcon

                        // Show the dialog
                        messageDialog.Show();

                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading contract details: " + ex.Message);
                }
            }
        }
    }
}
