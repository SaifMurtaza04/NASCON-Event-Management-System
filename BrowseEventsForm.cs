using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace nascon
{
    public partial class BrowseEventsForm : UserControl
    {
        public BrowseEventsForm()
        {
            InitializeComponent();
            LoadEventCategories();
            LoadAllEvents();
        }

        private void LoadEventCategories()
        {
            categoryDropdown.Items.AddRange(new string[] { "All", "Tech", "Business", "Gaming", "General" });
            categoryDropdown.SelectedIndex = 0;
            categoryDropdown.SelectedIndexChanged += (s, e) => FilterEvents();
        }

        private void FilterEvents()
        {
            string selectedCategory = categoryDropdown.SelectedItem.ToString();
            DataTable dt = EventDB.GetEventsByCategory(selectedCategory == "All" ? "" : selectedCategory);
            eventsGrid.DataSource = dt;
        }

        public static class EventDB
        {
            public static DataTable GetEventsByCategory(string category)
            {
                using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-1RG1AL0\\SQLEXPRESS;Database=nascon;Integrated Security=True"))
                {
                    string query = string.IsNullOrEmpty(category) ?
                        @"SELECT E.EventID, E.EventName, E.Category, E.Date, V.VenueName 
                          FROM Events E
                          INNER JOIN Venues V ON E.VenueID = V.VenueID" :
                        @"SELECT E.EventID, E.EventName, E.Category, E.Date, V.VenueName 
                          FROM Events E
                          INNER JOIN Venues V ON E.VenueID = V.VenueID
                          WHERE E.Category = @Category";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        if (!string.IsNullOrEmpty(category))
                            cmd.Parameters.AddWithValue("@Category", category);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        private void LoadAllEvents()
        {
            eventsGrid.AutoGenerateColumns = true;
            FilterEvents();
        }

        private void registerButton_Click(object sender, EventArgs e)
        {
            if (eventsGrid.CurrentRow != null)
            {
                int eventId = Convert.ToInt32(eventsGrid.CurrentRow.Cells["EventID"].Value);
                string eventName = eventsGrid.CurrentRow.Cells["EventName"].Value.ToString();

                // Show dialog for selecting individual or team registration
                var dialog = new RegisterChoiceDialog(eventId, eventName);
                DialogResult result = dialog.ShowDialog(); // Wait until the dialog is closed

                if (result == DialogResult.OK) // Proceed only if the dialog was closed with a valid selection
                {
                    if (dialog.SelectedOption == "Individual")
                    {
                        // Load individual registration form
                        LoadUserControl(new IndividualRegistrationForm(eventId));
                    }
                    else if (dialog.SelectedOption == "Team")
                    {
                        //Load team registration form(if you implement the form)
                        LoadUserControl(new TeamRegistrationForm(eventId));
                    }
                }
                else
                {
                    MessageBox.Show("No selection made. Please select an option.");
                }
            }
        }


        private void LoadUserControl(UserControl uc)
        {
            Control parent = this.Parent;
            if (parent != null)
            {
                parent.Controls.Clear();
                uc.Dock = DockStyle.Fill;
                parent.Controls.Add(uc);
            }
            else
            {
                MessageBox.Show("Parent container is not set properly.", "Navigation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void BrowseEventsForm_Load(object sender, EventArgs e)
        {
            // Any necessary code to run when this UserControl is loaded
        }

        private void eventsGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Optional: Handle specific clicks if necessary
        }

        private void categoryDropdown_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Handle category selection change if needed
        }
    }
}
