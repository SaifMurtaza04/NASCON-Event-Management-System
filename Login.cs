using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace nascon
{
    public partial class Login : Form
    {
        string connectionString = "Data Source=DESKTOP-1RG1AL0\\SQLEXPRESS;Database=nascon;Integrated Security=True";
        // Declare textboxes globally to access them in any method
        private Guna2TextBox txtEmail;
        private Guna2TextBox txtPassword;

        public Login()
        {
            InitializeComponent();
            SetupForm();
        }

        private void SetupForm()
        {
            // Form settings
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(900, 550);
            this.BackColor = Color.White;

            // Left Panel
            Panel leftPanel = new Panel();
            leftPanel.Size = new Size(450, 550);
            leftPanel.BackColor = Color.White;
            leftPanel.Dock = DockStyle.Left;
            this.Controls.Add(leftPanel);

            // Right Panel
            Panel rightPanel = new Panel();
            rightPanel.Dock = DockStyle.Right;
            rightPanel.Size = new Size(450, 500);
            rightPanel.BackgroundImage = Image.FromFile(@"C:\Users\Ashal.Meeqaat\Downloads\nasc.png");
            rightPanel.BackgroundImageLayout = ImageLayout.Zoom;
            this.Controls.Add(rightPanel);

            // Title Label
            Label lblTitle = new Label();
            lblTitle.Text = "Excited for NaSCon? Let’s Begin!";
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Regular);
            lblTitle.ForeColor = Color.Black;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(40, 40);
            leftPanel.Controls.Add(lblTitle);

            // Sign Up Heading
            Label lblSignUp = new Label();
            lblSignUp.Text = "Log in to NaSCon";
            lblSignUp.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblSignUp.ForeColor = Color.Black;
            lblSignUp.AutoSize = true;
            lblSignUp.Location = new Point(40, 80);
            leftPanel.Controls.Add(lblSignUp);

            // Email TextBox
            txtEmail = new Guna2TextBox();
            txtEmail.PlaceholderText = "example@email.com";
            txtEmail.Size = new Size(300, 40);
            txtEmail.Location = new Point(40, 160);
            leftPanel.Controls.Add(txtEmail);

            // Password TextBox
            txtPassword = new Guna2TextBox();
            txtPassword.PlaceholderText = "Password";
            txtPassword.PasswordChar = '●';
            txtPassword.Size = new Size(300, 40);
            txtPassword.Location = new Point(40, 220);
            leftPanel.Controls.Add(txtPassword);

            // Sign Up Button (Login Button)
            Guna2Button btnSignUp = new Guna2Button();
            btnSignUp.Text = "Log In";
            btnSignUp.FillColor = Color.FromArgb(72, 133, 255); // Blue Color
            btnSignUp.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnSignUp.Size = new Size(300, 45);
            btnSignUp.Location = new Point(40, 290);
            btnSignUp.Click += new EventHandler(btnSignUp_Click); // Handle the click event
            leftPanel.Controls.Add(btnSignUp);

            // Sign In Label (Optional - if you have sign up screen)
            Label lblSignIn = new Label();
            lblSignIn.Text = "Have an account? Sign In";
            lblSignIn.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblSignIn.ForeColor = Color.RoyalBlue;
            lblSignIn.AutoSize = true;
            lblSignIn.Location = new Point(120, 470);
            lblSignIn.Cursor = Cursors.Hand;
            leftPanel.Controls.Add(lblSignIn);
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            
            string query = "SELECT * FROM Users WHERE Username = @username AND Password = @password";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {

                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@username", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@password", txtPassword.Text); // In real systems, hash passwords!

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        reader.Read();


                        CurrentUser.UserID = Convert.ToInt32(reader["UserID"]);
                        CurrentUser.Username = reader["Username"].ToString();
                        CurrentUser.Role = reader["Role"].ToString();

                        string role = reader["Role"].ToString();
                        MessageBox.Show($"Login Successful! Welcome {role}");
                        MessageBox.Show($"User: {CurrentUser.Username}, Role: {CurrentUser.Role}");

                        // Navigate to different dashboards based on Role
                        switch (role)
                        {
                            case "Admin":
                                // Open Admin Dashboard
                                admindash adminDashboard = new admindash();
                                adminDashboard.Show();
                                break;
                            case "Organizer":
                                //Open Organizer Dashboard
                               organizerdashboard organizerDashboard = new organizerdashboard();
                                organizerDashboard.Show();
                                break;
                            case "Participant":
                                // Open Participant Dashboard
                                PartcipantDashboard participantDashboard = new PartcipantDashboard();
                                participantDashboard.Show();
                                break;
                            case "Sponsor":
                                //Open Sponsor Dashboard
                               SponsorDashboard sponsorDashboard = new SponsorDashboard();
                                sponsorDashboard.Show();
                                break;
                            case "Judge":
                                // Open Judge Dashboard
                                //JudgeDashboard judgeDashboard = new JudgeDashboard();
                                //judgeDashboard.Show();
                                break;
                        }

                        this.Hide(); // Optionally, hide the login form after successful login
                    }
                    else
                    {
                        MessageBox.Show("Invalid username or password.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }
    }
}
