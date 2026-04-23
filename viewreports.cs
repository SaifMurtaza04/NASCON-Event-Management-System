using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using System.Windows.Forms.DataVisualization.Charting;

namespace nascon
{
    public partial class viewreports : UserControl
    {
        private Chart chartAvailableSpace;
        private Guna2Button btnLoadReports;

        private string connectionString = "Data Source=DESKTOP-1RG1AL0\\SQLEXPRESS;Database=nascon;Integrated Security=True";

        public viewreports()
        {
            InitializeComponent();
            BuildUI();

        }
        private void BuildUI()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.White;

            // Create a top panel
            Guna2Panel topPanel = new Guna2Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                FillColor = Color.FromArgb(40, 96, 144)
            };

            // Create the button to load reports
            btnLoadReports = new Guna2Button
            {
                Text = "Generate Reports",
                Location = new Point(20, 15),
                Size = new Size(180, 35),
                FillColor = Color.DarkSlateBlue,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10)
            };
            btnLoadReports.Click += BtnLoadReports_Click;
            topPanel.Controls.Add(btnLoadReports);

            // Create the chart to display available space
            chartAvailableSpace = new Chart
            {
                Location = new Point(20, 80),
                Size = new Size(750, 500), // Adjust the width and height to make it smaller
                Palette = ChartColorPalette.Bright
            };

            // Add chart area
            ChartArea area = new ChartArea();
            area.AxisY.Minimum = 0; // Start the Y-axis from 0
            chartAvailableSpace.ChartAreas.Add(area);

            // Add series for available space
            Series series = new Series("AvailableSpace")
            {
                ChartType = SeriesChartType.Column,
                Color = Color.MediumSlateBlue
            };
            chartAvailableSpace.Series.Add(series);
            chartAvailableSpace.Titles.Add("Available Space per Event");

            // Add the panel, chart to the controls
            this.Controls.Add(topPanel);
            this.Controls.Add(chartAvailableSpace);
        }

        private void BtnLoadReports_Click(object sender, EventArgs e)
        {
            LoadAvailableSpaceReport();
        }

        private void LoadAvailableSpaceReport()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(@"
            SELECT 
                E.EventName,
                V.VenueName,
                V.Capacity,
                COUNT(ER.ParticipantID) AS RegisteredParticipants,
                (V.Capacity - COUNT(ER.ParticipantID)) AS AvailableSpace
            FROM Events E
            JOIN Venues V ON E.VenueID = V.VenueID
            LEFT JOIN EventRegistrations ER ON E.EventID = ER.EventID
            GROUP BY E.EventName, V.VenueName, V.Capacity", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                // Clear and Populate Chart
                chartAvailableSpace.Series["AvailableSpace"].Points.Clear();
                foreach (DataRow row in dt.Rows)
                {
                    string eventName = row["EventName"].ToString();
                    int available = Convert.ToInt32(row["AvailableSpace"]);
                    chartAvailableSpace.Series["AvailableSpace"].Points.AddXY(eventName, available);
                }
            }
        }

        private void viewreports_Load(object sender, EventArgs e)
        {

        }
    }
}
