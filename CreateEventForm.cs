using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace nascon
{

    public partial class CreateEventForm : UserControl
    {
        private Guna2TextBox txtName, txtDesc, txtMax, txtFee;
        private Guna2ComboBox comboCategory, comboVenue;
        private Guna2DateTimePicker dateTimePicker;
        private Guna2Button btnCreate;

        public CreateEventForm()
        {
            InitializeComponent();
            BuildForm();
            LoadVenues();
        }

        private void BuildForm()
        {
            txtName = new Guna2TextBox { PlaceholderText = "Event Name", Top = 20, Left = 20, Width = 750 };
            txtDesc = new Guna2TextBox { PlaceholderText = "Description", Top = 70, Left = 20, Width = 750 };
            txtMax = new Guna2TextBox { PlaceholderText = "Max Participants", Top = 120, Left = 20, Width = 750 };
            txtFee = new Guna2TextBox { PlaceholderText = "Fee", Top = 170, Left = 20, Width = 750 };

            comboCategory = new Guna2ComboBox
            {
                Top = 220,
                Left = 20,
                Width = 750,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            comboCategory.Items.AddRange(new string[] { "Tech", "Business", "Gaming", "General" });

            dateTimePicker = new Guna2DateTimePicker
            {
                Top = 270,
                Left = 20,
                Width = 750,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "yyyy-MM-dd HH:mm"
            };

            comboVenue = new Guna2ComboBox
            {
                Top = 320,
                Left = 20,
                Width = 750,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            btnCreate = new Guna2Button
            {
                Text = "Create Event",
                Top = 380,
                Left = 285,
                Width = 200
            };
            btnCreate.Click += BtnCreate_Click;

            Controls.AddRange(new Control[] {
                txtName, txtDesc, txtMax, txtFee,
                comboCategory, dateTimePicker, comboVenue, btnCreate
            });
        }

        private void LoadVenues()
        {
            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-1RG1AL0\\SQLEXPRESS;Database=nascon;Integrated Security=True"))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT VenueID, VenueName FROM Venues", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                comboVenue.DataSource = dt;
                comboVenue.DisplayMember = "VenueName";
                comboVenue.ValueMember = "VenueID";
            }
        }

        private void BtnCreate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtDesc.Text) ||
                string.IsNullOrWhiteSpace(txtMax.Text) || string.IsNullOrWhiteSpace(txtFee.Text) ||
                comboCategory.SelectedItem == null || comboVenue.SelectedValue == null)
            {
                MessageBox.Show("Please fill in all fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtMax.Text, out int maxParticipants) || !decimal.TryParse(txtFee.Text, out decimal fee))
            {
                MessageBox.Show("Invalid numeric input in Max Participants or Fee.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime selectedDateTime = dateTimePicker.Value;
            int selectedVenueId = Convert.ToInt32(comboVenue.SelectedValue);

            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-1RG1AL0\\SQLEXPRESS;Database=nascon;Integrated Security=True"))
            {
                con.Open();

                // 1. Conflict Check
                SqlCommand conflictCmd = new SqlCommand(@"
                    SELECT COUNT(*) FROM Events
                    WHERE VenueID = @venue AND CAST(Date AS DATE) = @date AND DATEPART(HOUR, Date) = @hour", con);
                conflictCmd.Parameters.AddWithValue("@venue", selectedVenueId);
                conflictCmd.Parameters.AddWithValue("@date", selectedDateTime.Date);
                conflictCmd.Parameters.AddWithValue("@hour", selectedDateTime.Hour);

                int conflictCount = (int)conflictCmd.ExecuteScalar();
                if (conflictCount > 0)
                {
                    MessageBox.Show("An event already exists at this venue and time.", "Scheduling Conflict", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 2. Capacity Check
                SqlCommand capacityCmd = new SqlCommand("SELECT Capacity FROM Venues WHERE VenueID = @venueId", con);
                capacityCmd.Parameters.AddWithValue("@venueId", selectedVenueId);
                int venueCapacity = (int)capacityCmd.ExecuteScalar();

                if (maxParticipants > venueCapacity)
                {
                    MessageBox.Show($"The max participants exceed the venue capacity ({venueCapacity}).", "Capacity Limit Exceeded", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 3. Insert Event
                SqlCommand cmd = new SqlCommand(@"
                    INSERT INTO Events (EventName, Description, MaxParticipants, RegistrationFee, Date, VenueID, Category)
                    VALUES (@name, @desc, @max, @fee, @date, @venue, @cat)", con);

                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@desc", txtDesc.Text);
                cmd.Parameters.AddWithValue("@max", maxParticipants);
                cmd.Parameters.AddWithValue("@fee", fee);
                cmd.Parameters.AddWithValue("@date", selectedDateTime);
                cmd.Parameters.AddWithValue("@venue", selectedVenueId);
                cmd.Parameters.AddWithValue("@cat", comboCategory.SelectedItem.ToString());


                cmd.ExecuteNonQuery();
                MessageBox.Show("Event created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void CreateEventForm_Load(object sender, EventArgs e)
        {

        }
    }
}
