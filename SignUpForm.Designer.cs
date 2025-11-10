using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Voltes
{
    public partial class SignUpForm : Form
    {
        // Controls
        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private Panel pnlMain;
        private GroupBox groupBoxSignUp;
        private Label lblWelcome;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblConfirmPassword;
        private TextBox txtConfirmPassword;
        private Label lblRole;
        private ComboBox cmbRole;
        private CheckBox chkShowPassword;
        private Button btnRegister;
        private Button btnCancel;

        public SignUpForm()
        {
            InitializeComponent();
            this.AcceptButton = btnRegister;
        }

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblSubtitle = new Label();
            lblTitle = new Label();
            pnlMain = new Panel();
            groupBoxSignUp = new GroupBox();
            cmbRole = new ComboBox();
            lblRole = new Label();
            chkShowPassword = new CheckBox();
            btnCancel = new Button();
            btnRegister = new Button();
            txtConfirmPassword = new TextBox();
            lblConfirmPassword = new Label();
            txtPassword = new TextBox();
            txtUsername = new TextBox();
            txtEmail = new TextBox();
            txtFullName = new TextBox();
            lblPassword = new Label();
            lblUsername = new Label();
            lblEmail = new Label();
            lblFullName = new Label();
            lblWelcome = new Label();
            pnlHeader.SuspendLayout();
            pnlMain.SuspendLayout();
            groupBoxSignUp.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // d
            pnlHeader.BackColor = Color.RoyalBlue;
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(500, 100);
            pnlHeader.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.White;
            lblSubtitle.Location = new Point(110, 66);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(278, 23);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Register for Hospital System Access";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(110, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(263, 46);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Create Account";
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.WhiteSmoke;
            pnlMain.Controls.Add(groupBoxSignUp);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(0, 100);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(500, 600);
            pnlMain.TabIndex = 1;
            // 
            // groupBoxSignUp
            // 
            groupBoxSignUp.BackColor = Color.White;
            groupBoxSignUp.Controls.Add(cmbRole);
            groupBoxSignUp.Controls.Add(lblRole);
            groupBoxSignUp.Controls.Add(chkShowPassword);
            groupBoxSignUp.Controls.Add(btnCancel);
            groupBoxSignUp.Controls.Add(btnRegister);
            groupBoxSignUp.Controls.Add(txtConfirmPassword);
            groupBoxSignUp.Controls.Add(lblConfirmPassword);
            groupBoxSignUp.Controls.Add(txtPassword);
            groupBoxSignUp.Controls.Add(txtUsername);
            groupBoxSignUp.Controls.Add(txtEmail);
            groupBoxSignUp.Controls.Add(txtFullName);
            groupBoxSignUp.Controls.Add(lblPassword);
            groupBoxSignUp.Controls.Add(lblUsername);
            groupBoxSignUp.Controls.Add(lblEmail);
            groupBoxSignUp.Controls.Add(lblFullName);
            groupBoxSignUp.Controls.Add(lblWelcome);
            groupBoxSignUp.Location = new Point(50, 20);
            groupBoxSignUp.Name = "groupBoxSignUp";
            groupBoxSignUp.Size = new Size(400, 560);
            groupBoxSignUp.TabIndex = 0;
            groupBoxSignUp.TabStop = false;
            // 
            // cmbRole
            // 
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.Font = new Font("Segoe UI", 10F);
            cmbRole.FormattingEnabled = true;
            cmbRole.Location = new Point(40, 408);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(320, 31);
            cmbRole.TabIndex = 6;
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Font = new Font("Segoe UI", 9F);
            lblRole.Location = new Point(40, 385);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(39, 20);
            lblRole.TabIndex = 6;
            lblRole.Text = "Role";
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Cursor = Cursors.Hand;
            chkShowPassword.Font = new Font("Segoe UI", 9F);
            chkShowPassword.Location = new Point(40, 450);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(132, 24);
            chkShowPassword.TabIndex = 7;
            chkShowPassword.Text = "Show Password";
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Gray;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(205, 490);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(155, 45);
            btnCancel.TabIndex = 9;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.Green;
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(40, 490);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(155, 45);
            btnRegister.TabIndex = 8;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.BorderStyle = BorderStyle.FixedSingle;
            txtConfirmPassword.Font = new Font("Segoe UI", 10F);
            txtConfirmPassword.Location = new Point(40, 345);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.PasswordChar = '●';
            txtConfirmPassword.Size = new Size(320, 30);
            txtConfirmPassword.TabIndex = 5;
            txtConfirmPassword.KeyPress += txtConfirmPassword_KeyPress;
            // 
            // lblConfirmPassword
            // 
            lblConfirmPassword.AutoSize = true;
            lblConfirmPassword.Font = new Font("Segoe UI", 9F);
            lblConfirmPassword.Location = new Point(40, 322);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.Size = new Size(127, 20);
            lblConfirmPassword.TabIndex = 5;
            lblConfirmPassword.Text = "Confirm Password";
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.Location = new Point(40, 282);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.Size = new Size(320, 30);
            txtPassword.TabIndex = 4;
            // 
            // txtUsername
            // 
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font = new Font("Segoe UI", 10F);
            txtUsername.Location = new Point(40, 219);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(320, 30);
            txtUsername.TabIndex = 3;
            txtUsername.Leave += txtUsername_Leave;
            // 
            // txtEmail
            // 
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 10F);
            txtEmail.Location = new Point(40, 156);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(320, 30);
            txtEmail.TabIndex = 2;
            // 
            // txtFullName
            // 
            txtFullName.BorderStyle = BorderStyle.FixedSingle;
            txtFullName.Font = new Font("Segoe UI", 10F);
            txtFullName.Location = new Point(40, 93);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(320, 30);
            txtFullName.TabIndex = 1;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 9F);
            lblPassword.Location = new Point(40, 259);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(70, 20);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "Password";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 9F);
            lblUsername.Location = new Point(40, 196);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(75, 20);
            lblUsername.TabIndex = 3;
            lblUsername.Text = "Username";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9F);
            lblEmail.Location = new Point(40, 133);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(103, 20);
            lblEmail.TabIndex = 2;
            lblEmail.Text = "Email Address";
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Segoe UI", 9F);
            lblFullName.Location = new Point(40, 70);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(76, 20);
            lblFullName.TabIndex = 1;
            lblFullName.Text = "Full Name";
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.Green;
            lblWelcome.Location = new Point(100, 20);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(186, 32);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Sign Up Today!";
            // 
            // SignUpForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(500, 700);
            Controls.Add(pnlMain);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "SignUpForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hospital System - Sign Up";
            Load += SignUpForm_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlMain.ResumeLayout(false);
            groupBoxSignUp.ResumeLayout(false);
            groupBoxSignUp.PerformLayout();
            ResumeLayout(false);
        }
    }

}