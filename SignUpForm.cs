using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Voltes
{
    public partial class SignUpForm : Form
    {

        private void SignUpForm_Load(object sender, EventArgs e)
        {
            try
            {
                // Center the form
                this.CenterToScreen();

                // Set password characters
                txtPassword.PasswordChar = '●';
                txtConfirmPassword.PasswordChar = '●';

                // Populate role combo box
                cmbRole.Items.Clear();
                cmbRole.Items.Add("Receptionist");
                cmbRole.Items.Add("Admin");
                cmbRole.SelectedIndex = 0; // Default to Receptionist

                // Focus on full name textbox
                txtFullName.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading sign up form: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                // Validation
                if (!ValidateInputs())
                {
                    return;
                }

                // Show loading cursor
                this.Cursor = Cursors.WaitCursor;

                // Get form data
                string fullName = txtFullName.Text.Trim();
                string email = txtEmail.Text.Trim();
                string username = txtUsername.Text.Trim();
                string password = txtPassword.Text;
                string role = cmbRole.SelectedItem.ToString();

                // Register user
                bool success = DatabaseHelper.RegisterUser(username, password, fullName, email, role);
                if (success)
                {
                    MessageBox.Show($"✓ Account created successfully!\n\n" +
                        $"Username: {username}\n" +
                        $"Role: {role}\n\n" +
                        "You can now login with your credentials.",
                        "Registration Successful",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Registration error:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private bool ValidateInputs()
        {
            // Validate Full Name
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Please enter your full name.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return false;
            }

            if (txtFullName.Text.Trim().Length < 3)
            {
                MessageBox.Show("Full name must be at least 3 characters long.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return false;
            }

            // Validate Email
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Please enter your email address.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }

            if (!IsValidEmail(txtEmail.Text.Trim()))
            {
                MessageBox.Show("Please enter a valid email address.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }

            // Validate Username
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Please enter a username.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return false;
            }

            if (txtUsername.Text.Trim().Length < 4)
            {
                MessageBox.Show("Username must be at least 4 characters long.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return false;
            }

            // Validate Password
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter a password.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return false;
            }

            if (txtPassword.Text.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters long.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return false;
            }

            // Validate Confirm Password
            if (string.IsNullOrWhiteSpace(txtConfirmPassword.Text))
            {
                MessageBox.Show("Please confirm your password.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirmPassword.Focus();
                return false;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Passwords do not match!",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirmPassword.Focus();
                return false;
            }

            // Validate Role
            if (cmbRole.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a role.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbRole.Focus();
                return false;
            }

            return true;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
                return Regex.IsMatch(email, pattern);
            }
            catch
            {
                return false;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to cancel registration?",
                "Confirm Cancel",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            // Toggle password visibility
            txtPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '●';
            txtConfirmPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '●';
        }

        private void txtConfirmPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Press Enter to register
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnRegister_Click(sender, e);
                e.Handled = true;
            }
        }

        private void txtUsername_Leave(object sender, EventArgs e)
        {
            // Check if username already exists
            if (!string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                string username = txtUsername.Text.Trim();
                string query = "SELECT COUNT(*) FROM Users WHERE username=@username";
                MySqlParameter[] parameters = { new MySqlParameter("@username", username) };

                try
                {
                    DataTable dt = DatabaseHelper.GetData(query, parameters);
                    if (dt.Rows.Count > 0)
                    {
                        int count = Convert.ToInt32(dt.Rows[0][0]);
                        if (count > 0)
                        {
                            MessageBox.Show("Username already exists! Please choose a different username.",
                                "Username Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtUsername.Focus();
                            txtUsername.SelectAll();
                        }
                    }
                }
                catch
                {
                    // Silent fail
                }
            }
        }
    }
}