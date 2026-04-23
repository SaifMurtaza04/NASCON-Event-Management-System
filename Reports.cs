using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Microsoft.Data.SqlClient;
using Guna.UI2.WinForms;

namespace nascon
{
    public partial class Reports : UserControl
    {
        string connectionString = "Data Source=DESKTOP-1RG1AL0\\SQLEXPRESS;Database=nascon;Integrated Security=True";
        private Label lblTitle;
        private Chart chartEvents;
        private Chart chartPayments;
        private Guna2DataGridView dgvSummary;

        public Reports()
        {
            InitializeComponent();
            InitializeUI();
            LoadEventParticipationChart();
            LoadPaymentsPieChart();
            LoadSummaryTables();
        }
        private void InitializeUI()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.White;

            lblTitle = new Label
            {
                Text = "Admin Reports Dashboard",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };
            this.Controls.Add(lblTitle);

            chartEvents = new Chart
            {
                Name = "chartEvents",
                Location = new Point(20, 60),
                Size = new Size(400, 250)
            };
            chartEvents.ChartAreas.Add(new ChartArea("MainArea"));
            chartEvents.Series.Add(new Series("Participants") { ChartType = SeriesChartType.Column });
            this.Controls.Add(chartEvents);

            chartPayments = new Chart
            {
                Name = "chartPayments",
                Location = new Point(450, 60),
                Size = new Size(400, 250)
            };
            chartPayments.ChartAreas.Add(new ChartArea("MainArea"));
            chartPayments.Series.Add(new Series("Payments") { ChartType = SeriesChartType.Pie });
            this.Controls.Add(chartPayments);

            dgvSummary = new Guna2DataGridView
            {
                Name = "dgvSummary",
                Location = new Point(20, 330),
                Size = new Size(830, 200),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            this.Controls.Add(dgvSummary);
        }

        private void LoadEventParticipationChart()
        {
            chartEvents.Series["Participants"].Points.Clear();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"SELECT E.EventName, COUNT(R.RegistrationID) AS TotalParticipants
                                 FROM Events E
                                 LEFT JOIN EventRegistrations R ON E.EventID = R.EventID
                                 GROUP BY E.EventName";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string eventName = reader["EventName"].ToString();
                    int count = Convert.ToInt32(reader["TotalParticipants"]);
                    chartEvents.Series["Participants"].Points.AddXY(eventName, count);
                }
            }

            chartEvents.Titles.Clear();
            chartEvents.Titles.Add("Event Participation");
        }

        private void LoadPaymentsPieChart()
        {
            chartPayments.Series["Payments"].Points.Clear();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"SELECT PaymentType, SUM(Amount) AS Total
                                 FROM Payments
                                 GROUP BY PaymentType";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string paymentType = reader["PaymentType"].ToString();
                    decimal total = Convert.ToDecimal(reader["Total"]);
                    chartPayments.Series["Payments"].Points.AddXY(paymentType, total);
                }
            }

            var series = chartPayments.Series["Payments"];
            series.ChartType = SeriesChartType.Pie;
            series["PieLabelStyle"] = "Inside";
            series.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            chartPayments.Legends.Clear();
            chartPayments.Titles.Clear();
            chartPayments.Titles.Add("Payments Breakdown");
        }

        private void LoadSummaryTables()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                SELECT 'Total Events' AS Metric, COUNT(*) AS Value FROM Events
                UNION
                SELECT 'Total Participants', COUNT(*) FROM Users WHERE Role = 'Participant'
                UNION
                SELECT 'Total Payments', SUM(Amount) FROM Payments
                UNION
                SELECT 'Total Sponsors', COUNT(*) FROM Sponsors
                UNION
                SELECT 'Total Judges', COUNT(*) FROM Users WHERE Role = 'Judge'
                UNION
                SELECT 'Total Accommodations', COUNT(*) FROM Accommodations";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvSummary.DataSource = dt;
            }
        }

        private void Reports_Load(object sender, EventArgs e)
        {
            LoadEventParticipationChart();
            LoadPaymentsPieChart();
            LoadSummaryTables();
        }
    }
}
