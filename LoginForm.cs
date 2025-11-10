using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace Voltes
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            this.AcceptButton = btnLogin; // Allow Enter key to login
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            try
            {
                // Center the form
                this.CenterToScreen();

                // Set password character
                txtPassword.PasswordChar = '●';

                // Focus on username textbox
                txtUsername.Focus();

                // Test database connection
                if (!DatabaseHelper.TestConnection())
                {
                    MessageBox.Show("⚠️ Cannot connect to database!\n\n" +
                        "Please check your database connection settings.",
                        "Database Connection Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading login form: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(txtUsername.Text))
                {
                    MessageBox.Show("Please enter your username.",
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtUsername.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    MessageBox.Show("Please enter your password.",
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.Focus();
                    return;
                }

                // Show loading cursor
                this.Cursor = Cursors.WaitCursor;

                // Authenticate user
                string username = txtUsername.Text.Trim();
                string password = txtPassword.Text;

                DataTable userResult = DatabaseHelper.AuthenticateUser(username, password);

                if (userResult.Rows.Count > 0)
                {
                    // Login successful
                    DataRow userRow = userResult.Rows[0];
                    int userId = Convert.ToInt32(userRow["user_id"]);
                    string fullName = userRow["full_name"].ToString();
                    string role = userRow["role"].ToString();

                    // Update last login
                    DatabaseHelper.UpdateLastLogin(userId);

                    // Store current user info in static class
                    CurrentUser.UserId = userId;
                    CurrentUser.Username = username;
                    CurrentUser.FullName = fullName;
                    CurrentUser.Role = role;

                    // Show success message
                    MessageBox.Show($"✓ Welcome, {fullName}!\n\n" +
                        $"Role: {role}\n" +
                        $"Login Time: {DateTime.Now:yyyy-MM-dd hh:mm:ss tt}",
                        "Login Successful",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // Log the login action
                   

                    // Open appropriate form based on role
                    this.Hide();

                    if (role == "Admin")
                    {
                        Form1 adminForm = new Form1();
                        adminForm.FormClosed += (s, args) => this.Close();
                        adminForm.Show();
                    }
                    else if (role == "Receptionist")
                    {
                        BookAppointmentForm appointmentForm = new BookAppointmentForm(userId, username);
                        appointmentForm.Show();
                    }
                }
                else
                {
                    // Login failed
                    MessageBox.Show("❌ Invalid username or password!\n\n" +
                        "Please check your credentials and try again.",
                        "Login Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Login error:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            try
            {
                SignUpForm signUpForm = new SignUpForm();
                signUpForm.ShowDialog();

                // If signup was successful, focus on username textbox
                if (signUpForm.DialogResult == DialogResult.OK)
                {
                    txtUsername.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening sign up form: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to exit?",
                "Confirm Exit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            // Toggle password visibility
            txtPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '●';
        }

        private void lblForgotPassword_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Please contact the system administrator to reset your password.\n\n" +
                "Admin Contact: admin@hospital.com",
                "Forgot Password",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Press Enter to login
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnLogin_Click(sender, e);
                e.Handled = true;
            }
        }
    }


    public static class CurrentUser
    {
        public static int UserId { get; set; }
        public static string Username { get; set; }
        public static string FullName { get; set; }
        public static string Role { get; set; }

        public static void Clear()
        {
            UserId = 0;
            Username = string.Empty;
            FullName = string.Empty;
            Role = string.Empty;
        }

        public static bool IsAdmin()
        {
            return Role == "Admin";
        }

        public static bool IsReceptionist()
        {
            return Role == "Receptionist";
        }
    }
}