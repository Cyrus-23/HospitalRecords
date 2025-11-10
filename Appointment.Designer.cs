using System.Drawing;
using System.Windows.Forms;
using System;
using Org.BouncyCastle.Asn1.Crmf;
using static System.Net.Mime.MediaTypeNames;
using System.Xml.Linq;

namespace Voltes
{
    partial class BookAppointmentForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            label1 = new Label();
            groupBox1 = new GroupBox();
            btnReport = new Button();
            btnClose = new Button();
            btnClearAppointment = new Button();
            btnCancelAppointment = new Button();
            btnReschedule = new Button();
            btnBookAppointment = new Button();
            cboAppointmentStatus = new ComboBox();
            label19 = new Label();
            cboTimeSlot = new ComboBox();
            label2 = new Label();
            txtPurpose = new TextBox();
            label3 = new Label();
            dtpAppointmentDate = new DateTimePicker();
            label4 = new Label();
            cboAppointmentDoctor = new ComboBox();
            label5 = new Label();
            cboAppointmentPatient = new ComboBox();
            label6 = new Label();
            txtAppointmentID = new TextBox();
            label7 = new Label();
            label8 = new Label();
            groupBox2 = new GroupBox();
            btnSearchAppointment = new Button();
            txtSearchAppointments = new TextBox();
            label9 = new Label();
            groupBox3 = new GroupBox();
            dgvAppointments = new DataGridView();
            label10 = new Label();
            pnlHeader.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAppointments).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.BorderStyle = BorderStyle.FixedSingle;
            pnlHeader.Controls.Add(label1);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(884, 76);
            pnlHeader.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label1.ForeColor = Color.RoyalBlue;
            label1.Location = new Point(250, 15);
            label1.Name = "label1";
            label1.Size = new Size(337, 41);
            label1.TabIndex = 0;
            label1.Text = "📅 Book Appointment";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.White;
            groupBox1.Controls.Add(btnReport);
            groupBox1.Controls.Add(btnClose);
            groupBox1.Controls.Add(btnClearAppointment);
            groupBox1.Controls.Add(btnCancelAppointment);
            groupBox1.Controls.Add(btnReschedule);
            groupBox1.Controls.Add(btnBookAppointment);
            groupBox1.Controls.Add(cboAppointmentStatus);
            groupBox1.Controls.Add(label19);
            groupBox1.Controls.Add(cboTimeSlot);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtPurpose);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(dtpAppointmentDate);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(cboAppointmentDoctor);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(cboAppointmentPatient);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(txtAppointmentID);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label8);
            groupBox1.Location = new Point(12, 95);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(860, 403);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            // 
            // btnReport
            // 
            btnReport.Location = new Point(743, 26);
            btnReport.Name = "btnReport";
            btnReport.Size = new Size(94, 29);
            btnReport.TabIndex = 30;
            btnReport.Text = "Report";
            btnReport.UseVisualStyleBackColor = true;
            btnReport.Click += btnReport_Click;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.Crimson;
            btnClose.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(715, 330);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(107, 50);
            btnClose.TabIndex = 29;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            // 
            // btnClearAppointment
            // 
            btnClearAppointment.BackColor = Color.Gray;
            btnClearAppointment.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnClearAppointment.ForeColor = Color.White;
            btnClearAppointment.Location = new Point(588, 330);
            btnClearAppointment.Name = "btnClearAppointment";
            btnClearAppointment.Size = new Size(119, 50);
            btnClearAppointment.TabIndex = 28;
            btnClearAppointment.Text = "Clear";
            btnClearAppointment.UseVisualStyleBackColor = false;
            btnClearAppointment.Click += btnClearAppointment_Click;
            // 
            // btnCancelAppointment
            // 
            btnCancelAppointment.BackColor = Color.Red;
            btnCancelAppointment.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnCancelAppointment.ForeColor = Color.White;
            btnCancelAppointment.Location = new Point(401, 331);
            btnCancelAppointment.Name = "btnCancelAppointment";
            btnCancelAppointment.Size = new Size(172, 50);
            btnCancelAppointment.TabIndex = 27;
            btnCancelAppointment.Text = "Cancel Appointment";
            btnCancelAppointment.UseVisualStyleBackColor = false;
            btnCancelAppointment.Click += btnCancelAppointment_Click;
            // 
            // btnReschedule
            // 
            btnReschedule.BackColor = Color.FromArgb(255, 128, 0);
            btnReschedule.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnReschedule.ForeColor = Color.White;
            btnReschedule.Location = new Point(210, 330);
            btnReschedule.Name = "btnReschedule";
            btnReschedule.Size = new Size(162, 50);
            btnReschedule.TabIndex = 26;
            btnReschedule.Text = "Reschedule";
            btnReschedule.UseVisualStyleBackColor = false;
            btnReschedule.Click += btnReschedule_Click;
            // 
            // btnBookAppointment
            // 
            btnBookAppointment.BackColor = Color.Green;
            btnBookAppointment.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            btnBookAppointment.ForeColor = Color.White;
            btnBookAppointment.Location = new Point(27, 330);
            btnBookAppointment.Name = "btnBookAppointment";
            btnBookAppointment.Size = new Size(160, 50);
            btnBookAppointment.TabIndex = 25;
            btnBookAppointment.Text = "Book Appointment";
            btnBookAppointment.UseVisualStyleBackColor = false;
            btnBookAppointment.Click += btnBookAppointment_Click;
            // 
            // cboAppointmentStatus
            // 
            cboAppointmentStatus.Font = new Font("Segoe UI", 10.8F);
            cboAppointmentStatus.FormattingEnabled = true;
            cboAppointmentStatus.Location = new Point(608, 210);
            cboAppointmentStatus.Name = "cboAppointmentStatus";
            cboAppointmentStatus.Size = new Size(229, 33);
            cboAppointmentStatus.TabIndex = 22;
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Font = new Font("Segoe UI", 10.8F);
            label19.Location = new Point(608, 173);
            label19.Name = "label19";
            label19.Size = new Size(60, 25);
            label19.TabIndex = 21;
            label19.Text = "Status";
            // 
            // cboTimeSlot
            // 
            cboTimeSlot.Font = new Font("Segoe UI", 10.8F);
            cboTimeSlot.FormattingEnabled = true;
            cboTimeSlot.Location = new Point(344, 210);
            cboTimeSlot.Name = "cboTimeSlot";
            cboTimeSlot.Size = new Size(229, 33);
            cboTimeSlot.TabIndex = 20;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F);
            label2.Location = new Point(344, 173);
            label2.Name = "label2";
            label2.Size = new Size(86, 25);
            label2.TabIndex = 19;
            label2.Text = "Time Slot";
            // 
            // txtPurpose
            // 
            txtPurpose.BorderStyle = BorderStyle.FixedSingle;
            txtPurpose.Font = new Font("Segoe UI", 10.8F);
            txtPurpose.Location = new Point(27, 293);
            txtPurpose.Name = "txtPurpose";
            txtPurpose.PlaceholderText = "Enter purpose of visit...";
            txtPurpose.Size = new Size(810, 31);
            txtPurpose.TabIndex = 17;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.8F);
            label3.Location = new Point(27, 256);
            label3.Name = "label3";
            label3.Size = new Size(137, 25);
            label3.TabIndex = 16;
            label3.Text = "Purpose of Visit";
            // 
            // dtpAppointmentDate
            // 
            dtpAppointmentDate.Font = new Font("Segoe UI", 10.8F);
            dtpAppointmentDate.Location = new Point(27, 210);
            dtpAppointmentDate.Name = "dtpAppointmentDate";
            dtpAppointmentDate.Size = new Size(287, 31);
            dtpAppointmentDate.TabIndex = 15;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.8F);
            label4.Location = new Point(27, 173);
            label4.Name = "label4";
            label4.Size = new Size(160, 25);
            label4.TabIndex = 14;
            label4.Text = "Appointment Date";
            // 
            // cboAppointmentDoctor
            // 
            cboAppointmentDoctor.Font = new Font("Segoe UI", 10.8F);
            cboAppointmentDoctor.FormattingEnabled = true;
            cboAppointmentDoctor.Location = new Point(608, 117);
            cboAppointmentDoctor.Name = "cboAppointmentDoctor";
            cboAppointmentDoctor.Size = new Size(229, 33);
            cboAppointmentDoctor.TabIndex = 13;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.8F);
            label5.Location = new Point(608, 84);
            label5.Name = "label5";
            label5.Size = new Size(118, 25);
            label5.TabIndex = 12;
            label5.Text = "Select Doctor";
            // 
            // cboAppointmentPatient
            // 
            cboAppointmentPatient.Font = new Font("Segoe UI", 10.8F);
            cboAppointmentPatient.FormattingEnabled = true;
            cboAppointmentPatient.Location = new Point(344, 117);
            cboAppointmentPatient.Name = "cboAppointmentPatient";
            cboAppointmentPatient.Size = new Size(229, 33);
            cboAppointmentPatient.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.8F);
            label6.Location = new Point(344, 84);
            label6.Name = "label6";
            label6.Size = new Size(116, 25);
            label6.TabIndex = 4;
            label6.Text = "Select Patient";
            // 
            // txtAppointmentID
            // 
            txtAppointmentID.BorderStyle = BorderStyle.FixedSingle;
            txtAppointmentID.Font = new Font("Segoe UI", 10.8F);
            txtAppointmentID.Location = new Point(27, 117);
            txtAppointmentID.Name = "txtAppointmentID";
            txtAppointmentID.ReadOnly = true;
            txtAppointmentID.Size = new Size(287, 31);
            txtAppointmentID.TabIndex = 1;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.8F);
            label7.Location = new Point(27, 84);
            label7.Name = "label7";
            label7.Size = new Size(141, 25);
            label7.TabIndex = 2;
            label7.Text = "Appointment ID";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label8.ForeColor = Color.DeepSkyBlue;
            label8.Location = new Point(21, 23);
            label8.Name = "label8";
            label8.Size = new Size(240, 28);
            label8.TabIndex = 0;
            label8.Text = "Book New Appointment";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.White;
            groupBox2.Controls.Add(btnSearchAppointment);
            groupBox2.Controls.Add(txtSearchAppointments);
            groupBox2.Controls.Add(label9);
            groupBox2.Location = new Point(12, 490);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(860, 130);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            // 
            // btnSearchAppointment
            // 
            btnSearchAppointment.BackColor = Color.DodgerBlue;
            btnSearchAppointment.ForeColor = Color.White;
            btnSearchAppointment.Location = new Point(686, 67);
            btnSearchAppointment.Name = "btnSearchAppointment";
            btnSearchAppointment.Size = new Size(136, 41);
            btnSearchAppointment.TabIndex = 2;
            btnSearchAppointment.Text = "Search";
            btnSearchAppointment.UseVisualStyleBackColor = false;
            btnSearchAppointment.Click += btnSearchAppointment_Click;
            // 
            // txtSearchAppointments
            // 
            txtSearchAppointments.BorderStyle = BorderStyle.FixedSingle;
            txtSearchAppointments.Font = new Font("Segoe UI", 10.8F);
            txtSearchAppointments.Location = new Point(30, 74);
            txtSearchAppointments.Name = "txtSearchAppointments";
            txtSearchAppointments.PlaceholderText = "Search by Appointment ID, Patient ID, or Doctor ID...";
            txtSearchAppointments.Size = new Size(624, 31);
            txtSearchAppointments.TabIndex = 1;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label9.ForeColor = Color.DeepSkyBlue;
            label9.Location = new Point(21, 23);
            label9.Name = "label9";
            label9.Size = new Size(215, 28);
            label9.TabIndex = 0;
            label9.Text = "Search Appointments";
            // 
            // groupBox3
            // 
            groupBox3.BackColor = Color.White;
            groupBox3.Controls.Add(dgvAppointments);
            groupBox3.Controls.Add(label10);
            groupBox3.Location = new Point(12, 635);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(860, 280);
            groupBox3.TabIndex = 3;
            groupBox3.TabStop = false;
            // 
            // dgvAppointments
            // 
            dgvAppointments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAppointments.BackgroundColor = Color.White;
            dgvAppointments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAppointments.GridColor = Color.White;
            dgvAppointments.Location = new Point(6, 58);
            dgvAppointments.MultiSelect = false;
            dgvAppointments.Name = "dgvAppointments";
            dgvAppointments.ReadOnly = true;
            dgvAppointments.RowHeadersWidth = 51;
            dgvAppointments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAppointments.Size = new Size(848, 210);
            dgvAppointments.TabIndex = 1;
            dgvAppointments.CellClick += dgvAppointments_CellClick;
            dgvAppointments.CellContentClick += dgvAppointments_CellContentClick;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label10.ForeColor = Color.DeepSkyBlue;
            label10.Location = new Point(20, 27);
            label10.Name = "label10";
            label10.Size = new Size(146, 28);
            label10.TabIndex = 0;
            label10.Text = "Appointments";
            // 
            // BookAppointmentForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(884, 927);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "BookAppointmentForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Book Appointment - Hospital Records Management System";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAppointments).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label label1;
        private GroupBox groupBox1;
        private TextBox txtAppointmentID;
        private Label label7;
        private Label label8;
        private ComboBox cboAppointmentPatient;
        private Label label6;
        private ComboBox cboAppointmentDoctor;
        private Label label5;
        private DateTimePicker dtpAppointmentDate;
        private Label label4;
        private TextBox txtPurpose;
        private Label label3;
        private ComboBox cboTimeSlot;
        private Label label2;
        private ComboBox cboAppointmentStatus;
        private Label label19;
        private Button btnBookAppointment;
        private Button btnReschedule;
        private Button btnCancelAppointment;
        private Button btnClearAppointment;
        private Button btnClose;
        private GroupBox groupBox2;
        private Button btnSearchAppointment;
        private TextBox txtSearchAppointments;
        private Label label9;
        private GroupBox groupBox3;
        private DataGridView dgvAppointments;
        private Label label10;
        private Button btnReport;
    }
}