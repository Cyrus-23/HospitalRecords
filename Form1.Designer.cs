namespace Voltes
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBoxPrintPrescriptionSelect = new GroupBox();
            lblSelectPrescriptionTitle = new Label();
            lblSelectPrescriptionID = new Label();
            cboPrintPrescriptionID = new ComboBox();
            btnLoadPrescription = new Button();
            btnRefreshPrescriptions = new Button();
            groupBoxPrescriptionPreview = new GroupBox();  // ADD THIS
            lblPrescriptionPreviewTitle = new Label();     // ADD THIS
            txtPrescriptionPreview = new TextBox();        // ADD THIS
            btnPrintSelectedPrescription = new Button();   // ADD THIS
            btnClearPreview = new Button();                // ADD THIS
            label1 = new Label();
            tabPage1 = new TabControl();
            label1 = new Label();
            tabPage1 = new TabControl();
            tabPagePatients = new TabPage();
            groupBox3 = new GroupBox();
            label8 = new Label();
            dgvPatients = new DataGridView();
            groupBox2 = new GroupBox();
            btnSearchPatient = new Button();
            txtSearchPatient = new TextBox();
            label7 = new Label();
            groupBox1 = new GroupBox();
            dtpDateOfBirth = new DateTimePicker();
            label6 = new Label();
            btnClearPatient = new Button();
            btnDeletePatient = new Button();
            btnUpdatePatient = new Button();
            btnAddPatient = new Button();
            label5 = new Label();
            txtPatientName = new TextBox();
            lblPatientName = new Label();
            txtContactNumber = new TextBox();
            txtPatientID = new TextBox();
            label3 = new Label();
            lblPatientID = new Label();
            tabPageDoctors = new TabPage();
            groupBoxDoctorRecords = new GroupBox();
            dgvDoctors = new DataGridView();
            labelDoctorRecords = new Label();
            groupBoxDoctorSearch = new GroupBox();
            btnSearchDoctor = new Button();
            txtSearchDoctor = new TextBox();
            labelDoctorSearch = new Label();
            groupBoxDoctorInfo = new GroupBox();
            btnClearDoctor = new Button();
            btnDeleteDoctor = new Button();
            btnUpdateDoctor = new Button();
            btnAddDoctor = new Button();
            txtSpecialization = new TextBox();
            lblSpecialization = new Label();
            txtDoctorName = new TextBox();
            lblDoctorName = new Label();
            txtDoctorID = new TextBox();
            lblDoctorID = new Label();
            labelDoctorInfo = new Label();
            tabPageVisits = new TabPage();
            groupBox6 = new GroupBox();
            dgvVisits = new DataGridView();
            label16 = new Label();
            groupBox5 = new GroupBox();
            btnSearchVisit = new Button();
            txtSearchVisit = new TextBox();
            label15 = new Label();
            groupBox4 = new GroupBox();
            label18 = new Label();
            label17 = new Label();
            txtNameD = new TextBox();
            txtNameP = new TextBox();
            txtTreatment = new TextBox();
            label14 = new Label();
            txtDiagnosis = new TextBox();
            label13 = new Label();
            dtpDateOfVisit = new DateTimePicker();
            label12 = new Label();
            cboDoctorID = new ComboBox();
            label11 = new Label();
            cboPatientID = new ComboBox();
            btnClearVisit = new Button();
            btnDeleteVisit = new Button();
            btnUpdateVisit = new Button();
            btnAddVisit = new Button();
            label2 = new Label();
            label4 = new Label();
            txtVisitID = new TextBox();
            label9 = new Label();
            label10 = new Label();
            tabPageAppointment = new TabPage();
            groupBox9 = new GroupBox();
            dgvAppointments = new DataGridView();
            label29 = new Label();
            groupBox8 = new GroupBox();
            btnSearchAppointment = new Button();
            txtSearchAppointments = new TextBox();
            label20 = new Label();
            groupBox7 = new GroupBox();
            btnReports = new Button();
            txtPurpose = new TextBox();
            cboAppointmentStatus = new ComboBox();
            label19 = new Label();
            cboTimeSlot = new ComboBox();
            label21 = new Label();
            label22 = new Label();
            dtpAppointmentDate = new DateTimePicker();
            label23 = new Label();
            cboAppointmentDoctor = new ComboBox();
            label24 = new Label();
            cboAppointmentPatient = new ComboBox();
            btnClearAppointment = new Button();
            btnCancelAppointment = new Button();
            btnReschedule = new Button();
            btnBookAppointment = new Button();
            label25 = new Label();
            label26 = new Label();
            txtAppointmentID = new TextBox();
            label27 = new Label();
            label28 = new Label();
            tabPageDoctorSchedule = new TabPage();
            groupBox12 = new GroupBox();
            btnSearchSchedule = new Button();
            txtSearchSchedule = new TextBox();
            dgvSchedules = new DataGridView();
            label39 = new Label();
            groupBox11 = new GroupBox();
            dgvWeeklyView = new DataGridView();
            label32 = new Label();
            groupBox10 = new GroupBox();
            txtEndTime = new TextBox();
            txtStartTime = new TextBox();
            cboDayOfWeek = new ComboBox();
            label36 = new Label();
            cboScheduleStatus = new ComboBox();
            label30 = new Label();
            label31 = new Label();
            label33 = new Label();
            cboScheduleDoctor = new ComboBox();
            label34 = new Label();
            btnClearSchedule = new Button();
            btnDeleteSchedule = new Button();
            btnUpdateSchedule = new Button();
            btnAddSchedule = new Button();
            label35 = new Label();
            txtScheduleID = new TextBox();
            label37 = new Label();
            label38 = new Label();
            tabPagePrescription = new TabPage();
            label42 = new Label();
            label41 = new Label();
            lblName2 = new Label();
            txtPrescriptionTreatment = new TextBox();
            txtPrescriptionDiagnosis = new TextBox();
            txtPresiptionName = new TextBox();
            groupBoxPrescriptionActions = new GroupBox();
            btnSavePrescription = new Button();
            btnPrintPrescription = new Button();
            btnCancelPrescription = new Button();
            btnNewPrescription = new Button();
            groupBoxPrescriptionDoctorInfo = new GroupBox();
            cmbDoctorsPrescription = new ComboBox();
            lblDoctorInfoTitlePres = new Label();
            lblPresDoctor = new Label();
            lblLicenseNumber = new Label();
            txtDocId = new TextBox();
            chkSignatureRequired = new CheckBox();
            groupBoxMedicineList = new GroupBox();
            lblMedicineListTitle = new Label();
            dgvPrescriptionMedicines = new DataGridView();
            btnAddPrescriptionMedicine = new Button();
            btnRemovePrescriptionMedicine = new Button();
            btnClearPrescriptionMedicines = new Button();
            groupBoxPrescriptionHeader = new GroupBox();
            cboConsultationID = new ComboBox();
            lblPrescriptionTitle = new Label();
            lblPrescriptionID = new Label();
            txtPrescriptionID = new TextBox();
            btnGeneratePresID = new Button();
            lblConsultationID = new Label();
            btnSearchConsultation = new Button();
            lblValidUntil = new Label();
            dtpValidUntil = new DateTimePicker();
            lblPrescriptionDate = new Label();
            dtpPrescriptionDate = new DateTimePicker();
            tabPageInventory = new TabPage();
            groupBoxInventoryActions = new GroupBox();
            btnAddInventoryMedicine = new Button();
            btnUpdateInventoryMedicine = new Button();
            btnDeleteInventoryMedicine = new Button();
            btnClearInventoryMedicine = new Button();
            groupBoxMedicineDetails = new GroupBox();
            lblMedicineDetailsTitle = new Label();
            lblMedicineID = new Label();
            txtMedicineID = new TextBox();
            lblMedicineName = new Label();
            txtMedicineName = new TextBox();
            lblDosageForm = new Label();
            txtDosageForm = new TextBox();
            lblUnitPrice = new Label();
            txtUnitPrice = new TextBox();
            lblStockQty = new Label();
            numStockQty = new NumericUpDown();
            lblReorderLevel = new Label();
            numReorderLevel = new NumericUpDown();
            lblExpiryDate = new Label();
            dtpExpiryDate = new DateTimePicker();
            lblDescription = new Label();
            txtDescription = new TextBox();
            groupBoxInventoryList = new GroupBox();
            lblInventoryTitle = new Label();
            dgvInventory = new DataGridView();
            lblTotalMedicines = new Label();
            lblLowStock = new Label();
            lblOutOfStock = new Label();
            groupBoxInventorySearch = new GroupBox();
            lblInventorySearchTitle = new Label();
            lblSearchMedicine = new Label();
            txtSearchMedicine = new TextBox();
            btnSearchInventory = new Button();
            mySqlCommand1 = new MySql.Data.MySqlClient.MySqlCommand();
            pnlHeader = new Panel();
            mySqlCommand2 = new MySql.Data.MySqlClient.MySqlCommand();
            tabPagePrintPrescription = new TabPage();
            tabPage1.SuspendLayout();
            tabPagePatients.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPatients).BeginInit();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            tabPageDoctors.SuspendLayout();
            groupBoxDoctorRecords.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDoctors).BeginInit();
            groupBoxDoctorSearch.SuspendLayout();
            groupBoxDoctorInfo.SuspendLayout();
            tabPageVisits.SuspendLayout();
            groupBox6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVisits).BeginInit();
            groupBox5.SuspendLayout();
            groupBox4.SuspendLayout();
            tabPageAppointment.SuspendLayout();
            groupBox9.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAppointments).BeginInit();
            groupBox8.SuspendLayout();
            groupBox7.SuspendLayout();
            tabPageDoctorSchedule.SuspendLayout();
            groupBox12.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSchedules).BeginInit();
            groupBox11.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvWeeklyView).BeginInit();
            groupBox10.SuspendLayout();
            tabPagePrescription.SuspendLayout();
            groupBoxPrescriptionActions.SuspendLayout();
            groupBoxPrescriptionDoctorInfo.SuspendLayout();
            groupBoxMedicineList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPrescriptionMedicines).BeginInit();
            groupBoxPrescriptionHeader.SuspendLayout();
            tabPageInventory.SuspendLayout();
            groupBoxInventoryActions.SuspendLayout();
            groupBoxMedicineDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numStockQty).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numReorderLevel).BeginInit();
            groupBoxInventoryList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInventory).BeginInit();
            groupBoxInventorySearch.SuspendLayout();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // tabPagePrintPrescription
            // 
            tabPagePrintPrescription.BackColor = Color.WhiteSmoke;
            tabPagePrintPrescription.Controls.Add(groupBoxPrescriptionPreview);
            tabPagePrintPrescription.Controls.Add(groupBoxPrintPrescriptionSelect);
            tabPagePrintPrescription.Location = new Point(4, 34);
            tabPagePrintPrescription.Name = "tabPagePrintPrescription";
            tabPagePrintPrescription.Padding = new Padding(3);
            tabPagePrintPrescription.Size = new Size(917, 927);
            tabPagePrintPrescription.TabIndex = 7;
            tabPagePrintPrescription.Text = "🖨️Print Prescription";
            tabPagePrintPrescription.UseVisualStyleBackColor = true;
            // 
            // groupBoxPrintPrescriptionSelect
            // 
            groupBoxPrintPrescriptionSelect.BackColor = Color.White;
            groupBoxPrintPrescriptionSelect.Controls.Add(lblSelectPrescriptionTitle);
            groupBoxPrintPrescriptionSelect.Controls.Add(lblSelectPrescriptionID);
            groupBoxPrintPrescriptionSelect.Controls.Add(cboPrintPrescriptionID);
            groupBoxPrintPrescriptionSelect.Controls.Add(btnLoadPrescription);
            groupBoxPrintPrescriptionSelect.Controls.Add(btnRefreshPrescriptions);
            groupBoxPrintPrescriptionSelect.Location = new Point(16, 15);
            groupBoxPrintPrescriptionSelect.Name = "groupBoxPrintPrescriptionSelect";
            groupBoxPrintPrescriptionSelect.Size = new Size(880, 120);
            groupBoxPrintPrescriptionSelect.TabIndex = 0;
            groupBoxPrintPrescriptionSelect.TabStop = false;
            // 
            // lblSelectPrescriptionTitle
            // 
            lblSelectPrescriptionTitle.AutoSize = true;
            lblSelectPrescriptionTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblSelectPrescriptionTitle.ForeColor = Color.DeepSkyBlue;
            lblSelectPrescriptionTitle.Location = new Point(15, 15);
            lblSelectPrescriptionTitle.Name = "lblSelectPrescriptionTitle";
            lblSelectPrescriptionTitle.Size = new Size(182, 28);
            lblSelectPrescriptionTitle.TabIndex = 0;
            lblSelectPrescriptionTitle.Text = "Select Prescription";
            // 
            // lblSelectPrescriptionID
            // 
            lblSelectPrescriptionID.AutoSize = true;
            lblSelectPrescriptionID.Location = new Point(15, 55);
            lblSelectPrescriptionID.Name = "lblSelectPrescriptionID";
            lblSelectPrescriptionID.Size = new Size(128, 25);
            lblSelectPrescriptionID.TabIndex = 1;
            lblSelectPrescriptionID.Text = "Prescription ID:";
            // 
            // cboPrintPrescriptionID
            // 
            cboPrintPrescriptionID.DropDownStyle = ComboBoxStyle.DropDown;
            cboPrintPrescriptionID.FormattingEnabled = true;
            cboPrintPrescriptionID.Location = new Point(160, 52);
            cboPrintPrescriptionID.Name = "cboPrintPrescriptionID";
            cboPrintPrescriptionID.Size = new Size(250, 33);
            cboPrintPrescriptionID.TabIndex = 2;
            // 
            // btnLoadPrescription
            // 
            btnLoadPrescription.BackColor = Color.DodgerBlue;
            btnLoadPrescription.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnLoadPrescription.ForeColor = Color.White;
            btnLoadPrescription.Location = new Point(430, 47);
            btnLoadPrescription.Name = "btnLoadPrescription";
            btnLoadPrescription.Size = new Size(150, 40);
            btnLoadPrescription.TabIndex = 3;
            btnLoadPrescription.Text = "Load Details";
            btnLoadPrescription.UseVisualStyleBackColor = false;
            btnLoadPrescription.Click += btnLoadPrescription_Click;
            // 
            // btnRefreshPrescriptions
            // 
            btnRefreshPrescriptions.BackColor = Color.Gray;
            btnRefreshPrescriptions.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnRefreshPrescriptions.ForeColor = Color.White;
            btnRefreshPrescriptions.Location = new Point(600, 47);
            btnRefreshPrescriptions.Name = "btnRefreshPrescriptions";
            btnRefreshPrescriptions.Size = new Size(120, 40);
            btnRefreshPrescriptions.TabIndex = 4;
            btnRefreshPrescriptions.Text = "Refresh";
            btnRefreshPrescriptions.UseVisualStyleBackColor = false;
            btnRefreshPrescriptions.Click += btnRefreshPrescriptions_Click;
            // 
            // groupBoxPrescriptionPreview
            // 
            groupBoxPrescriptionPreview.BackColor = Color.White;
            groupBoxPrescriptionPreview.Controls.Add(lblPrescriptionPreviewTitle);
            groupBoxPrescriptionPreview.Controls.Add(txtPrescriptionPreview);
            groupBoxPrescriptionPreview.Controls.Add(btnPrintSelectedPrescription);
            groupBoxPrescriptionPreview.Controls.Add(btnClearPreview);
            groupBoxPrescriptionPreview.Location = new Point(16, 145);
            groupBoxPrescriptionPreview.Name = "groupBoxPrescriptionPreview";
            groupBoxPrescriptionPreview.Size = new Size(880, 670);
            groupBoxPrescriptionPreview.TabIndex = 1;
            groupBoxPrescriptionPreview.TabStop = false;
            // 
            // lblPrescriptionPreviewTitle
            // 
            lblPrescriptionPreviewTitle.AutoSize = true;
            lblPrescriptionPreviewTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblPrescriptionPreviewTitle.ForeColor = Color.DeepSkyBlue;
            lblPrescriptionPreviewTitle.Location = new Point(15, 15);
            lblPrescriptionPreviewTitle.Name = "lblPrescriptionPreviewTitle";
            lblPrescriptionPreviewTitle.Size = new Size(197, 28);
            lblPrescriptionPreviewTitle.TabIndex = 0;
            lblPrescriptionPreviewTitle.Text = "Prescription Preview";
            // 
            // txtPrescriptionPreview
            // 
            txtPrescriptionPreview.BackColor = Color.White;
            txtPrescriptionPreview.Font = new Font("Courier New", 10.2F, FontStyle.Regular);
            txtPrescriptionPreview.Location = new Point(15, 55);
            txtPrescriptionPreview.Multiline = true;
            txtPrescriptionPreview.Name = "txtPrescriptionPreview";
            txtPrescriptionPreview.ReadOnly = true;
            txtPrescriptionPreview.ScrollBars = ScrollBars.Vertical;
            txtPrescriptionPreview.Size = new Size(850, 535);
            txtPrescriptionPreview.TabIndex = 1;
            // 
            // btnPrintSelectedPrescription
            // 
            btnPrintSelectedPrescription.BackColor = Color.Green;
            btnPrintSelectedPrescription.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            btnPrintSelectedPrescription.ForeColor = Color.White;
            btnPrintSelectedPrescription.Location = new Point(15, 605);
            btnPrintSelectedPrescription.Name = "btnPrintSelectedPrescription";
            btnPrintSelectedPrescription.Size = new Size(200, 50);
            btnPrintSelectedPrescription.TabIndex = 2;
            btnPrintSelectedPrescription.Text = "🖨️ Print Prescription";
            btnPrintSelectedPrescription.UseVisualStyleBackColor = false;
            btnPrintSelectedPrescription.Click += btnPrintSelectedPrescription_Click;
            // 
            // btnClearPreview
            // 
            btnClearPreview.BackColor = Color.Gray;
            btnClearPreview.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnClearPreview.ForeColor = Color.White;
            btnClearPreview.Location = new Point(230, 605);
            btnClearPreview.Name = "btnClearPreview";
            btnClearPreview.Size = new Size(120, 50);
            btnClearPreview.TabIndex = 3;
            btnClearPreview.Text = "Clear";
            btnClearPreview.UseVisualStyleBackColor = false;
            btnClearPreview.Click += btnClearPreview_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label1.ForeColor = Color.RoyalBlue;
            label1.Location = new Point(154, 15);
            label1.Name = "label1";
            label1.Size = new Size(609, 41);
            label1.TabIndex = 0;
            label1.Text = "🏥 Hospital Records Management System";
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(tabPagePatients);
            tabPage1.Controls.Add(tabPageDoctors);
            tabPage1.Controls.Add(tabPageVisits);
            tabPage1.Controls.Add(tabPageAppointment);
            tabPage1.Controls.Add(tabPageDoctorSchedule);
            tabPage1.Controls.Add(tabPagePrescription);
            tabPage1.Controls.Add(tabPageInventory);
            tabPage1.Controls.Add(tabPagePrintPrescription);
            tabPage1.Font = new Font("Segoe UI", 10.8F);
            tabPage1.Location = new Point(3, 83);
            tabPage1.Name = "tabPage1";
            tabPage1.SelectedIndex = 0;
            tabPage1.Size = new Size(925, 965);
            tabPage1.TabIndex = 1;
            // 
            // tabPagePatients
            // 
            tabPagePatients.BackColor = Color.WhiteSmoke;
            tabPagePatients.Controls.Add(groupBox3);
            tabPagePatients.Controls.Add(groupBox2);
            tabPagePatients.Controls.Add(groupBox1);
            tabPagePatients.Location = new Point(4, 34);
            tabPagePatients.Name = "tabPagePatients";
            tabPagePatients.Padding = new Padding(3);
            tabPagePatients.Size = new Size(917, 927);
            tabPagePatients.TabIndex = 0;
            tabPagePatients.Text = "👤Patients";
            // 
            // groupBox3
            // 
            groupBox3.BackColor = Color.White;
            groupBox3.Controls.Add(label8);
            groupBox3.Controls.Add(dgvPatients);
            groupBox3.Location = new Point(22, 505);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(885, 280);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label8.ForeColor = Color.DeepSkyBlue;
            label8.Location = new Point(21, 41);
            label8.Name = "label8";
            label8.Size = new Size(161, 28);
            label8.TabIndex = 1;
            label8.Text = "Patient Records";
            // 
            // dgvPatients
            // 
            dgvPatients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPatients.BackgroundColor = Color.White;
            dgvPatients.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPatients.GridColor = Color.White;
            dgvPatients.Location = new Point(6, 85);
            dgvPatients.MultiSelect = false;
            dgvPatients.Name = "dgvPatients";
            dgvPatients.ReadOnly = true;
            dgvPatients.RowHeadersWidth = 51;
            dgvPatients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPatients.Size = new Size(872, 183);
            dgvPatients.TabIndex = 2;
            dgvPatients.CellClick += dgvPatients_CellClick;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.White;
            groupBox2.Controls.Add(btnSearchPatient);
            groupBox2.Controls.Add(txtSearchPatient);
            groupBox2.Controls.Add(label7);
            groupBox2.Location = new Point(22, 333);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(859, 149);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            // 
            // btnSearchPatient
            // 
            btnSearchPatient.BackColor = Color.DodgerBlue;
            btnSearchPatient.ForeColor = Color.White;
            btnSearchPatient.Location = new Point(586, 67);
            btnSearchPatient.Name = "btnSearchPatient";
            btnSearchPatient.Size = new Size(136, 41);
            btnSearchPatient.TabIndex = 2;
            btnSearchPatient.Text = "Search";
            btnSearchPatient.UseVisualStyleBackColor = false;
            btnSearchPatient.Click += btnSearchPatient_Click;
            // 
            // txtSearchPatient
            // 
            txtSearchPatient.BorderStyle = BorderStyle.FixedSingle;
            txtSearchPatient.Location = new Point(30, 75);
            txtSearchPatient.Name = "txtSearchPatient";
            txtSearchPatient.PlaceholderText = "Search by patient ID, name, or contact number...";
            txtSearchPatient.Size = new Size(524, 31);
            txtSearchPatient.TabIndex = 1;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label7.ForeColor = Color.DeepSkyBlue;
            label7.Location = new Point(21, 23);
            label7.Name = "label7";
            label7.Size = new Size(158, 28);
            label7.TabIndex = 0;
            label7.Text = "Search Patients";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.White;
            groupBox1.Controls.Add(dtpDateOfBirth);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(btnClearPatient);
            groupBox1.Controls.Add(btnDeletePatient);
            groupBox1.Controls.Add(btnUpdatePatient);
            groupBox1.Controls.Add(btnAddPatient);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtPatientName);
            groupBox1.Controls.Add(lblPatientName);
            groupBox1.Controls.Add(txtContactNumber);
            groupBox1.Controls.Add(txtPatientID);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(lblPatientID);
            groupBox1.Location = new Point(22, 28);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(859, 300);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            // 
            // dtpDateOfBirth
            // 
            dtpDateOfBirth.Location = new Point(21, 172);
            dtpDateOfBirth.MaxDate = new DateTime(2150, 12, 31, 0, 0, 0, 0);
            dtpDateOfBirth.MinDate = new DateTime(1920, 1, 1, 0, 0, 0, 0);
            dtpDateOfBirth.Name = "dtpDateOfBirth";
            dtpDateOfBirth.Size = new Size(250, 31);
            dtpDateOfBirth.TabIndex = 13;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label6.ForeColor = Color.DeepSkyBlue;
            label6.Location = new Point(21, 23);
            label6.Name = "label6";
            label6.Size = new Size(199, 28);
            label6.TabIndex = 12;
            label6.Text = "Patient Information";
            // 
            // btnClearPatient
            // 
            btnClearPatient.BackColor = Color.Gray;
            btnClearPatient.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnClearPatient.ForeColor = Color.White;
            btnClearPatient.Location = new Point(491, 223);
            btnClearPatient.Name = "btnClearPatient";
            btnClearPatient.Size = new Size(107, 43);
            btnClearPatient.TabIndex = 11;
            btnClearPatient.Text = "Clear";
            btnClearPatient.UseVisualStyleBackColor = false;
            btnClearPatient.Click += btnClearPatient_Click;
            // 
            // btnDeletePatient
            // 
            btnDeletePatient.BackColor = Color.Red;
            btnDeletePatient.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnDeletePatient.ForeColor = Color.White;
            btnDeletePatient.Location = new Point(344, 223);
            btnDeletePatient.Name = "btnDeletePatient";
            btnDeletePatient.Size = new Size(129, 43);
            btnDeletePatient.TabIndex = 10;
            btnDeletePatient.Text = "Delete";
            btnDeletePatient.UseVisualStyleBackColor = false;
            btnDeletePatient.Click += btnDeletePatient_Click;
            // 
            // btnUpdatePatient
            // 
            btnUpdatePatient.BackColor = Color.FromArgb(255, 128, 0);
            btnUpdatePatient.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnUpdatePatient.ForeColor = Color.White;
            btnUpdatePatient.Location = new Point(190, 223);
            btnUpdatePatient.Name = "btnUpdatePatient";
            btnUpdatePatient.Size = new Size(149, 43);
            btnUpdatePatient.TabIndex = 9;
            btnUpdatePatient.Text = "Update";
            btnUpdatePatient.UseVisualStyleBackColor = false;
            btnUpdatePatient.Click += btnUpdatePatient_Click;
            // 
            // btnAddPatient
            // 
            btnAddPatient.BackColor = Color.Green;
            btnAddPatient.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            btnAddPatient.ForeColor = Color.White;
            btnAddPatient.Location = new Point(30, 223);
            btnAddPatient.Name = "btnAddPatient";
            btnAddPatient.Size = new Size(154, 43);
            btnAddPatient.TabIndex = 8;
            btnAddPatient.Text = "Add New";
            btnAddPatient.UseVisualStyleBackColor = false;
            btnAddPatient.Click += btnAddPatient_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(397, 133);
            label5.Name = "label5";
            label5.Size = new Size(143, 25);
            label5.TabIndex = 6;
            label5.Text = "Contact Number";
            // 
            // txtPatientName
            // 
            txtPatientName.BorderStyle = BorderStyle.FixedSingle;
            txtPatientName.Location = new Point(397, 92);
            txtPatientName.Name = "txtPatientName";
            txtPatientName.PlaceholderText = "Enter full name";
            txtPatientName.Size = new Size(231, 31);
            txtPatientName.TabIndex = 5;
            // 
            // lblPatientName
            // 
            lblPatientName.AutoSize = true;
            lblPatientName.Location = new Point(397, 57);
            lblPatientName.Name = "lblPatientName";
            lblPatientName.Size = new Size(91, 25);
            lblPatientName.TabIndex = 4;
            lblPatientName.Text = "Full Name";
            // 
            // txtContactNumber
            // 
            txtContactNumber.BorderStyle = BorderStyle.FixedSingle;
            txtContactNumber.Location = new Point(397, 172);
            txtContactNumber.Name = "txtContactNumber";
            txtContactNumber.PlaceholderText = "Enter contact number";
            txtContactNumber.Size = new Size(250, 31);
            txtContactNumber.TabIndex = 3;
            // 
            // txtPatientID
            // 
            txtPatientID.BorderStyle = BorderStyle.FixedSingle;
            txtPatientID.Location = new Point(21, 92);
            txtPatientID.Name = "txtPatientID";
            txtPatientID.ReadOnly = true;
            txtPatientID.Size = new Size(250, 31);
            txtPatientID.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(21, 133);
            label3.Name = "label3";
            label3.Size = new Size(112, 25);
            label3.TabIndex = 1;
            label3.Text = "Date of Birth";
            // 
            // lblPatientID
            // 
            lblPatientID.AutoSize = true;
            lblPatientID.Location = new Point(21, 57);
            lblPatientID.Name = "lblPatientID";
            lblPatientID.Size = new Size(88, 25);
            lblPatientID.TabIndex = 0;
            lblPatientID.Text = "Patient ID";
            // 
            // tabPageDoctors
            // 
            tabPageDoctors.BackColor = Color.WhiteSmoke;
            tabPageDoctors.Controls.Add(groupBoxDoctorRecords);
            tabPageDoctors.Controls.Add(groupBoxDoctorSearch);
            tabPageDoctors.Controls.Add(groupBoxDoctorInfo);
            tabPageDoctors.Location = new Point(4, 34);
            tabPageDoctors.Name = "tabPageDoctors";
            tabPageDoctors.Padding = new Padding(3);
            tabPageDoctors.Size = new Size(917, 927);
            tabPageDoctors.TabIndex = 1;
            tabPageDoctors.Text = "👨‍⚕️Doctors";
            // 
            // groupBoxDoctorRecords
            // 
            groupBoxDoctorRecords.BackColor = Color.White;
            groupBoxDoctorRecords.Controls.Add(dgvDoctors);
            groupBoxDoctorRecords.Controls.Add(labelDoctorRecords);
            groupBoxDoctorRecords.Location = new Point(22, 505);
            groupBoxDoctorRecords.Name = "groupBoxDoctorRecords";
            groupBoxDoctorRecords.Size = new Size(885, 280);
            groupBoxDoctorRecords.TabIndex = 2;
            groupBoxDoctorRecords.TabStop = false;
            // 
            // dgvDoctors
            // 
            dgvDoctors.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDoctors.BackgroundColor = Color.White;
            dgvDoctors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDoctors.GridColor = Color.White;
            dgvDoctors.Location = new Point(6, 85);
            dgvDoctors.MultiSelect = false;
            dgvDoctors.Name = "dgvDoctors";
            dgvDoctors.ReadOnly = true;
            dgvDoctors.RowHeadersWidth = 51;
            dgvDoctors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDoctors.Size = new Size(872, 183);
            dgvDoctors.TabIndex = 1;
            dgvDoctors.CellClick += dgvDoctors_CellClick;
            // 
            // labelDoctorRecords
            // 
            labelDoctorRecords.AutoSize = true;
            labelDoctorRecords.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            labelDoctorRecords.ForeColor = Color.DeepSkyBlue;
            labelDoctorRecords.Location = new Point(21, 41);
            labelDoctorRecords.Name = "labelDoctorRecords";
            labelDoctorRecords.Size = new Size(158, 28);
            labelDoctorRecords.TabIndex = 0;
            labelDoctorRecords.Text = "Doctor Records";
            // 
            // groupBoxDoctorSearch
            // 
            groupBoxDoctorSearch.BackColor = Color.White;
            groupBoxDoctorSearch.Controls.Add(btnSearchDoctor);
            groupBoxDoctorSearch.Controls.Add(txtSearchDoctor);
            groupBoxDoctorSearch.Controls.Add(labelDoctorSearch);
            groupBoxDoctorSearch.Location = new Point(22, 333);
            groupBoxDoctorSearch.Name = "groupBoxDoctorSearch";
            groupBoxDoctorSearch.Size = new Size(859, 149);
            groupBoxDoctorSearch.TabIndex = 1;
            groupBoxDoctorSearch.TabStop = false;
            // 
            // btnSearchDoctor
            // 
            btnSearchDoctor.BackColor = Color.DodgerBlue;
            btnSearchDoctor.ForeColor = Color.White;
            btnSearchDoctor.Location = new Point(586, 67);
            btnSearchDoctor.Name = "btnSearchDoctor";
            btnSearchDoctor.Size = new Size(136, 41);
            btnSearchDoctor.TabIndex = 2;
            btnSearchDoctor.Text = "Search";
            btnSearchDoctor.UseVisualStyleBackColor = false;
            btnSearchDoctor.Click += btnSearchDoctor_Click;
            // 
            // txtSearchDoctor
            // 
            txtSearchDoctor.BorderStyle = BorderStyle.FixedSingle;
            txtSearchDoctor.Location = new Point(30, 75);
            txtSearchDoctor.Name = "txtSearchDoctor";
            txtSearchDoctor.PlaceholderText = "Search by doctor ID, name, or specialization...";
            txtSearchDoctor.Size = new Size(524, 31);
            txtSearchDoctor.TabIndex = 1;
            // 
            // labelDoctorSearch
            // 
            labelDoctorSearch.AutoSize = true;
            labelDoctorSearch.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            labelDoctorSearch.ForeColor = Color.DeepSkyBlue;
            labelDoctorSearch.Location = new Point(21, 23);
            labelDoctorSearch.Name = "labelDoctorSearch";
            labelDoctorSearch.Size = new Size(155, 28);
            labelDoctorSearch.TabIndex = 0;
            labelDoctorSearch.Text = "Search Doctors";
            // 
            // groupBoxDoctorInfo
            // 
            groupBoxDoctorInfo.BackColor = Color.White;
            groupBoxDoctorInfo.Controls.Add(btnClearDoctor);
            groupBoxDoctorInfo.Controls.Add(btnDeleteDoctor);
            groupBoxDoctorInfo.Controls.Add(btnUpdateDoctor);
            groupBoxDoctorInfo.Controls.Add(btnAddDoctor);
            groupBoxDoctorInfo.Controls.Add(txtSpecialization);
            groupBoxDoctorInfo.Controls.Add(lblSpecialization);
            groupBoxDoctorInfo.Controls.Add(txtDoctorName);
            groupBoxDoctorInfo.Controls.Add(lblDoctorName);
            groupBoxDoctorInfo.Controls.Add(txtDoctorID);
            groupBoxDoctorInfo.Controls.Add(lblDoctorID);
            groupBoxDoctorInfo.Controls.Add(labelDoctorInfo);
            groupBoxDoctorInfo.Location = new Point(22, 28);
            groupBoxDoctorInfo.Name = "groupBoxDoctorInfo";
            groupBoxDoctorInfo.Size = new Size(859, 300);
            groupBoxDoctorInfo.TabIndex = 0;
            groupBoxDoctorInfo.TabStop = false;
            // 
            // btnClearDoctor
            // 
            btnClearDoctor.BackColor = Color.Gray;
            btnClearDoctor.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnClearDoctor.ForeColor = Color.White;
            btnClearDoctor.Location = new Point(491, 223);
            btnClearDoctor.Name = "btnClearDoctor";
            btnClearDoctor.Size = new Size(107, 43);
            btnClearDoctor.TabIndex = 10;
            btnClearDoctor.Text = "Clear";
            btnClearDoctor.UseVisualStyleBackColor = false;
            btnClearDoctor.Click += btnClearDoctor_Click;
            // 
            // btnDeleteDoctor
            // 
            btnDeleteDoctor.BackColor = Color.Red;
            btnDeleteDoctor.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnDeleteDoctor.ForeColor = Color.White;
            btnDeleteDoctor.Location = new Point(344, 223);
            btnDeleteDoctor.Name = "btnDeleteDoctor";
            btnDeleteDoctor.Size = new Size(129, 43);
            btnDeleteDoctor.TabIndex = 9;
            btnDeleteDoctor.Text = "Delete";
            btnDeleteDoctor.UseVisualStyleBackColor = false;
            btnDeleteDoctor.Click += btnDeleteDoctor_Click;
            // 
            // btnUpdateDoctor
            // 
            btnUpdateDoctor.BackColor = Color.FromArgb(255, 128, 0);
            btnUpdateDoctor.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnUpdateDoctor.ForeColor = Color.White;
            btnUpdateDoctor.Location = new Point(190, 223);
            btnUpdateDoctor.Name = "btnUpdateDoctor";
            btnUpdateDoctor.Size = new Size(149, 43);
            btnUpdateDoctor.TabIndex = 8;
            btnUpdateDoctor.Text = "Update";
            btnUpdateDoctor.UseVisualStyleBackColor = false;
            btnUpdateDoctor.Click += btnUpdateDoctor_Click;
            // 
            // btnAddDoctor
            // 
            btnAddDoctor.BackColor = Color.Green;
            btnAddDoctor.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            btnAddDoctor.ForeColor = Color.White;
            btnAddDoctor.Location = new Point(30, 223);
            btnAddDoctor.Name = "btnAddDoctor";
            btnAddDoctor.Size = new Size(154, 43);
            btnAddDoctor.TabIndex = 7;
            btnAddDoctor.Text = "Add New";
            btnAddDoctor.UseVisualStyleBackColor = false;
            btnAddDoctor.Click += btnAddDoctor_Click;
            // 
            // txtSpecialization
            // 
            txtSpecialization.BorderStyle = BorderStyle.FixedSingle;
            txtSpecialization.Location = new Point(21, 172);
            txtSpecialization.Name = "txtSpecialization";
            txtSpecialization.PlaceholderText = "Enter specialization";
            txtSpecialization.Size = new Size(250, 31);
            txtSpecialization.TabIndex = 5;
            // 
            // lblSpecialization
            // 
            lblSpecialization.AutoSize = true;
            lblSpecialization.Location = new Point(21, 133);
            lblSpecialization.Name = "lblSpecialization";
            lblSpecialization.Size = new Size(119, 25);
            lblSpecialization.TabIndex = 6;
            lblSpecialization.Text = "Specialization";
            // 
            // txtDoctorName
            // 
            txtDoctorName.BorderStyle = BorderStyle.FixedSingle;
            txtDoctorName.Location = new Point(397, 92);
            txtDoctorName.Name = "txtDoctorName";
            txtDoctorName.PlaceholderText = "Enter full name";
            txtDoctorName.Size = new Size(250, 31);
            txtDoctorName.TabIndex = 3;
            // 
            // lblDoctorName
            // 
            lblDoctorName.AutoSize = true;
            lblDoctorName.Location = new Point(397, 57);
            lblDoctorName.Name = "lblDoctorName";
            lblDoctorName.Size = new Size(91, 25);
            lblDoctorName.TabIndex = 4;
            lblDoctorName.Text = "Full Name";
            // 
            // txtDoctorID
            // 
            txtDoctorID.BorderStyle = BorderStyle.FixedSingle;
            txtDoctorID.Location = new Point(21, 92);
            txtDoctorID.Name = "txtDoctorID";
            txtDoctorID.ReadOnly = true;
            txtDoctorID.Size = new Size(250, 31);
            txtDoctorID.TabIndex = 1;
            // 
            // lblDoctorID
            // 
            lblDoctorID.AutoSize = true;
            lblDoctorID.Location = new Point(21, 57);
            lblDoctorID.Name = "lblDoctorID";
            lblDoctorID.Size = new Size(90, 25);
            lblDoctorID.TabIndex = 2;
            lblDoctorID.Text = "Doctor ID";
            // 
            // labelDoctorInfo
            // 
            labelDoctorInfo.AutoSize = true;
            labelDoctorInfo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            labelDoctorInfo.ForeColor = Color.DeepSkyBlue;
            labelDoctorInfo.Location = new Point(21, 23);
            labelDoctorInfo.Name = "labelDoctorInfo";
            labelDoctorInfo.Size = new Size(196, 28);
            labelDoctorInfo.TabIndex = 0;
            labelDoctorInfo.Text = "Doctor Information";
            // 
            // tabPageVisits
            // 
            tabPageVisits.Controls.Add(groupBox6);
            tabPageVisits.Controls.Add(groupBox5);
            tabPageVisits.Controls.Add(groupBox4);
            tabPageVisits.Location = new Point(4, 34);
            tabPageVisits.Name = "tabPageVisits";
            tabPageVisits.Padding = new Padding(3);
            tabPageVisits.Size = new Size(917, 927);
            tabPageVisits.TabIndex = 2;
            tabPageVisits.Text = "📋Visits";
            tabPageVisits.UseVisualStyleBackColor = true;
            // 
            // groupBox6
            // 
            groupBox6.BackColor = Color.White;
            groupBox6.Controls.Add(dgvVisits);
            groupBox6.Controls.Add(label16);
            groupBox6.Location = new Point(25, 640);
            groupBox6.Name = "groupBox6";
            groupBox6.Size = new Size(885, 220);
            groupBox6.TabIndex = 3;
            groupBox6.TabStop = false;
            // 
            // dgvVisits
            // 
            dgvVisits.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVisits.BackgroundColor = Color.White;
            dgvVisits.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVisits.GridColor = Color.White;
            dgvVisits.Location = new Point(0, 59);
            dgvVisits.MultiSelect = false;
            dgvVisits.Name = "dgvVisits";
            dgvVisits.ReadOnly = true;
            dgvVisits.RowHeadersWidth = 51;
            dgvVisits.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVisits.Size = new Size(872, 140);
            dgvVisits.TabIndex = 1;
            dgvVisits.CellClick += dgvVisits_CellClick;
            dgvVisits.CellContentClick += dgvVisits_CellContentClick;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label16.ForeColor = Color.DeepSkyBlue;
            label16.Location = new Point(21, 27);
            label16.Name = "label16";
            label16.Size = new Size(144, 28);
            label16.TabIndex = 0;
            label16.Text = "Visits Records";
            // 
            // groupBox5
            // 
            groupBox5.BackColor = Color.White;
            groupBox5.Controls.Add(btnSearchVisit);
            groupBox5.Controls.Add(txtSearchVisit);
            groupBox5.Controls.Add(label15);
            groupBox5.Location = new Point(24, 501);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(859, 131);
            groupBox5.TabIndex = 2;
            groupBox5.TabStop = false;
            // 
            // btnSearchVisit
            // 
            btnSearchVisit.BackColor = Color.DodgerBlue;
            btnSearchVisit.ForeColor = Color.White;
            btnSearchVisit.Location = new Point(586, 67);
            btnSearchVisit.Name = "btnSearchVisit";
            btnSearchVisit.Size = new Size(136, 41);
            btnSearchVisit.TabIndex = 2;
            btnSearchVisit.Text = "Search";
            btnSearchVisit.UseVisualStyleBackColor = false;
            btnSearchVisit.Click += btnSearchVisit_Click;
            // 
            // txtSearchVisit
            // 
            txtSearchVisit.BorderStyle = BorderStyle.FixedSingle;
            txtSearchVisit.Location = new Point(30, 75);
            txtSearchVisit.Name = "txtSearchVisit";
            txtSearchVisit.PlaceholderText = "Search by Visit ID, or Doctor ID...";
            txtSearchVisit.Size = new Size(524, 31);
            txtSearchVisit.TabIndex = 1;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label15.ForeColor = Color.DeepSkyBlue;
            label15.Location = new Point(21, 27);
            label15.Name = "label15";
            label15.Size = new Size(123, 28);
            label15.TabIndex = 0;
            label15.Text = "Search Visit";
            // 
            // groupBox4
            // 
            groupBox4.BackColor = Color.White;
            groupBox4.Controls.Add(label18);
            groupBox4.Controls.Add(label17);
            groupBox4.Controls.Add(txtNameD);
            groupBox4.Controls.Add(txtNameP);
            groupBox4.Controls.Add(txtTreatment);
            groupBox4.Controls.Add(label14);
            groupBox4.Controls.Add(txtDiagnosis);
            groupBox4.Controls.Add(label13);
            groupBox4.Controls.Add(dtpDateOfVisit);
            groupBox4.Controls.Add(label12);
            groupBox4.Controls.Add(cboDoctorID);
            groupBox4.Controls.Add(label11);
            groupBox4.Controls.Add(cboPatientID);
            groupBox4.Controls.Add(btnClearVisit);
            groupBox4.Controls.Add(btnDeleteVisit);
            groupBox4.Controls.Add(btnUpdateVisit);
            groupBox4.Controls.Add(btnAddVisit);
            groupBox4.Controls.Add(label2);
            groupBox4.Controls.Add(label4);
            groupBox4.Controls.Add(txtVisitID);
            groupBox4.Controls.Add(label9);
            groupBox4.Controls.Add(label10);
            groupBox4.Location = new Point(24, 5);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(859, 489);
            groupBox4.TabIndex = 1;
            groupBox4.TabStop = false;
            groupBox4.Enter += groupBox4_Enter;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(586, 133);
            label18.Name = "label18";
            label18.Size = new Size(119, 25);
            label18.TabIndex = 23;
            label18.Text = "Doctor Name";
            label18.Click += label18_Click;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(344, 133);
            label17.Name = "label17";
            label17.Size = new Size(117, 25);
            label17.TabIndex = 22;
            label17.Text = "Patient Name";
            label17.Click += label17_Click;
            // 
            // txtNameD
            // 
            txtNameD.BorderStyle = BorderStyle.FixedSingle;
            txtNameD.Location = new Point(583, 169);
            txtNameD.Name = "txtNameD";
            txtNameD.ReadOnly = true;
            txtNameD.Size = new Size(205, 31);
            txtNameD.TabIndex = 21;
            txtNameD.TextChanged += txtNameD_TextChanged;
            // 
            // txtNameP
            // 
            txtNameP.BorderStyle = BorderStyle.FixedSingle;
            txtNameP.Location = new Point(344, 169);
            txtNameP.Name = "txtNameP";
            txtNameP.ReadOnly = true;
            txtNameP.Size = new Size(195, 31);
            txtNameP.TabIndex = 20;
            txtNameP.TextChanged += textBox1_TextChanged;
            // 
            // txtTreatment
            // 
            txtTreatment.Location = new Point(21, 351);
            txtTreatment.Multiline = true;
            txtTreatment.Name = "txtTreatment";
            txtTreatment.PlaceholderText = "Enter Treatment Details...";
            txtTreatment.Size = new Size(452, 33);
            txtTreatment.TabIndex = 19;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(21, 313);
            label14.Name = "label14";
            label14.Size = new Size(90, 25);
            label14.TabIndex = 18;
            label14.Text = "Treatment";
            // 
            // txtDiagnosis
            // 
            txtDiagnosis.Location = new Point(21, 261);
            txtDiagnosis.Multiline = true;
            txtDiagnosis.Name = "txtDiagnosis";
            txtDiagnosis.PlaceholderText = "Enter Diagnosis Details..";
            txtDiagnosis.Size = new Size(452, 33);
            txtDiagnosis.TabIndex = 17;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(21, 233);
            label13.Name = "label13";
            label13.Size = new Size(90, 25);
            label13.TabIndex = 16;
            label13.Text = "Diagnosis";
            // 
            // dtpDateOfVisit
            // 
            dtpDateOfVisit.Location = new Point(21, 183);
            dtpDateOfVisit.Name = "dtpDateOfVisit";
            dtpDateOfVisit.Size = new Size(250, 31);
            dtpDateOfVisit.TabIndex = 15;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(21, 147);
            label12.Name = "label12";
            label12.Size = new Size(109, 25);
            label12.TabIndex = 14;
            label12.Text = "Date of Visit";
            // 
            // cboDoctorID
            // 
            cboDoctorID.Location = new Point(583, 91);
            cboDoctorID.Name = "cboDoctorID";
            cboDoctorID.Size = new Size(206, 33);
            cboDoctorID.TabIndex = 13;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(583, 57);
            label11.Name = "label11";
            label11.Size = new Size(90, 25);
            label11.TabIndex = 12;
            label11.Text = "Doctor ID";
            // 
            // cboPatientID
            // 
            cboPatientID.Location = new Point(344, 91);
            cboPatientID.Name = "cboPatientID";
            cboPatientID.Size = new Size(195, 33);
            cboPatientID.TabIndex = 11;
            // 
            // btnClearVisit
            // 
            btnClearVisit.BackColor = Color.Gray;
            btnClearVisit.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnClearVisit.ForeColor = Color.White;
            btnClearVisit.Location = new Point(491, 419);
            btnClearVisit.Name = "btnClearVisit";
            btnClearVisit.Size = new Size(107, 43);
            btnClearVisit.TabIndex = 10;
            btnClearVisit.Text = "Clear";
            btnClearVisit.UseVisualStyleBackColor = false;
            btnClearVisit.Click += btnClearVisit_Click;
            // 
            // btnDeleteVisit
            // 
            btnDeleteVisit.BackColor = Color.Red;
            btnDeleteVisit.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnDeleteVisit.ForeColor = Color.White;
            btnDeleteVisit.Location = new Point(344, 419);
            btnDeleteVisit.Name = "btnDeleteVisit";
            btnDeleteVisit.Size = new Size(129, 43);
            btnDeleteVisit.TabIndex = 9;
            btnDeleteVisit.Text = "Delete";
            btnDeleteVisit.UseVisualStyleBackColor = false;
            btnDeleteVisit.Click += btnDeleteVisit_Click;
            // 
            // btnUpdateVisit
            // 
            btnUpdateVisit.BackColor = Color.FromArgb(255, 128, 0);
            btnUpdateVisit.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnUpdateVisit.ForeColor = Color.White;
            btnUpdateVisit.Location = new Point(190, 419);
            btnUpdateVisit.Name = "btnUpdateVisit";
            btnUpdateVisit.Size = new Size(149, 43);
            btnUpdateVisit.TabIndex = 8;
            btnUpdateVisit.Text = "Update";
            btnUpdateVisit.UseVisualStyleBackColor = false;
            btnUpdateVisit.Click += btnUpdateVisit_Click;
            // 
            // btnAddVisit
            // 
            btnAddVisit.BackColor = Color.Green;
            btnAddVisit.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            btnAddVisit.ForeColor = Color.White;
            btnAddVisit.Location = new Point(30, 419);
            btnAddVisit.Name = "btnAddVisit";
            btnAddVisit.Size = new Size(154, 43);
            btnAddVisit.TabIndex = 7;
            btnAddVisit.Text = "Add New";
            btnAddVisit.UseVisualStyleBackColor = false;
            btnAddVisit.Click += btnAddVisit_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(21, 133);
            label2.Name = "label2";
            label2.Size = new Size(0, 25);
            label2.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(344, 57);
            label4.Name = "label4";
            label4.Size = new Size(88, 25);
            label4.TabIndex = 4;
            label4.Text = "Patient ID";
            // 
            // txtVisitID
            // 
            txtVisitID.BorderStyle = BorderStyle.FixedSingle;
            txtVisitID.Location = new Point(21, 92);
            txtVisitID.Name = "txtVisitID";
            txtVisitID.ReadOnly = true;
            txtVisitID.Size = new Size(250, 31);
            txtVisitID.TabIndex = 1;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(21, 57);
            label9.Name = "label9";
            label9.Size = new Size(68, 25);
            label9.TabIndex = 2;
            label9.Text = "Visit ID";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label10.ForeColor = Color.DeepSkyBlue;
            label10.Location = new Point(21, 23);
            label10.Name = "label10";
            label10.Size = new Size(173, 28);
            label10.TabIndex = 0;
            label10.Text = "Visit Information";
            label10.Click += label10_Click;
            // 
            // tabPageAppointment
            // 
            tabPageAppointment.Controls.Add(groupBox9);
            tabPageAppointment.Controls.Add(groupBox8);
            tabPageAppointment.Controls.Add(groupBox7);
            tabPageAppointment.Location = new Point(4, 34);
            tabPageAppointment.Name = "tabPageAppointment";
            tabPageAppointment.Padding = new Padding(3);
            tabPageAppointment.Size = new Size(917, 927);
            tabPageAppointment.TabIndex = 3;
            tabPageAppointment.Text = "Appointments";
            tabPageAppointment.UseVisualStyleBackColor = true;
            // 
            // groupBox9
            // 
            groupBox9.BackColor = Color.White;
            groupBox9.Controls.Add(dgvAppointments);
            groupBox9.Controls.Add(label29);
            groupBox9.Location = new Point(16, 597);
            groupBox9.Name = "groupBox9";
            groupBox9.Size = new Size(885, 260);
            groupBox9.TabIndex = 4;
            groupBox9.TabStop = false;
            // 
            // dgvAppointments
            // 
            dgvAppointments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAppointments.BackgroundColor = Color.White;
            dgvAppointments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAppointments.GridColor = Color.White;
            dgvAppointments.Location = new Point(6, 59);
            dgvAppointments.MultiSelect = false;
            dgvAppointments.Name = "dgvAppointments";
            dgvAppointments.ReadOnly = true;
            dgvAppointments.RowHeadersWidth = 51;
            dgvAppointments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAppointments.Size = new Size(872, 183);
            dgvAppointments.TabIndex = 1;
            dgvAppointments.CellClick += dgvAppointments_CellClick;
            // 
            // label29
            // 
            label29.AutoSize = true;
            label29.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label29.ForeColor = Color.DeepSkyBlue;
            label29.Location = new Point(21, 27);
            label29.Name = "label29";
            label29.Size = new Size(222, 28);
            label29.TabIndex = 0;
            label29.Text = "Today's Appointments";
            // 
            // groupBox8
            // 
            groupBox8.BackColor = Color.White;
            groupBox8.Controls.Add(btnSearchAppointment);
            groupBox8.Controls.Add(txtSearchAppointments);
            groupBox8.Controls.Add(label20);
            groupBox8.Location = new Point(16, 433);
            groupBox8.Name = "groupBox8";
            groupBox8.Size = new Size(859, 149);
            groupBox8.TabIndex = 3;
            groupBox8.TabStop = false;
            // 
            // btnSearchAppointment
            // 
            btnSearchAppointment.BackColor = Color.DodgerBlue;
            btnSearchAppointment.ForeColor = Color.White;
            btnSearchAppointment.Location = new Point(586, 67);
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
            txtSearchAppointments.Location = new Point(30, 75);
            txtSearchAppointments.Name = "txtSearchAppointments";
            txtSearchAppointments.PlaceholderText = "Search by ID or Patient...";
            txtSearchAppointments.Size = new Size(524, 31);
            txtSearchAppointments.TabIndex = 1;
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label20.ForeColor = Color.DeepSkyBlue;
            label20.Location = new Point(21, 23);
            label20.Name = "label20";
            label20.Size = new Size(215, 28);
            label20.TabIndex = 0;
            label20.Text = "Search Appointments";
            // 
            // groupBox7
            // 
            groupBox7.BackColor = Color.White;
            groupBox7.Controls.Add(btnReports);
            groupBox7.Controls.Add(txtPurpose);
            groupBox7.Controls.Add(cboAppointmentStatus);
            groupBox7.Controls.Add(label19);
            groupBox7.Controls.Add(cboTimeSlot);
            groupBox7.Controls.Add(label21);
            groupBox7.Controls.Add(label22);
            groupBox7.Controls.Add(dtpAppointmentDate);
            groupBox7.Controls.Add(label23);
            groupBox7.Controls.Add(cboAppointmentDoctor);
            groupBox7.Controls.Add(label24);
            groupBox7.Controls.Add(cboAppointmentPatient);
            groupBox7.Controls.Add(btnClearAppointment);
            groupBox7.Controls.Add(btnCancelAppointment);
            groupBox7.Controls.Add(btnReschedule);
            groupBox7.Controls.Add(btnBookAppointment);
            groupBox7.Controls.Add(label25);
            groupBox7.Controls.Add(label26);
            groupBox7.Controls.Add(txtAppointmentID);
            groupBox7.Controls.Add(label27);
            groupBox7.Controls.Add(label28);
            groupBox7.Location = new Point(16, 5);
            groupBox7.Name = "groupBox7";
            groupBox7.Size = new Size(859, 421);
            groupBox7.TabIndex = 2;
            groupBox7.TabStop = false;
            // 
            // btnReports
            // 
            btnReports.Location = new Point(759, 23);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(94, 45);
            btnReports.TabIndex = 24;
            btnReports.Text = "Reports";
            btnReports.UseVisualStyleBackColor = true;
            btnReports.Click += btnReports_Click;
            // 
            // txtPurpose
            // 
            txtPurpose.Location = new Point(21, 273);
            txtPurpose.Name = "txtPurpose";
            txtPurpose.Size = new Size(306, 31);
            txtPurpose.TabIndex = 23;
            // 
            // cboAppointmentStatus
            // 
            cboAppointmentStatus.FormattingEnabled = true;
            cboAppointmentStatus.Location = new Point(555, 261);
            cboAppointmentStatus.Name = "cboAppointmentStatus";
            cboAppointmentStatus.Size = new Size(195, 33);
            cboAppointmentStatus.TabIndex = 22;
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(344, 155);
            label19.Name = "label19";
            label19.Size = new Size(86, 25);
            label19.TabIndex = 21;
            label19.Text = "Time Slot";
            // 
            // cboTimeSlot
            // 
            cboTimeSlot.FormattingEnabled = true;
            cboTimeSlot.Location = new Point(344, 183);
            cboTimeSlot.Name = "cboTimeSlot";
            cboTimeSlot.Size = new Size(195, 33);
            cboTimeSlot.TabIndex = 20;
            cboTimeSlot.SelectedIndexChanged += cboTimeSlot_SelectedIndexChanged;
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Location = new Point(555, 219);
            label21.Name = "label21";
            label21.Size = new Size(60, 25);
            label21.TabIndex = 18;
            label21.Text = "Status";
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Location = new Point(21, 233);
            label22.Name = "label22";
            label22.Size = new Size(137, 25);
            label22.TabIndex = 16;
            label22.Text = "Purpose of Visit";
            // 
            // dtpAppointmentDate
            // 
            dtpAppointmentDate.Location = new Point(21, 183);
            dtpAppointmentDate.Name = "dtpAppointmentDate";
            dtpAppointmentDate.Size = new Size(250, 31);
            dtpAppointmentDate.TabIndex = 15;
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Location = new Point(21, 147);
            label23.Name = "label23";
            label23.Size = new Size(160, 25);
            label23.TabIndex = 14;
            label23.Text = "Appointment Date";
            // 
            // cboAppointmentDoctor
            // 
            cboAppointmentDoctor.FormattingEnabled = true;
            cboAppointmentDoctor.Location = new Point(583, 91);
            cboAppointmentDoctor.Name = "cboAppointmentDoctor";
            cboAppointmentDoctor.Size = new Size(206, 33);
            cboAppointmentDoctor.TabIndex = 13;
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.Location = new Point(583, 57);
            label24.Name = "label24";
            label24.Size = new Size(118, 25);
            label24.TabIndex = 12;
            label24.Text = "Select Doctor";
            // 
            // cboAppointmentPatient
            // 
            cboAppointmentPatient.FormattingEnabled = true;
            cboAppointmentPatient.Location = new Point(344, 91);
            cboAppointmentPatient.Name = "cboAppointmentPatient";
            cboAppointmentPatient.Size = new Size(195, 33);
            cboAppointmentPatient.TabIndex = 11;
            // 
            // btnClearAppointment
            // 
            btnClearAppointment.BackColor = Color.Gray;
            btnClearAppointment.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnClearAppointment.ForeColor = Color.White;
            btnClearAppointment.Location = new Point(645, 331);
            btnClearAppointment.Name = "btnClearAppointment";
            btnClearAppointment.Size = new Size(107, 67);
            btnClearAppointment.TabIndex = 10;
            btnClearAppointment.Text = "Clear";
            btnClearAppointment.UseVisualStyleBackColor = false;
            btnClearAppointment.Click += btnClearAppointment_Click;
            // 
            // btnCancelAppointment
            // 
            btnCancelAppointment.BackColor = Color.Red;
            btnCancelAppointment.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnCancelAppointment.ForeColor = Color.White;
            btnCancelAppointment.Location = new Point(450, 331);
            btnCancelAppointment.Name = "btnCancelAppointment";
            btnCancelAppointment.Size = new Size(129, 67);
            btnCancelAppointment.TabIndex = 9;
            btnCancelAppointment.Text = "Cancel Appointment";
            btnCancelAppointment.UseVisualStyleBackColor = false;
            btnCancelAppointment.Click += btnCancelAppointment_Click;
            // 
            // btnReschedule
            // 
            btnReschedule.BackColor = Color.FromArgb(255, 128, 0);
            btnReschedule.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnReschedule.ForeColor = Color.White;
            btnReschedule.Location = new Point(243, 331);
            btnReschedule.Name = "btnReschedule";
            btnReschedule.Size = new Size(149, 67);
            btnReschedule.TabIndex = 8;
            btnReschedule.Text = "Reschedule";
            btnReschedule.UseVisualStyleBackColor = false;
            btnReschedule.Click += btnReschedule_Click;
            // 
            // btnBookAppointment
            // 
            btnBookAppointment.BackColor = Color.Green;
            btnBookAppointment.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            btnBookAppointment.ForeColor = Color.White;
            btnBookAppointment.Location = new Point(27, 331);
            btnBookAppointment.Name = "btnBookAppointment";
            btnBookAppointment.Size = new Size(154, 67);
            btnBookAppointment.TabIndex = 7;
            btnBookAppointment.Text = "Book Appointment";
            btnBookAppointment.UseVisualStyleBackColor = false;
            btnBookAppointment.Click += btnBookAppointment_Click;
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.Location = new Point(21, 133);
            label25.Name = "label25";
            label25.Size = new Size(0, 25);
            label25.TabIndex = 6;
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Location = new Point(344, 57);
            label26.Name = "label26";
            label26.Size = new Size(116, 25);
            label26.TabIndex = 4;
            label26.Text = "Select Patient";
            // 
            // txtAppointmentID
            // 
            txtAppointmentID.BorderStyle = BorderStyle.FixedSingle;
            txtAppointmentID.Location = new Point(21, 92);
            txtAppointmentID.Name = "txtAppointmentID";
            txtAppointmentID.ReadOnly = true;
            txtAppointmentID.Size = new Size(250, 31);
            txtAppointmentID.TabIndex = 1;
            // 
            // label27
            // 
            label27.AutoSize = true;
            label27.Location = new Point(21, 57);
            label27.Name = "label27";
            label27.Size = new Size(141, 25);
            label27.TabIndex = 2;
            label27.Text = "Appointment ID";
            // 
            // label28
            // 
            label28.AutoSize = true;
            label28.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label28.ForeColor = Color.DeepSkyBlue;
            label28.Location = new Point(21, 23);
            label28.Name = "label28";
            label28.Size = new Size(240, 28);
            label28.TabIndex = 0;
            label28.Text = "Book New Appointment";
            // 
            // tabPageDoctorSchedule
            // 
            tabPageDoctorSchedule.Controls.Add(groupBox12);
            tabPageDoctorSchedule.Controls.Add(groupBox11);
            tabPageDoctorSchedule.Controls.Add(groupBox10);
            tabPageDoctorSchedule.Location = new Point(4, 34);
            tabPageDoctorSchedule.Name = "tabPageDoctorSchedule";
            tabPageDoctorSchedule.Padding = new Padding(3);
            tabPageDoctorSchedule.Size = new Size(917, 927);
            tabPageDoctorSchedule.TabIndex = 4;
            tabPageDoctorSchedule.Text = "Doctor Schedule";
            tabPageDoctorSchedule.UseVisualStyleBackColor = true;
            // 
            // groupBox12
            // 
            groupBox12.BackColor = Color.White;
            groupBox12.Controls.Add(btnSearchSchedule);
            groupBox12.Controls.Add(txtSearchSchedule);
            groupBox12.Controls.Add(dgvSchedules);
            groupBox12.Controls.Add(label39);
            groupBox12.Location = new Point(22, 585);
            groupBox12.Name = "groupBox12";
            groupBox12.Size = new Size(885, 260);
            groupBox12.TabIndex = 6;
            groupBox12.TabStop = false;
            // 
            // btnSearchSchedule
            // 
            btnSearchSchedule.BackColor = Color.DodgerBlue;
            btnSearchSchedule.ForeColor = Color.White;
            btnSearchSchedule.Location = new Point(617, 27);
            btnSearchSchedule.Name = "btnSearchSchedule";
            btnSearchSchedule.Size = new Size(136, 41);
            btnSearchSchedule.TabIndex = 3;
            btnSearchSchedule.Text = "Search";
            btnSearchSchedule.UseVisualStyleBackColor = false;
            btnSearchSchedule.Click += btnSearchSchedule_Click;
            // 
            // txtSearchSchedule
            // 
            txtSearchSchedule.BorderStyle = BorderStyle.FixedSingle;
            txtSearchSchedule.Location = new Point(235, 28);
            txtSearchSchedule.Name = "txtSearchSchedule";
            txtSearchSchedule.PlaceholderText = "Search by ID or Patient...";
            txtSearchSchedule.Size = new Size(346, 31);
            txtSearchSchedule.TabIndex = 2;
            // 
            // dgvSchedules
            // 
            dgvSchedules.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSchedules.BackgroundColor = Color.White;
            dgvSchedules.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSchedules.GridColor = Color.White;
            dgvSchedules.Location = new Point(11, 71);
            dgvSchedules.MultiSelect = false;
            dgvSchedules.Name = "dgvSchedules";
            dgvSchedules.ReadOnly = true;
            dgvSchedules.RowHeadersWidth = 51;
            dgvSchedules.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSchedules.Size = new Size(872, 183);
            dgvSchedules.TabIndex = 1;
            dgvSchedules.CellClick += dgvSchedules_CellClick;
            // 
            // label39
            // 
            label39.AutoSize = true;
            label39.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label39.ForeColor = Color.DeepSkyBlue;
            label39.Location = new Point(21, 27);
            label39.Name = "label39";
            label39.Size = new Size(175, 28);
            label39.TabIndex = 0;
            label39.Text = "Search Schedules";
            // 
            // groupBox11
            // 
            groupBox11.BackColor = Color.White;
            groupBox11.Controls.Add(dgvWeeklyView);
            groupBox11.Controls.Add(label32);
            groupBox11.Location = new Point(22, 340);
            groupBox11.Name = "groupBox11";
            groupBox11.Size = new Size(885, 260);
            groupBox11.TabIndex = 5;
            groupBox11.TabStop = false;
            // 
            // dgvWeeklyView
            // 
            dgvWeeklyView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvWeeklyView.BackgroundColor = Color.White;
            dgvWeeklyView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvWeeklyView.GridColor = Color.White;
            dgvWeeklyView.Location = new Point(6, 59);
            dgvWeeklyView.MultiSelect = false;
            dgvWeeklyView.Name = "dgvWeeklyView";
            dgvWeeklyView.ReadOnly = true;
            dgvWeeklyView.RowHeadersWidth = 51;
            dgvWeeklyView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvWeeklyView.Size = new Size(872, 183);
            dgvWeeklyView.TabIndex = 1;
            // 
            // label32
            // 
            label32.AutoSize = true;
            label32.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label32.ForeColor = Color.DeepSkyBlue;
            label32.Location = new Point(21, 27);
            label32.Name = "label32";
            label32.Size = new Size(268, 28);
            label32.TabIndex = 0;
            label32.Text = "Weekly Schedule Overview";
            // 
            // groupBox10
            // 
            groupBox10.BackColor = Color.White;
            groupBox10.Controls.Add(txtEndTime);
            groupBox10.Controls.Add(txtStartTime);
            groupBox10.Controls.Add(cboDayOfWeek);
            groupBox10.Controls.Add(label36);
            groupBox10.Controls.Add(cboScheduleStatus);
            groupBox10.Controls.Add(label30);
            groupBox10.Controls.Add(label31);
            groupBox10.Controls.Add(label33);
            groupBox10.Controls.Add(cboScheduleDoctor);
            groupBox10.Controls.Add(label34);
            groupBox10.Controls.Add(btnClearSchedule);
            groupBox10.Controls.Add(btnDeleteSchedule);
            groupBox10.Controls.Add(btnUpdateSchedule);
            groupBox10.Controls.Add(btnAddSchedule);
            groupBox10.Controls.Add(label35);
            groupBox10.Controls.Add(txtScheduleID);
            groupBox10.Controls.Add(label37);
            groupBox10.Controls.Add(label38);
            groupBox10.Location = new Point(22, 17);
            groupBox10.Name = "groupBox10";
            groupBox10.Size = new Size(859, 320);
            groupBox10.TabIndex = 3;
            groupBox10.TabStop = false;
            // 
            // txtEndTime
            // 
            txtEndTime.Location = new Point(344, 185);
            txtEndTime.Name = "txtEndTime";
            txtEndTime.Size = new Size(212, 31);
            txtEndTime.TabIndex = 26;
            // 
            // txtStartTime
            // 
            txtStartTime.Location = new Point(27, 185);
            txtStartTime.Name = "txtStartTime";
            txtStartTime.Size = new Size(212, 31);
            txtStartTime.TabIndex = 25;
            // 
            // cboDayOfWeek
            // 
            cboDayOfWeek.FormattingEnabled = true;
            cboDayOfWeek.Location = new Point(607, 91);
            cboDayOfWeek.Name = "cboDayOfWeek";
            cboDayOfWeek.Size = new Size(206, 33);
            cboDayOfWeek.TabIndex = 24;
            // 
            // label36
            // 
            label36.AutoSize = true;
            label36.Location = new Point(607, 57);
            label36.Name = "label36";
            label36.Size = new Size(113, 25);
            label36.TabIndex = 23;
            label36.Text = "Day of Week";
            // 
            // cboScheduleStatus
            // 
            cboScheduleStatus.FormattingEnabled = true;
            cboScheduleStatus.Location = new Point(607, 185);
            cboScheduleStatus.Name = "cboScheduleStatus";
            cboScheduleStatus.Size = new Size(195, 33);
            cboScheduleStatus.TabIndex = 22;
            // 
            // label30
            // 
            label30.AutoSize = true;
            label30.Location = new Point(344, 155);
            label30.Name = "label30";
            label30.Size = new Size(85, 25);
            label30.TabIndex = 21;
            label30.Text = "End Time";
            // 
            // label31
            // 
            label31.AutoSize = true;
            label31.Location = new Point(607, 155);
            label31.Name = "label31";
            label31.Size = new Size(60, 25);
            label31.TabIndex = 18;
            label31.Text = "Status";
            // 
            // label33
            // 
            label33.AutoSize = true;
            label33.Location = new Point(21, 155);
            label33.Name = "label33";
            label33.Size = new Size(91, 25);
            label33.TabIndex = 14;
            label33.Text = "Start Time";
            // 
            // cboScheduleDoctor
            // 
            cboScheduleDoctor.FormattingEnabled = true;
            cboScheduleDoctor.Location = new Point(344, 91);
            cboScheduleDoctor.Name = "cboScheduleDoctor";
            cboScheduleDoctor.Size = new Size(206, 33);
            cboScheduleDoctor.TabIndex = 13;
            // 
            // label34
            // 
            label34.AutoSize = true;
            label34.Location = new Point(344, 57);
            label34.Name = "label34";
            label34.Size = new Size(118, 25);
            label34.TabIndex = 12;
            label34.Text = "Select Doctor";
            // 
            // btnClearSchedule
            // 
            btnClearSchedule.BackColor = Color.Gray;
            btnClearSchedule.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnClearSchedule.ForeColor = Color.White;
            btnClearSchedule.Location = new Point(677, 249);
            btnClearSchedule.Name = "btnClearSchedule";
            btnClearSchedule.Size = new Size(107, 45);
            btnClearSchedule.TabIndex = 10;
            btnClearSchedule.Text = "Clear";
            btnClearSchedule.UseVisualStyleBackColor = false;
            btnClearSchedule.Click += btnClearSchedule_Click;
            // 
            // btnDeleteSchedule
            // 
            btnDeleteSchedule.BackColor = Color.Red;
            btnDeleteSchedule.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnDeleteSchedule.ForeColor = Color.White;
            btnDeleteSchedule.Location = new Point(451, 249);
            btnDeleteSchedule.Name = "btnDeleteSchedule";
            btnDeleteSchedule.Size = new Size(152, 45);
            btnDeleteSchedule.TabIndex = 9;
            btnDeleteSchedule.Text = "Delete Schedule";
            btnDeleteSchedule.UseVisualStyleBackColor = false;
            btnDeleteSchedule.Click += btnDeleteSchedule_Click;
            // 
            // btnUpdateSchedule
            // 
            btnUpdateSchedule.BackColor = Color.FromArgb(255, 128, 0);
            btnUpdateSchedule.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnUpdateSchedule.ForeColor = Color.White;
            btnUpdateSchedule.Location = new Point(235, 249);
            btnUpdateSchedule.Name = "btnUpdateSchedule";
            btnUpdateSchedule.Size = new Size(149, 45);
            btnUpdateSchedule.TabIndex = 8;
            btnUpdateSchedule.Text = "Update Schedule";
            btnUpdateSchedule.UseVisualStyleBackColor = false;
            btnUpdateSchedule.Click += btnUpdateSchedule_Click;
            // 
            // btnAddSchedule
            // 
            btnAddSchedule.BackColor = Color.Green;
            btnAddSchedule.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            btnAddSchedule.ForeColor = Color.White;
            btnAddSchedule.Location = new Point(27, 249);
            btnAddSchedule.Name = "btnAddSchedule";
            btnAddSchedule.Size = new Size(155, 47);
            btnAddSchedule.TabIndex = 7;
            btnAddSchedule.Text = "Add Schedule";
            btnAddSchedule.UseVisualStyleBackColor = false;
            btnAddSchedule.Click += btnAddSchedule_Click;
            // 
            // label35
            // 
            label35.AutoSize = true;
            label35.Location = new Point(21, 133);
            label35.Name = "label35";
            label35.Size = new Size(0, 25);
            label35.TabIndex = 6;
            // 
            // txtScheduleID
            // 
            txtScheduleID.BorderStyle = BorderStyle.FixedSingle;
            txtScheduleID.Location = new Point(21, 92);
            txtScheduleID.Name = "txtScheduleID";
            txtScheduleID.ReadOnly = true;
            txtScheduleID.Size = new Size(250, 31);
            txtScheduleID.TabIndex = 1;
            // 
            // label37
            // 
            label37.AutoSize = true;
            label37.Location = new Point(21, 57);
            label37.Name = "label37";
            label37.Size = new Size(106, 25);
            label37.TabIndex = 2;
            label37.Text = "Schedule ID";
            // 
            // label38
            // 
            label38.AutoSize = true;
            label38.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label38.ForeColor = Color.DeepSkyBlue;
            label38.Location = new Point(21, 23);
            label38.Name = "label38";
            label38.Size = new Size(250, 28);
            label38.TabIndex = 0;
            label38.Text = "Manage Doctor Schedule";
            // 
            // tabPagePrescription
            // 
            tabPagePrescription.BackColor = Color.WhiteSmoke;
            tabPagePrescription.Controls.Add(label42);
            tabPagePrescription.Controls.Add(label41);
            tabPagePrescription.Controls.Add(lblName2);
            tabPagePrescription.Controls.Add(txtPrescriptionTreatment);
            tabPagePrescription.Controls.Add(txtPrescriptionDiagnosis);
            tabPagePrescription.Controls.Add(txtPresiptionName);
            tabPagePrescription.Controls.Add(groupBoxPrescriptionActions);
            tabPagePrescription.Controls.Add(groupBoxPrescriptionDoctorInfo);
            tabPagePrescription.Controls.Add(groupBoxMedicineList);
            tabPagePrescription.Controls.Add(groupBoxPrescriptionHeader);
            tabPagePrescription.Location = new Point(4, 34);
            tabPagePrescription.Name = "tabPagePrescription";
            tabPagePrescription.Padding = new Padding(3);
            tabPagePrescription.Size = new Size(917, 927);
            tabPagePrescription.TabIndex = 5;
            tabPagePrescription.Text = "💊Prescription";
            tabPagePrescription.Click += tabPagePrescription_Click_1;
            // 
            // label42
            // 
            label42.AutoSize = true;
            label42.Location = new Point(611, 161);
            label42.Name = "label42";
            label42.Size = new Size(94, 25);
            label42.TabIndex = 9;
            label42.Text = "Treatment:";
            // 
            // label41
            // 
            label41.AutoSize = true;
            label41.Location = new Point(322, 161);
            label41.Name = "label41";
            label41.Size = new Size(94, 25);
            label41.TabIndex = 8;
            label41.Text = "Diagnosis:";
            // 
            // lblName2
            // 
            lblName2.AutoSize = true;
            lblName2.Location = new Point(19, 163);
            lblName2.Name = "lblName2";
            lblName2.Size = new Size(63, 25);
            lblName2.TabIndex = 7;
            lblName2.Text = "Name:";
            // 
            // txtPrescriptionTreatment
            // 
            txtPrescriptionTreatment.Location = new Point(611, 192);
            txtPrescriptionTreatment.Margin = new Padding(3, 4, 3, 4);
            txtPrescriptionTreatment.Name = "txtPrescriptionTreatment";
            txtPrescriptionTreatment.Size = new Size(284, 31);
            txtPrescriptionTreatment.TabIndex = 6;
            // 
            // txtPrescriptionDiagnosis
            // 
            txtPrescriptionDiagnosis.Location = new Point(322, 192);
            txtPrescriptionDiagnosis.Margin = new Padding(3, 4, 3, 4);
            txtPrescriptionDiagnosis.Name = "txtPrescriptionDiagnosis";
            txtPrescriptionDiagnosis.Size = new Size(265, 31);
            txtPrescriptionDiagnosis.TabIndex = 5;
            // 
            // txtPresiptionName
            // 
            txtPresiptionName.Location = new Point(16, 192);
            txtPresiptionName.Margin = new Padding(3, 4, 3, 4);
            txtPresiptionName.Name = "txtPresiptionName";
            txtPresiptionName.Size = new Size(286, 31);
            txtPresiptionName.TabIndex = 4;
            txtPresiptionName.TextChanged += textBox1_TextChanged_1;
            // 
            // groupBoxPrescriptionActions
            // 
            groupBoxPrescriptionActions.BackColor = Color.White;
            groupBoxPrescriptionActions.Controls.Add(btnSavePrescription);
            groupBoxPrescriptionActions.Controls.Add(btnPrintPrescription);
            groupBoxPrescriptionActions.Controls.Add(btnCancelPrescription);
            groupBoxPrescriptionActions.Controls.Add(btnNewPrescription);
            groupBoxPrescriptionActions.Location = new Point(16, 783);
            groupBoxPrescriptionActions.Name = "groupBoxPrescriptionActions";
            groupBoxPrescriptionActions.Size = new Size(880, 88);
            groupBoxPrescriptionActions.TabIndex = 3;
            groupBoxPrescriptionActions.TabStop = false;
            // 
            // btnSavePrescription
            // 
            btnSavePrescription.BackColor = Color.Green;
            btnSavePrescription.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnSavePrescription.ForeColor = Color.White;
            btnSavePrescription.Location = new Point(15, 25);
            btnSavePrescription.Name = "btnSavePrescription";
            btnSavePrescription.Size = new Size(181, 51);
            btnSavePrescription.TabIndex = 0;
            btnSavePrescription.Text = "Save Prescription";
            btnSavePrescription.UseVisualStyleBackColor = false;
            // 
            // btnPrintPrescription
            // 
            btnPrintPrescription.BackColor = Color.DodgerBlue;
            btnPrintPrescription.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnPrintPrescription.ForeColor = Color.White;
            btnPrintPrescription.Location = new Point(210, 25);
            btnPrintPrescription.Name = "btnPrintPrescription";
            btnPrintPrescription.Size = new Size(181, 51);
            btnPrintPrescription.TabIndex = 1;
            btnPrintPrescription.Text = "Print Prescription";
            btnPrintPrescription.UseVisualStyleBackColor = false;
            // 
            // btnCancelPrescription
            // 
            btnCancelPrescription.BackColor = Color.Red;
            btnCancelPrescription.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnCancelPrescription.ForeColor = Color.White;
            btnCancelPrescription.Location = new Point(405, 25);
            btnCancelPrescription.Name = "btnCancelPrescription";
            btnCancelPrescription.Size = new Size(120, 51);
            btnCancelPrescription.TabIndex = 2;
            btnCancelPrescription.Text = "Cancel";
            btnCancelPrescription.UseVisualStyleBackColor = false;
            btnCancelPrescription.Click += btnNewPrescription_Click;
            // 
            // btnNewPrescription
            // 
            btnNewPrescription.BackColor = Color.FromArgb(255, 128, 0);
            btnNewPrescription.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnNewPrescription.ForeColor = Color.White;
            btnNewPrescription.Location = new Point(539, 25);
            btnNewPrescription.Name = "btnNewPrescription";
            btnNewPrescription.Size = new Size(170, 51);
            btnNewPrescription.TabIndex = 3;
            btnNewPrescription.Text = "New Prescription";
            btnNewPrescription.UseVisualStyleBackColor = false;
            btnNewPrescription.Click += btnNewPrescription_Click;
            // 
            // groupBoxPrescriptionDoctorInfo
            // 
            groupBoxPrescriptionDoctorInfo.BackColor = Color.White;
            groupBoxPrescriptionDoctorInfo.Controls.Add(cmbDoctorsPrescription);
            groupBoxPrescriptionDoctorInfo.Controls.Add(lblDoctorInfoTitlePres);
            groupBoxPrescriptionDoctorInfo.Controls.Add(lblPresDoctor);
            groupBoxPrescriptionDoctorInfo.Controls.Add(lblLicenseNumber);
            groupBoxPrescriptionDoctorInfo.Controls.Add(txtDocId);
            groupBoxPrescriptionDoctorInfo.Controls.Add(chkSignatureRequired);
            groupBoxPrescriptionDoctorInfo.Location = new Point(16, 643);
            groupBoxPrescriptionDoctorInfo.Name = "groupBoxPrescriptionDoctorInfo";
            groupBoxPrescriptionDoctorInfo.Size = new Size(880, 135);
            groupBoxPrescriptionDoctorInfo.TabIndex = 2;
            groupBoxPrescriptionDoctorInfo.TabStop = false;
            // 
            // cmbDoctorsPrescription
            // 
            cmbDoctorsPrescription.FormattingEnabled = true;
            cmbDoctorsPrescription.Location = new Point(15, 85);
            cmbDoctorsPrescription.Name = "cmbDoctorsPrescription";
            cmbDoctorsPrescription.Size = new Size(238, 33);
            cmbDoctorsPrescription.TabIndex = 6;
            // 
            // lblDoctorInfoTitlePres
            // 
            lblDoctorInfoTitlePres.AutoSize = true;
            lblDoctorInfoTitlePres.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblDoctorInfoTitlePres.ForeColor = Color.DeepSkyBlue;
            lblDoctorInfoTitlePres.Location = new Point(15, 15);
            lblDoctorInfoTitlePres.Name = "lblDoctorInfoTitlePres";
            lblDoctorInfoTitlePres.Size = new Size(196, 28);
            lblDoctorInfoTitlePres.TabIndex = 0;
            lblDoctorInfoTitlePres.Text = "Doctor Information";
            // 
            // lblPresDoctor
            // 
            lblPresDoctor.AutoSize = true;
            lblPresDoctor.Location = new Point(15, 55);
            lblPresDoctor.Name = "lblPresDoctor";
            lblPresDoctor.Size = new Size(119, 25);
            lblPresDoctor.TabIndex = 1;
            lblPresDoctor.Text = "Doctor Name";
            // 
            // lblLicenseNumber
            // 
            lblLicenseNumber.AutoSize = true;
            lblLicenseNumber.Location = new Point(285, 55);
            lblLicenseNumber.Name = "lblLicenseNumber";
            lblLicenseNumber.Size = new Size(94, 25);
            lblLicenseNumber.TabIndex = 3;
            lblLicenseNumber.Text = "Doctor ID.";
            lblLicenseNumber.Click += lblLicenseNumber_Click;
            // 
            // txtDocId
            // 
            txtDocId.BorderStyle = BorderStyle.FixedSingle;
            txtDocId.Location = new Point(285, 85);
            txtDocId.Name = "txtDocId";
            txtDocId.ReadOnly = true;
            txtDocId.Size = new Size(200, 31);
            txtDocId.TabIndex = 4;
            // 
            // chkSignatureRequired
            // 
            chkSignatureRequired.AutoSize = true;
            chkSignatureRequired.Checked = true;
            chkSignatureRequired.CheckState = CheckState.Checked;
            chkSignatureRequired.Location = new Point(505, 87);
            chkSignatureRequired.Name = "chkSignatureRequired";
            chkSignatureRequired.Size = new Size(184, 29);
            chkSignatureRequired.TabIndex = 5;
            chkSignatureRequired.Text = "Signature Required";
            chkSignatureRequired.UseVisualStyleBackColor = true;
            // 
            // groupBoxMedicineList
            // 
            groupBoxMedicineList.BackColor = Color.White;
            groupBoxMedicineList.Controls.Add(lblMedicineListTitle);
            groupBoxMedicineList.Controls.Add(dgvPrescriptionMedicines);
            groupBoxMedicineList.Controls.Add(btnAddPrescriptionMedicine);
            groupBoxMedicineList.Controls.Add(btnRemovePrescriptionMedicine);
            groupBoxMedicineList.Controls.Add(btnClearPrescriptionMedicines);
            groupBoxMedicineList.Location = new Point(16, 235);
            groupBoxMedicineList.Name = "groupBoxMedicineList";
            groupBoxMedicineList.Size = new Size(880, 403);
            groupBoxMedicineList.TabIndex = 1;
            groupBoxMedicineList.TabStop = false;
            // 
            // lblMedicineListTitle
            // 
            lblMedicineListTitle.AutoSize = true;
            lblMedicineListTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblMedicineListTitle.ForeColor = Color.DeepSkyBlue;
            lblMedicineListTitle.Location = new Point(15, 15);
            lblMedicineListTitle.Name = "lblMedicineListTitle";
            lblMedicineListTitle.Size = new Size(138, 28);
            lblMedicineListTitle.TabIndex = 0;
            lblMedicineListTitle.Text = "Medicine List";
            // 
            // dgvPrescriptionMedicines
            // 
            dgvPrescriptionMedicines.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPrescriptionMedicines.BackgroundColor = Color.White;
            dgvPrescriptionMedicines.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPrescriptionMedicines.Location = new Point(15, 55);
            dgvPrescriptionMedicines.Name = "dgvPrescriptionMedicines";
            dgvPrescriptionMedicines.RowHeadersWidth = 51;
            dgvPrescriptionMedicines.Size = new Size(850, 280);
            dgvPrescriptionMedicines.TabIndex = 1;
            dgvPrescriptionMedicines.CellClick += dgvPrescriptionMedicines_CellClick;
            dgvPrescriptionMedicines.CellValueChanged += dgvPrescriptionMedicines_CellValueChanged;
            // 
            // btnAddPrescriptionMedicine
            // 
            btnAddPrescriptionMedicine.BackColor = Color.Green;
            btnAddPrescriptionMedicine.ForeColor = Color.White;
            btnAddPrescriptionMedicine.Location = new Point(15, 345);
            btnAddPrescriptionMedicine.Name = "btnAddPrescriptionMedicine";
            btnAddPrescriptionMedicine.Size = new Size(150, 40);
            btnAddPrescriptionMedicine.TabIndex = 2;
            btnAddPrescriptionMedicine.Text = "Add Medicine";
            btnAddPrescriptionMedicine.UseVisualStyleBackColor = false;
            btnAddPrescriptionMedicine.Click += btnAddPrescriptionMedicine_Click;
            // 
            // btnRemovePrescriptionMedicine
            // 
            btnRemovePrescriptionMedicine.BackColor = Color.Red;
            btnRemovePrescriptionMedicine.ForeColor = Color.White;
            btnRemovePrescriptionMedicine.Location = new Point(181, 345);
            btnRemovePrescriptionMedicine.Name = "btnRemovePrescriptionMedicine";
            btnRemovePrescriptionMedicine.Size = new Size(170, 40);
            btnRemovePrescriptionMedicine.TabIndex = 3;
            btnRemovePrescriptionMedicine.Text = "Remove Selected";
            btnRemovePrescriptionMedicine.UseVisualStyleBackColor = false;
            btnRemovePrescriptionMedicine.Click += btnRemovePrescriptionMedicine_Click;
            // 
            // btnClearPrescriptionMedicines
            // 
            btnClearPrescriptionMedicines.BackColor = Color.Gray;
            btnClearPrescriptionMedicines.ForeColor = Color.White;
            btnClearPrescriptionMedicines.Location = new Point(365, 345);
            btnClearPrescriptionMedicines.Name = "btnClearPrescriptionMedicines";
            btnClearPrescriptionMedicines.Size = new Size(120, 40);
            btnClearPrescriptionMedicines.TabIndex = 4;
            btnClearPrescriptionMedicines.Text = "Clear All";
            btnClearPrescriptionMedicines.UseVisualStyleBackColor = false;
            btnClearPrescriptionMedicines.Click += btnClearPrescriptionMedicines_Click;
            // 
            // groupBoxPrescriptionHeader
            // 
            groupBoxPrescriptionHeader.BackColor = Color.White;
            groupBoxPrescriptionHeader.Controls.Add(cboConsultationID);
            groupBoxPrescriptionHeader.Controls.Add(lblPrescriptionTitle);
            groupBoxPrescriptionHeader.Controls.Add(lblPrescriptionID);
            groupBoxPrescriptionHeader.Controls.Add(txtPrescriptionID);
            groupBoxPrescriptionHeader.Controls.Add(btnGeneratePresID);
            groupBoxPrescriptionHeader.Controls.Add(lblConsultationID);
            groupBoxPrescriptionHeader.Controls.Add(btnSearchConsultation);
            groupBoxPrescriptionHeader.Controls.Add(lblValidUntil);
            groupBoxPrescriptionHeader.Controls.Add(dtpValidUntil);
            groupBoxPrescriptionHeader.Controls.Add(lblPrescriptionDate);
            groupBoxPrescriptionHeader.Controls.Add(dtpPrescriptionDate);
            groupBoxPrescriptionHeader.Location = new Point(16, 15);
            groupBoxPrescriptionHeader.Name = "groupBoxPrescriptionHeader";
            groupBoxPrescriptionHeader.Size = new Size(880, 132);
            groupBoxPrescriptionHeader.TabIndex = 0;
            groupBoxPrescriptionHeader.TabStop = false;
            // 
            // cboConsultationID
            // 
            cboConsultationID.FormattingEnabled = true;
            cboConsultationID.Location = new Point(346, 83);
            cboConsultationID.Margin = new Padding(3, 4, 3, 4);
            cboConsultationID.Name = "cboConsultationID";
            cboConsultationID.Size = new Size(138, 33);
            cboConsultationID.TabIndex = 11;
            // 
            // lblPrescriptionTitle
            // 
            lblPrescriptionTitle.AutoSize = true;
            lblPrescriptionTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblPrescriptionTitle.ForeColor = Color.DeepSkyBlue;
            lblPrescriptionTitle.Location = new Point(15, 15);
            lblPrescriptionTitle.Name = "lblPrescriptionTitle";
            lblPrescriptionTitle.Size = new Size(200, 28);
            lblPrescriptionTitle.TabIndex = 0;
            lblPrescriptionTitle.Text = "Prescription Header";
            // 
            // lblPrescriptionID
            // 
            lblPrescriptionID.AutoSize = true;
            lblPrescriptionID.Location = new Point(15, 55);
            lblPrescriptionID.Name = "lblPrescriptionID";
            lblPrescriptionID.Size = new Size(128, 25);
            lblPrescriptionID.TabIndex = 1;
            lblPrescriptionID.Text = "Prescription ID";
            // 
            // txtPrescriptionID
            // 
            txtPrescriptionID.BorderStyle = BorderStyle.FixedSingle;
            txtPrescriptionID.Location = new Point(15, 85);
            txtPrescriptionID.Name = "txtPrescriptionID";
            txtPrescriptionID.ReadOnly = true;
            txtPrescriptionID.Size = new Size(200, 31);
            txtPrescriptionID.TabIndex = 2;
            // 
            // btnGeneratePresID
            // 
            btnGeneratePresID.BackColor = Color.DodgerBlue;
            btnGeneratePresID.ForeColor = Color.White;
            btnGeneratePresID.Location = new Point(225, 83);
            btnGeneratePresID.Name = "btnGeneratePresID";
            btnGeneratePresID.Size = new Size(101, 35);
            btnGeneratePresID.TabIndex = 3;
            btnGeneratePresID.Text = "Generate";
            btnGeneratePresID.UseVisualStyleBackColor = false;
            btnGeneratePresID.Click += btnGeneratePresID_Click;
            // 
            // lblConsultationID
            // 
            lblConsultationID.AutoSize = true;
            lblConsultationID.Location = new Point(345, 55);
            lblConsultationID.Name = "lblConsultationID";
            lblConsultationID.Size = new Size(135, 25);
            lblConsultationID.TabIndex = 4;
            lblConsultationID.Text = "Consultation ID";
            // 
            // btnSearchConsultation
            // 
            btnSearchConsultation.BackColor = Color.DodgerBlue;
            btnSearchConsultation.ForeColor = Color.White;
            btnSearchConsultation.Location = new Point(535, 83);
            btnSearchConsultation.Name = "btnSearchConsultation";
            btnSearchConsultation.Size = new Size(90, 35);
            btnSearchConsultation.TabIndex = 6;
            btnSearchConsultation.Text = "Search";
            btnSearchConsultation.UseVisualStyleBackColor = false;
            // 
            // lblValidUntil
            // 
            lblValidUntil.AutoSize = true;
            lblValidUntil.Location = new Point(15, 125);
            lblValidUntil.Name = "lblValidUntil";
            lblValidUntil.Size = new Size(0, 25);
            lblValidUntil.TabIndex = 9;
            // 
            // dtpValidUntil
            // 
            dtpValidUntil.Format = DateTimePickerFormat.Short;
            dtpValidUntil.Location = new Point(15, 95);
            dtpValidUntil.Name = "dtpValidUntil";
            dtpValidUntil.Size = new Size(0, 31);
            dtpValidUntil.TabIndex = 10;
            dtpValidUntil.Visible = false;
            // 
            // lblPrescriptionDate
            // 
            lblPrescriptionDate.AutoSize = true;
            lblPrescriptionDate.Location = new Point(645, 55);
            lblPrescriptionDate.Name = "lblPrescriptionDate";
            lblPrescriptionDate.Size = new Size(147, 25);
            lblPrescriptionDate.TabIndex = 7;
            lblPrescriptionDate.Text = "Prescription Date";
            // 
            // dtpPrescriptionDate
            // 
            dtpPrescriptionDate.Format = DateTimePickerFormat.Short;
            dtpPrescriptionDate.Location = new Point(645, 85);
            dtpPrescriptionDate.Name = "dtpPrescriptionDate";
            dtpPrescriptionDate.Size = new Size(201, 31);
            dtpPrescriptionDate.TabIndex = 8;
            // 
            // tabPageInventory
            // 
            tabPageInventory.BackColor = Color.WhiteSmoke;
            tabPageInventory.Controls.Add(groupBoxInventoryActions);
            tabPageInventory.Controls.Add(groupBoxMedicineDetails);
            tabPageInventory.Controls.Add(groupBoxInventoryList);
            tabPageInventory.Controls.Add(groupBoxInventorySearch);
            tabPageInventory.Location = new Point(4, 34);
            tabPageInventory.Name = "tabPageInventory";
            tabPageInventory.Padding = new Padding(3);
            tabPageInventory.Size = new Size(917, 927);
            tabPageInventory.TabIndex = 6;
            tabPageInventory.Text = "📦Inventory";
            // 
            // groupBoxInventoryActions
            // 
            groupBoxInventoryActions.BackColor = Color.White;
            groupBoxInventoryActions.Controls.Add(btnAddInventoryMedicine);
            groupBoxInventoryActions.Controls.Add(btnUpdateInventoryMedicine);
            groupBoxInventoryActions.Controls.Add(btnDeleteInventoryMedicine);
            groupBoxInventoryActions.Controls.Add(btnClearInventoryMedicine);
            groupBoxInventoryActions.Location = new Point(16, 735);
            groupBoxInventoryActions.Name = "groupBoxInventoryActions";
            groupBoxInventoryActions.Size = new Size(880, 91);
            groupBoxInventoryActions.TabIndex = 3;
            groupBoxInventoryActions.TabStop = false;
            // 
            // btnAddInventoryMedicine
            // 
            btnAddInventoryMedicine.BackColor = Color.Green;
            btnAddInventoryMedicine.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            btnAddInventoryMedicine.ForeColor = Color.White;
            btnAddInventoryMedicine.Location = new Point(15, 25);
            btnAddInventoryMedicine.Name = "btnAddInventoryMedicine";
            btnAddInventoryMedicine.Size = new Size(150, 51);
            btnAddInventoryMedicine.TabIndex = 0;
            btnAddInventoryMedicine.Text = "Add Medicine";
            btnAddInventoryMedicine.UseVisualStyleBackColor = false;
            btnAddInventoryMedicine.Click += btnAddInventoryMedicine_Click;
            // 
            // btnUpdateInventoryMedicine
            // 
            btnUpdateInventoryMedicine.BackColor = Color.FromArgb(255, 128, 0);
            btnUpdateInventoryMedicine.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnUpdateInventoryMedicine.ForeColor = Color.White;
            btnUpdateInventoryMedicine.Location = new Point(181, 25);
            btnUpdateInventoryMedicine.Name = "btnUpdateInventoryMedicine";
            btnUpdateInventoryMedicine.Size = new Size(150, 51);
            btnUpdateInventoryMedicine.TabIndex = 1;
            btnUpdateInventoryMedicine.Text = "Update";
            btnUpdateInventoryMedicine.UseVisualStyleBackColor = false;
            // 
            // btnDeleteInventoryMedicine
            // 
            btnDeleteInventoryMedicine.BackColor = Color.Red;
            btnDeleteInventoryMedicine.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnDeleteInventoryMedicine.ForeColor = Color.White;
            btnDeleteInventoryMedicine.Location = new Point(345, 25);
            btnDeleteInventoryMedicine.Name = "btnDeleteInventoryMedicine";
            btnDeleteInventoryMedicine.Size = new Size(120, 51);
            btnDeleteInventoryMedicine.TabIndex = 2;
            btnDeleteInventoryMedicine.Text = "Delete";
            btnDeleteInventoryMedicine.UseVisualStyleBackColor = false;
            // 
            // btnClearInventoryMedicine
            // 
            btnClearInventoryMedicine.BackColor = Color.Gray;
            btnClearInventoryMedicine.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnClearInventoryMedicine.ForeColor = Color.White;
            btnClearInventoryMedicine.Location = new Point(480, 25);
            btnClearInventoryMedicine.Name = "btnClearInventoryMedicine";
            btnClearInventoryMedicine.Size = new Size(101, 51);
            btnClearInventoryMedicine.TabIndex = 3;
            btnClearInventoryMedicine.Text = "Clear";
            btnClearInventoryMedicine.UseVisualStyleBackColor = false;
            btnClearInventoryMedicine.Click += btnClearInventoryMedicine_Click;
            // 
            // groupBoxMedicineDetails
            // 
            groupBoxMedicineDetails.BackColor = Color.White;
            groupBoxMedicineDetails.Controls.Add(lblMedicineDetailsTitle);
            groupBoxMedicineDetails.Controls.Add(lblMedicineID);
            groupBoxMedicineDetails.Controls.Add(txtMedicineID);
            groupBoxMedicineDetails.Controls.Add(lblMedicineName);
            groupBoxMedicineDetails.Controls.Add(txtMedicineName);
            groupBoxMedicineDetails.Controls.Add(lblDosageForm);
            groupBoxMedicineDetails.Controls.Add(txtDosageForm);
            groupBoxMedicineDetails.Controls.Add(lblUnitPrice);
            groupBoxMedicineDetails.Controls.Add(txtUnitPrice);
            groupBoxMedicineDetails.Controls.Add(lblStockQty);
            groupBoxMedicineDetails.Controls.Add(numStockQty);
            groupBoxMedicineDetails.Controls.Add(lblReorderLevel);
            groupBoxMedicineDetails.Controls.Add(numReorderLevel);
            groupBoxMedicineDetails.Controls.Add(lblExpiryDate);
            groupBoxMedicineDetails.Controls.Add(dtpExpiryDate);
            groupBoxMedicineDetails.Controls.Add(lblDescription);
            groupBoxMedicineDetails.Controls.Add(txtDescription);
            groupBoxMedicineDetails.Location = new Point(16, 445);
            groupBoxMedicineDetails.Name = "groupBoxMedicineDetails";
            groupBoxMedicineDetails.Size = new Size(880, 280);
            groupBoxMedicineDetails.TabIndex = 2;
            groupBoxMedicineDetails.TabStop = false;
            // 
            // lblMedicineDetailsTitle
            // 
            lblMedicineDetailsTitle.AutoSize = true;
            lblMedicineDetailsTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblMedicineDetailsTitle.ForeColor = Color.DeepSkyBlue;
            lblMedicineDetailsTitle.Location = new Point(15, 15);
            lblMedicineDetailsTitle.Name = "lblMedicineDetailsTitle";
            lblMedicineDetailsTitle.Size = new Size(171, 28);
            lblMedicineDetailsTitle.TabIndex = 0;
            lblMedicineDetailsTitle.Text = "Medicine Details";
            // 
            // lblMedicineID
            // 
            lblMedicineID.AutoSize = true;
            lblMedicineID.Location = new Point(15, 55);
            lblMedicineID.Name = "lblMedicineID";
            lblMedicineID.Size = new Size(106, 25);
            lblMedicineID.TabIndex = 1;
            lblMedicineID.Text = "Medicine ID";
            // 
            // txtMedicineID
            // 
            txtMedicineID.BorderStyle = BorderStyle.FixedSingle;
            txtMedicineID.Location = new Point(15, 85);
            txtMedicineID.Name = "txtMedicineID";
            txtMedicineID.ReadOnly = true;
            txtMedicineID.Size = new Size(151, 31);
            txtMedicineID.TabIndex = 2;
            // 
            // lblMedicineName
            // 
            lblMedicineName.AutoSize = true;
            lblMedicineName.Location = new Point(181, 55);
            lblMedicineName.Name = "lblMedicineName";
            lblMedicineName.Size = new Size(135, 25);
            lblMedicineName.TabIndex = 3;
            lblMedicineName.Text = "Medicine Name";
            // 
            // txtMedicineName
            // 
            txtMedicineName.BorderStyle = BorderStyle.FixedSingle;
            txtMedicineName.Location = new Point(181, 85);
            txtMedicineName.MaxLength = 100;
            txtMedicineName.Name = "txtMedicineName";
            txtMedicineName.PlaceholderText = "Enter medicine name";
            txtMedicineName.Size = new Size(250, 31);
            txtMedicineName.TabIndex = 4;
            // 
            // lblDosageForm
            // 
            lblDosageForm.AutoSize = true;
            lblDosageForm.Location = new Point(455, 55);
            lblDosageForm.Name = "lblDosageForm";
            lblDosageForm.Size = new Size(73, 25);
            lblDosageForm.TabIndex = 7;
            lblDosageForm.Text = "Dosage";
            // 
            // txtDosageForm
            // 
            txtDosageForm.BorderStyle = BorderStyle.FixedSingle;
            txtDosageForm.Location = new Point(455, 85);
            txtDosageForm.Name = "txtDosageForm";
            txtDosageForm.PlaceholderText = "e.g., 500mg";
            txtDosageForm.Size = new Size(151, 31);
            txtDosageForm.TabIndex = 8;
            // 
            // lblUnitPrice
            // 
            lblUnitPrice.AutoSize = true;
            lblUnitPrice.Location = new Point(15, 131);
            lblUnitPrice.Name = "lblUnitPrice";
            lblUnitPrice.Size = new Size(86, 25);
            lblUnitPrice.TabIndex = 9;
            lblUnitPrice.Text = "Unit Price";
            // 
            // txtUnitPrice
            // 
            txtUnitPrice.BorderStyle = BorderStyle.FixedSingle;
            txtUnitPrice.Location = new Point(15, 160);
            txtUnitPrice.Name = "txtUnitPrice";
            txtUnitPrice.PlaceholderText = "0.00";
            txtUnitPrice.Size = new Size(151, 31);
            txtUnitPrice.TabIndex = 10;
            // 
            // lblStockQty
            // 
            lblStockQty.AutoSize = true;
            lblStockQty.Location = new Point(181, 131);
            lblStockQty.Name = "lblStockQty";
            lblStockQty.Size = new Size(128, 25);
            lblStockQty.TabIndex = 11;
            lblStockQty.Text = "Stock Quantity";
            // 
            // numStockQty
            // 
            numStockQty.Location = new Point(181, 160);
            numStockQty.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numStockQty.Name = "numStockQty";
            numStockQty.Size = new Size(150, 31);
            numStockQty.TabIndex = 12;
            // 
            // lblReorderLevel
            // 
            lblReorderLevel.AutoSize = true;
            lblReorderLevel.Location = new Point(345, 131);
            lblReorderLevel.Name = "lblReorderLevel";
            lblReorderLevel.Size = new Size(118, 25);
            lblReorderLevel.TabIndex = 13;
            lblReorderLevel.Text = "Reorder Level";
            // 
            // numReorderLevel
            // 
            numReorderLevel.Location = new Point(345, 160);
            numReorderLevel.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numReorderLevel.Name = "numReorderLevel";
            numReorderLevel.Size = new Size(150, 31);
            numReorderLevel.TabIndex = 14;
            // 
            // lblExpiryDate
            // 
            lblExpiryDate.AutoSize = true;
            lblExpiryDate.Location = new Point(510, 131);
            lblExpiryDate.Name = "lblExpiryDate";
            lblExpiryDate.Size = new Size(101, 25);
            lblExpiryDate.TabIndex = 15;
            lblExpiryDate.Text = "Expiry Date";
            // 
            // dtpExpiryDate
            // 
            dtpExpiryDate.Format = DateTimePickerFormat.Short;
            dtpExpiryDate.Location = new Point(510, 160);
            dtpExpiryDate.Name = "dtpExpiryDate";
            dtpExpiryDate.Size = new Size(201, 31);
            dtpExpiryDate.TabIndex = 16;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(15, 212);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(102, 25);
            lblDescription.TabIndex = 19;
            lblDescription.Text = "Description";
            // 
            // txtDescription
            // 
            txtDescription.BorderStyle = BorderStyle.FixedSingle;
            txtDescription.Location = new Point(15, 241);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.PlaceholderText = "Enter description...";
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.Size = new Size(429, 31);
            txtDescription.TabIndex = 20;
            // 
            // groupBoxInventoryList
            // 
            groupBoxInventoryList.BackColor = Color.White;
            groupBoxInventoryList.Controls.Add(lblInventoryTitle);
            groupBoxInventoryList.Controls.Add(dgvInventory);
            groupBoxInventoryList.Controls.Add(lblTotalMedicines);
            groupBoxInventoryList.Controls.Add(lblLowStock);
            groupBoxInventoryList.Controls.Add(lblOutOfStock);
            groupBoxInventoryList.Location = new Point(16, 135);
            groupBoxInventoryList.Name = "groupBoxInventoryList";
            groupBoxInventoryList.Size = new Size(880, 300);
            groupBoxInventoryList.TabIndex = 1;
            groupBoxInventoryList.TabStop = false;
            // 
            // lblInventoryTitle
            // 
            lblInventoryTitle.AutoSize = true;
            lblInventoryTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblInventoryTitle.ForeColor = Color.DeepSkyBlue;
            lblInventoryTitle.Location = new Point(15, 15);
            lblInventoryTitle.Name = "lblInventoryTitle";
            lblInventoryTitle.Size = new Size(197, 28);
            lblInventoryTitle.TabIndex = 0;
            lblInventoryTitle.Text = "Medicine Inventory";
            // 
            // dgvInventory
            // 
            dgvInventory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInventory.BackgroundColor = Color.White;
            dgvInventory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInventory.Location = new Point(15, 55);
            dgvInventory.Name = "dgvInventory";
            dgvInventory.ReadOnly = true;
            dgvInventory.RowHeadersWidth = 51;
            dgvInventory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInventory.Size = new Size(850, 200);
            dgvInventory.TabIndex = 1;
            dgvInventory.CellClick += dgvInventory_CellClick;
            // 
            // lblTotalMedicines
            // 
            lblTotalMedicines.AutoSize = true;
            lblTotalMedicines.Location = new Point(15, 265);
            lblTotalMedicines.Name = "lblTotalMedicines";
            lblTotalMedicines.Size = new Size(152, 25);
            lblTotalMedicines.TabIndex = 2;
            lblTotalMedicines.Text = "Total Medicines: 0";
            // 
            // lblLowStock
            // 
            lblLowStock.AutoSize = true;
            lblLowStock.ForeColor = Color.Orange;
            lblLowStock.Location = new Point(250, 265);
            lblLowStock.Name = "lblLowStock";
            lblLowStock.Size = new Size(160, 25);
            lblLowStock.TabIndex = 3;
            lblLowStock.Text = "Low Stock Items: 0";
            // 
            // lblOutOfStock
            // 
            lblOutOfStock.AutoSize = true;
            lblOutOfStock.ForeColor = Color.Red;
            lblOutOfStock.Location = new Point(485, 265);
            lblOutOfStock.Name = "lblOutOfStock";
            lblOutOfStock.Size = new Size(131, 25);
            lblOutOfStock.TabIndex = 4;
            lblOutOfStock.Text = "Out of Stock: 0";
            // 
            // groupBoxInventorySearch
            // 
            groupBoxInventorySearch.BackColor = Color.White;
            groupBoxInventorySearch.Controls.Add(lblInventorySearchTitle);
            groupBoxInventorySearch.Controls.Add(lblSearchMedicine);
            groupBoxInventorySearch.Controls.Add(txtSearchMedicine);
            groupBoxInventorySearch.Controls.Add(btnSearchInventory);
            groupBoxInventorySearch.Location = new Point(16, 15);
            groupBoxInventorySearch.Name = "groupBoxInventorySearch";
            groupBoxInventorySearch.Size = new Size(880, 109);
            groupBoxInventorySearch.TabIndex = 0;
            groupBoxInventorySearch.TabStop = false;
            // 
            // lblInventorySearchTitle
            // 
            lblInventorySearchTitle.AutoSize = true;
            lblInventorySearchTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblInventorySearchTitle.ForeColor = Color.DeepSkyBlue;
            lblInventorySearchTitle.Location = new Point(15, 15);
            lblInventorySearchTitle.Name = "lblInventorySearchTitle";
            lblInventorySearchTitle.Size = new Size(136, 28);
            lblInventorySearchTitle.TabIndex = 0;
            lblInventorySearchTitle.Text = "Search & Filter";
            // 
            // lblSearchMedicine
            // 
            lblSearchMedicine.AutoSize = true;
            lblSearchMedicine.Location = new Point(15, 51);
            lblSearchMedicine.Name = "lblSearchMedicine";
            lblSearchMedicine.Size = new Size(140, 25);
            lblSearchMedicine.TabIndex = 1;
            lblSearchMedicine.Text = "Search Medicine";
            // 
            // txtSearchMedicine
            // 
            txtSearchMedicine.BorderStyle = BorderStyle.FixedSingle;
            txtSearchMedicine.Location = new Point(160, 47);
            txtSearchMedicine.Name = "txtSearchMedicine";
            txtSearchMedicine.PlaceholderText = "Enter medicine name...";
            txtSearchMedicine.Size = new Size(300, 31);
            txtSearchMedicine.TabIndex = 2;
            // 
            // btnSearchInventory
            // 
            btnSearchInventory.BackColor = Color.DodgerBlue;
            btnSearchInventory.ForeColor = Color.White;
            btnSearchInventory.Location = new Point(466, 44);
            btnSearchInventory.Name = "btnSearchInventory";
            btnSearchInventory.Size = new Size(90, 35);
            btnSearchInventory.TabIndex = 3;
            btnSearchInventory.Text = "Search";
            btnSearchInventory.UseVisualStyleBackColor = false;
            // 
            // mySqlCommand1
            // 
            mySqlCommand1.CacheAge = 0;
            mySqlCommand1.Connection = null;
            mySqlCommand1.EnableCaching = false;
            mySqlCommand1.Transaction = null;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.BorderStyle = BorderStyle.FixedSingle;
            pnlHeader.Controls.Add(label1);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(928, 77);
            pnlHeader.TabIndex = 2;
            // 
            // mySqlCommand2
            // 
            mySqlCommand2.CacheAge = 0;
            mySqlCommand2.Connection = null;
            mySqlCommand2.EnableCaching = false;
            mySqlCommand2.Transaction = null;
            // 
            // tabPagePrintPrescription
            // 
            tabPagePrintPrescription.Location = new Point(4, 34);
            tabPagePrintPrescription.Name = "tabPagePrintPrescription";
            tabPagePrintPrescription.Size = new Size(917, 927);
            tabPagePrintPrescription.TabIndex = 7;
            tabPagePrintPrescription.Text = "Print Prescription";
            tabPagePrintPrescription.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(928, 1055);
            Controls.Add(pnlHeader);
            Controls.Add(tabPage1);
            Name = "Form1";
            Text = "Hospital Records Management System";
            Load += Form1_Load;
            tabPage1.ResumeLayout(false);
            tabPagePatients.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPatients).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            tabPageDoctors.ResumeLayout(false);
            groupBoxDoctorRecords.ResumeLayout(false);
            groupBoxDoctorRecords.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDoctors).EndInit();
            groupBoxDoctorSearch.ResumeLayout(false);
            groupBoxDoctorSearch.PerformLayout();
            groupBoxDoctorInfo.ResumeLayout(false);
            groupBoxDoctorInfo.PerformLayout();
            tabPageVisits.ResumeLayout(false);
            groupBox6.ResumeLayout(false);
            groupBox6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVisits).EndInit();
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            tabPageAppointment.ResumeLayout(false);
            groupBox9.ResumeLayout(false);
            groupBox9.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAppointments).EndInit();
            groupBox8.ResumeLayout(false);
            groupBox8.PerformLayout();
            groupBox7.ResumeLayout(false);
            groupBox7.PerformLayout();
            tabPageDoctorSchedule.ResumeLayout(false);
            groupBox12.ResumeLayout(false);
            groupBox12.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSchedules).EndInit();
            groupBox11.ResumeLayout(false);
            groupBox11.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvWeeklyView).EndInit();
            groupBox10.ResumeLayout(false);
            groupBox10.PerformLayout();
            tabPagePrescription.ResumeLayout(false);
            tabPagePrescription.PerformLayout();
            groupBoxPrescriptionActions.ResumeLayout(false);
            groupBoxPrescriptionDoctorInfo.ResumeLayout(false);
            groupBoxPrescriptionDoctorInfo.PerformLayout();
            groupBoxMedicineList.ResumeLayout(false);
            groupBoxMedicineList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPrescriptionMedicines).EndInit();
            groupBoxPrescriptionHeader.ResumeLayout(false);
            groupBoxPrescriptionHeader.PerformLayout();
            tabPageInventory.ResumeLayout(false);
            groupBoxInventoryActions.ResumeLayout(false);
            groupBoxMedicineDetails.ResumeLayout(false);
            groupBoxMedicineDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numStockQty).EndInit();
            ((System.ComponentModel.ISupportInitialize)numReorderLevel).EndInit();
            groupBoxInventoryList.ResumeLayout(false);
            groupBoxInventoryList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInventory).EndInit();
            groupBoxInventorySearch.ResumeLayout(false);
            groupBoxInventorySearch.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private TabControl tabPage1;
        private TabPage tabPagePatients;
        private TabPage tabPageDoctors;
        private TabPage tabPageVisits;
        private GroupBox groupBox1;
        private TextBox txtPatientID;
        private Label label3;
        private Label lblPatientID;
        private Button btnClearPatient;
        private Button btnDeletePatient;
        private Button btnUpdatePatient;
        private Button btnAddPatient;
        private Label label5;
        private TextBox txtPatientName;
        private Label lblPatientName;
        private TextBox txtContactNumber;
        private GroupBox groupBox2;
        private Label label7;
        private Label label6;
        private GroupBox groupBox3;
        private Button btnSearchPatient;
        private TextBox txtSearchPatient;
        private DataGridView dgvPatients;
        private DateTimePicker dtpDateOfBirth;
        private MySql.Data.MySqlClient.MySqlCommand mySqlCommand1;
        private Panel pnlHeader;
        private Label label8;
        private MySql.Data.MySqlClient.MySqlCommand mySqlCommand2;

        private GroupBox groupBoxDoctorInfo;
        private Label labelDoctorInfo;
        private TextBox txtDoctorID;
        private Label lblDoctorID;
        private TextBox txtDoctorName;
        private Label lblDoctorName;
        private TextBox txtSpecialization;
        private Label lblSpecialization;
        private Button btnAddDoctor;
        private Button btnUpdateDoctor;
        private Button btnDeleteDoctor;
        private Button btnClearDoctor;

        private GroupBox groupBoxDoctorSearch;
        private Label labelDoctorSearch;
        private TextBox txtSearchDoctor;
        private Button btnSearchDoctor;

        private GroupBox groupBoxDoctorRecords;
        private Label labelDoctorRecords;
        private DataGridView dgvDoctors;
        private GroupBox groupBox4;
        private Button btnClearVisit;
        private Button btnDeleteVisit;
        private Button btnUpdateVisit;
        private Button btnAddVisit;
        private Label label2;
        private Label label4;
        private TextBox txtVisitID;
        private Label label9;
        private Label label10;
        private Label label13;
        private DateTimePicker dtpDateOfVisit;
        private Label label12;
        private ComboBox cboDoctorID;
        private Label label11;
        private ComboBox cboPatientID;
        private GroupBox groupBox5;
        private Button btnSearchVisit;
        private TextBox txtSearchVisit;
        private Label label15;
        private TextBox txtTreatment;
        private Label label14;
        private TextBox txtDiagnosis;
        private GroupBox groupBox6;
        private DataGridView dgvVisits;
        private Label label16;
        private TextBox txtNameD;
        private TextBox txtNameP;
        private Label label17;
        private Label label18;
        private TabPage tabPageAppointment;
        private GroupBox groupBox7;
        private Label label21;
        private TextBox textBox4;
        private Label label22;
        private DateTimePicker dtpAppointmentDate;
        private Label label23;
        private ComboBox cboAppointmentDoctor;
        private Label label24;
        private ComboBox cboAppointmentPatient;
        private Button btnClearAppointment;
        private Button btnCancelAppointment;
        private Button btnReschedule;
        private Button btnBookAppointment;
        private Label label25;
        private Label label26;
        private TextBox txtAppointmentID;
        private Label label27;
        private Label label28;
        private TabPage tabPageDoctorSchedule;
        private ComboBox cboAppointmentStatus;
        private Label label19;
        private ComboBox cboTimeSlot;
        private GroupBox groupBox8;
        private Button btnSearchAppointment;
        private TextBox txtSearchAppointments;
        private Label label20;
        private GroupBox groupBox9;
        private DataGridView dgvAppointments;
        private Label label29;
        private GroupBox groupBox10;
        private ComboBox cboDayOfWeek;
        private Label label36;
        private ComboBox cboScheduleStatus;
        private Label label30;
        private ComboBox comboBox2;
        private Label label31;
        private Label label33;
        private ComboBox cboScheduleDoctor;
        private Label label34;
        private Button btnClearSchedule;
        private Button btnDeleteSchedule;
        private Button btnUpdateSchedule;
        private Button btnAddSchedule;
        private Label label35;
        private TextBox txtScheduleID;
        private Label label37;
        private Label label38;
        private TextBox txtEndTime;
        private TextBox txtStartTime;
        private GroupBox groupBox12;
        private DataGridView dgvSchedules;
        private Label label39;
        private GroupBox groupBox11;
        private DataGridView dgvWeeklyView;
        private Label label32;
        private Button btnSearchSchedule;
        private TextBox txtSearchSchedule;
        private TextBox txtPurpose;
        private Button btnReports;
        private TabPage tabPagePrescription;
        private GroupBox groupBoxPrescriptionHeader;
        private GroupBox groupBoxMedicineList;
        private GroupBox groupBoxPrescriptionDoctorInfo;
        private GroupBox groupBoxPrescriptionActions;
        private Label lblPrescriptionTitle;
        private Label lblPrescriptionID;
        private TextBox txtPrescriptionID;
        private Button btnGeneratePresID;
        private Label lblConsultationID;
        private TextBox txtConsultationID;
        private Button btnSearchConsultation;
        private Label lblValidUntil;
        private DateTimePicker dtpValidUntil;
        private Label lblPrescriptionDate;
        private DateTimePicker dtpPrescriptionDate;
        private Label lblMedicineListTitle;
        private DataGridView dgvPrescriptionMedicines;
        private Button btnAddPrescriptionMedicine;
        private Button btnRemovePrescriptionMedicine;
        private Button btnClearPrescriptionMedicines;
        private Label lblDoctorInfoTitlePres;
        private Label lblPresDoctor;
        private Label lblLicenseNumber;
        private TextBox txtDocId;
        private CheckBox chkSignatureRequired;
        private Button btnSavePrescription;
        private Button btnPrintPrescription;
        private Button btnCancelPrescription;
        private Button btnNewPrescription;

        // Medicine Inventory Tab
        private TabPage tabPageInventory;
        private GroupBox groupBoxInventorySearch;
        private GroupBox groupBoxInventoryList;
        private GroupBox groupBoxMedicineDetails;
        private GroupBox groupBoxInventoryActions;
        private Label lblInventorySearchTitle;
        private Label lblSearchMedicine;
        private TextBox txtSearchMedicine;
        private Button btnSearchInventory;
        private Label lblInventoryTitle;
        private DataGridView dgvInventory;
        private Label lblTotalMedicines;
        private Label lblLowStock;
        private Label lblOutOfStock;
        private Label lblMedicineDetailsTitle;
        private Label lblMedicineID;
        private TextBox txtMedicineID;
        private Label lblMedicineName;
        private TextBox txtMedicineName;
        private Label lblDosageForm;
        private TextBox txtDosageForm;
        private Label lblUnitPrice;
        private TextBox txtUnitPrice;
        private Label lblStockQty;
        private NumericUpDown numStockQty;
        private Label lblReorderLevel;
        private NumericUpDown numReorderLevel;
        private Label lblExpiryDate;
        private DateTimePicker dtpExpiryDate;
        private Label lblDescription;
        private TextBox txtDescription;
        private Button btnAddInventoryMedicine;
        private Button btnUpdateInventoryMedicine;
        private Button btnDeleteInventoryMedicine;
        private Button btnClearInventoryMedicine;
        private ComboBox cmbDoctorsPrescription;
        private ComboBox cboConsultationID;
        private TextBox txtPrescriptionTreatment;
        private TextBox txtPrescriptionDiagnosis;
        private TextBox txtPresiptionName;
        private Label label42;
        private Label label41;
        private Label lblName2;
        private TabPage tabPagePrintPrescription;
        private GroupBox groupBoxPrintPrescriptionSelect;
        private Label lblSelectPrescriptionTitle;
        private Label lblSelectPrescriptionID;
        private ComboBox cboPrintPrescriptionID;
        private Button btnLoadPrescription;
        private Button btnRefreshPrescriptions;
        private GroupBox groupBoxPrescriptionPreview;
        private Label lblPrescriptionPreviewTitle;
        private TextBox txtPrescriptionPreview;
        private Button btnPrintSelectedPrescription;
        private Button btnClearPreview;
    }
}