namespace Voltes
{
    partial class AppointmentReportsForm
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
            pnlTop = new Panel();
            lblTitle = new Label();
            btnClose = new Button();
            pnlFilters = new Panel();
            grpFilters = new GroupBox();
            btnAll = new Button();
            btnToday = new Button();
            btnThisWeek = new Button();
            btnThisMonth = new Button();
            btnLastMonth = new Button();
            cboReportType = new ComboBox();
            lblReportType = new Label();
            cboStatus = new ComboBox();
            lblStatus = new Label();
            cboDoctor = new ComboBox();
            lblDoctor = new Label();
            dtpEndDate = new DateTimePicker();
            lblEndDate = new Label();
            dtpStartDate = new DateTimePicker();
            lblStartDate = new Label();
            btnGenerateReport = new Button();
            btnClear = new Button();
            pnlActions = new Panel();
            btnExport = new Button();
            btnPrint = new Button();
            lblRecordCount = new Label();
            pnlStatistics = new Panel();
            grpStatistics = new GroupBox();
            lblCompletionRate = new Label();
            lblNoShow = new Label();
            lblCancelled = new Label();
            lblCompleted = new Label();
            lblTotalAppointments = new Label();
            pnlMain = new Panel();
            dgvReport = new DataGridView();
            pnlTop.SuspendLayout();
            pnlFilters.SuspendLayout();
            grpFilters.SuspendLayout();
            pnlActions.SuspendLayout();
            pnlStatistics.SuspendLayout();
            grpStatistics.SuspendLayout();
            pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.FromArgb(41, 128, 185);
            pnlTop.Controls.Add(lblTitle);
            pnlTop.Controls.Add(btnClose);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Margin = new Padding(4, 5, 4, 5);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(928, 92);
            pnlTop.TabIndex = 0;
            pnlTop.Paint += pnlTop_Paint;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(27, 18);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(375, 41);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "📊 Appointment Reports";
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.BackColor = Color.FromArgb(231, 76, 60);
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(-268, 14);
            btnClose.Margin = new Padding(4, 5, 4, 5);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(37, 45);
            btnClose.TabIndex = 1;
            btnClose.Text = "✕";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // pnlFilters
            // 
            pnlFilters.BackColor = Color.White;
            pnlFilters.Controls.Add(grpFilters);
            pnlFilters.Dock = DockStyle.Top;
            pnlFilters.Location = new Point(0, 92);
            pnlFilters.Margin = new Padding(4, 5, 4, 5);
            pnlFilters.Name = "pnlFilters";
            pnlFilters.Padding = new Padding(13, 15, 13, 15);
            pnlFilters.Size = new Size(928, 338);
            pnlFilters.TabIndex = 1;
            // 
            // grpFilters
            // 
            grpFilters.Controls.Add(btnAll);
            grpFilters.Controls.Add(btnToday);
            grpFilters.Controls.Add(btnThisWeek);
            grpFilters.Controls.Add(btnThisMonth);
            grpFilters.Controls.Add(btnLastMonth);
            grpFilters.Controls.Add(cboReportType);
            grpFilters.Controls.Add(lblReportType);
            grpFilters.Controls.Add(cboStatus);
            grpFilters.Controls.Add(lblStatus);
            grpFilters.Controls.Add(cboDoctor);
            grpFilters.Controls.Add(lblDoctor);
            grpFilters.Controls.Add(dtpEndDate);
            grpFilters.Controls.Add(lblEndDate);
            grpFilters.Controls.Add(dtpStartDate);
            grpFilters.Controls.Add(lblStartDate);
            grpFilters.Controls.Add(btnGenerateReport);
            grpFilters.Controls.Add(btnClear);
            grpFilters.Dock = DockStyle.Fill;
            grpFilters.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            grpFilters.Location = new Point(13, 15);
            grpFilters.Margin = new Padding(4, 5, 4, 5);
            grpFilters.Name = "grpFilters";
            grpFilters.Padding = new Padding(4, 5, 4, 5);
            grpFilters.Size = new Size(902, 308);
            grpFilters.TabIndex = 0;
            grpFilters.TabStop = false;
            grpFilters.Text = "Report Filters";
            // 
            // btnAll
            // 
            btnAll.BackColor = Color.FromArgb(52, 152, 219);
            btnAll.FlatStyle = FlatStyle.Flat;
            btnAll.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            btnAll.ForeColor = Color.White;
            btnAll.Location = new Point(608, 231);
            btnAll.Margin = new Padding(4, 5, 4, 5);
            btnAll.Name = "btnAll";
            btnAll.Size = new Size(133, 54);
            btnAll.TabIndex = 13;
            btnAll.Text = "All Records";
            btnAll.UseVisualStyleBackColor = false;
            btnAll.Click += btnAll_Click_1;
            // 
            // btnToday
            // 
            btnToday.BackColor = Color.FromArgb(52, 152, 219);
            btnToday.FlatStyle = FlatStyle.Flat;
            btnToday.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            btnToday.ForeColor = Color.White;
            btnToday.Location = new Point(27, 231);
            btnToday.Margin = new Padding(4, 5, 4, 5);
            btnToday.Name = "btnToday";
            btnToday.Size = new Size(133, 54);
            btnToday.TabIndex = 15;
            btnToday.Text = "Today";
            btnToday.UseVisualStyleBackColor = false;
            btnToday.Click += btnQuickFilter_Click;
            // 
            // btnThisWeek
            // 
            btnThisWeek.BackColor = Color.FromArgb(52, 152, 219);
            btnThisWeek.FlatStyle = FlatStyle.Flat;
            btnThisWeek.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            btnThisWeek.ForeColor = Color.White;
            btnThisWeek.Location = new Point(173, 231);
            btnThisWeek.Margin = new Padding(4, 5, 4, 5);
            btnThisWeek.Name = "btnThisWeek";
            btnThisWeek.Size = new Size(133, 54);
            btnThisWeek.TabIndex = 14;
            btnThisWeek.Text = "This Week";
            btnThisWeek.UseVisualStyleBackColor = false;
            btnThisWeek.Click += btnQuickFilter_Click;
            // 
            // btnThisMonth
            // 
            btnThisMonth.BackColor = Color.FromArgb(52, 152, 219);
            btnThisMonth.FlatStyle = FlatStyle.Flat;
            btnThisMonth.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            btnThisMonth.ForeColor = Color.White;
            btnThisMonth.Location = new Point(320, 231);
            btnThisMonth.Margin = new Padding(4, 5, 4, 5);
            btnThisMonth.Name = "btnThisMonth";
            btnThisMonth.Size = new Size(133, 54);
            btnThisMonth.TabIndex = 13;
            btnThisMonth.Text = "This Month";
            btnThisMonth.UseVisualStyleBackColor = false;
            btnThisMonth.Click += btnQuickFilter_Click;
            // 
            // btnLastMonth
            // 
            btnLastMonth.BackColor = Color.FromArgb(52, 152, 219);
            btnLastMonth.FlatStyle = FlatStyle.Flat;
            btnLastMonth.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            btnLastMonth.ForeColor = Color.White;
            btnLastMonth.Location = new Point(467, 231);
            btnLastMonth.Margin = new Padding(4, 5, 4, 5);
            btnLastMonth.Name = "btnLastMonth";
            btnLastMonth.Size = new Size(133, 54);
            btnLastMonth.TabIndex = 12;
            btnLastMonth.Text = "Last Month";
            btnLastMonth.UseVisualStyleBackColor = false;
            btnLastMonth.Click += btnQuickFilter_Click;
            // 
            // cboReportType
            // 
            cboReportType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboReportType.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            cboReportType.FormattingEnabled = true;
            cboReportType.Items.AddRange(new object[] { "Detailed Report", "Daily Summary", "Weekly Summary", "Monthly Summary", "Doctor Summary", "Status Summary" });
            cboReportType.Location = new Point(467, 55);
            cboReportType.Margin = new Padding(4, 5, 4, 5);
            cboReportType.Name = "cboReportType";
            cboReportType.Size = new Size(167, 31);
            cboReportType.TabIndex = 11;
            cboReportType.SelectedIndexChanged += cboReportType_SelectedIndexChanged;
            // 
            // lblReportType
            // 
            lblReportType.AutoSize = true;
            lblReportType.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            lblReportType.Location = new Point(348, 63);
            lblReportType.Margin = new Padding(4, 0, 4, 0);
            lblReportType.Name = "lblReportType";
            lblReportType.Size = new Size(105, 23);
            lblReportType.TabIndex = 10;
            lblReportType.Text = "Report Type:";
            lblReportType.Click += lblReportType_Click;
            // 
            // cboStatus
            // 
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            cboStatus.FormattingEnabled = true;
            cboStatus.Location = new Point(467, 154);
            cboStatus.Margin = new Padding(4, 5, 4, 5);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(167, 31);
            cboStatus.TabIndex = 9;
            cboStatus.SelectedIndexChanged += cboStatus_SelectedIndexChanged;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            lblStatus.Location = new Point(348, 154);
            lblStatus.Margin = new Padding(4, 0, 4, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(60, 23);
            lblStatus.TabIndex = 8;
            lblStatus.Text = "Status:";
            // 
            // cboDoctor
            // 
            cboDoctor.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDoctor.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            cboDoctor.FormattingEnabled = true;
            cboDoctor.Location = new Point(467, 99);
            cboDoctor.Margin = new Padding(4, 5, 4, 5);
            cboDoctor.Name = "cboDoctor";
            cboDoctor.Size = new Size(167, 31);
            cboDoctor.TabIndex = 7;
            // 
            // lblDoctor
            // 
            lblDoctor.AutoSize = true;
            lblDoctor.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            lblDoctor.Location = new Point(348, 107);
            lblDoctor.Margin = new Padding(4, 0, 4, 0);
            lblDoctor.Name = "lblDoctor";
            lblDoctor.Size = new Size(66, 23);
            lblDoctor.TabIndex = 6;
            lblDoctor.Text = "Doctor:";
            // 
            // dtpEndDate
            // 
            dtpEndDate.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            dtpEndDate.Format = DateTimePickerFormat.Short;
            dtpEndDate.Location = new Point(150, 100);
            dtpEndDate.Margin = new Padding(4, 5, 4, 5);
            dtpEndDate.Name = "dtpEndDate";
            dtpEndDate.Size = new Size(156, 30);
            dtpEndDate.TabIndex = 5;
            // 
            // lblEndDate
            // 
            lblEndDate.AutoSize = true;
            lblEndDate.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            lblEndDate.Location = new Point(27, 107);
            lblEndDate.Margin = new Padding(4, 0, 4, 0);
            lblEndDate.Name = "lblEndDate";
            lblEndDate.Size = new Size(84, 23);
            lblEndDate.TabIndex = 4;
            lblEndDate.Text = "End Date:";
            // 
            // dtpStartDate
            // 
            dtpStartDate.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            dtpStartDate.Format = DateTimePickerFormat.Short;
            dtpStartDate.Location = new Point(150, 56);
            dtpStartDate.Margin = new Padding(4, 5, 4, 5);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(156, 30);
            dtpStartDate.TabIndex = 3;
            // 
            // lblStartDate
            // 
            lblStartDate.AutoSize = true;
            lblStartDate.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            lblStartDate.Location = new Point(27, 61);
            lblStartDate.Margin = new Padding(4, 0, 4, 0);
            lblStartDate.Name = "lblStartDate";
            lblStartDate.Size = new Size(90, 23);
            lblStartDate.TabIndex = 2;
            lblStartDate.Text = "Start Date:";
            lblStartDate.Click += lblStartDate_Click;
            // 
            // btnGenerateReport
            // 
            btnGenerateReport.BackColor = Color.FromArgb(46, 204, 113);
            btnGenerateReport.FlatStyle = FlatStyle.Flat;
            btnGenerateReport.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            btnGenerateReport.ForeColor = Color.White;
            btnGenerateReport.Location = new Point(691, 44);
            btnGenerateReport.Margin = new Padding(4, 5, 4, 5);
            btnGenerateReport.Name = "btnGenerateReport";
            btnGenerateReport.Size = new Size(159, 54);
            btnGenerateReport.TabIndex = 1;
            btnGenerateReport.Text = "📊 Generate";
            btnGenerateReport.UseVisualStyleBackColor = false;
            btnGenerateReport.Click += btnGenerateReport_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(149, 165, 166);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(691, 139);
            btnClear.Margin = new Padding(4, 5, 4, 5);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(160, 56);
            btnClear.TabIndex = 0;
            btnClear.Text = "🗑️ Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // pnlActions
            // 
            pnlActions.BackColor = Color.FromArgb(236, 240, 241);
            pnlActions.Controls.Add(btnExport);
            pnlActions.Controls.Add(btnPrint);
            pnlActions.Controls.Add(lblRecordCount);
            pnlActions.Dock = DockStyle.Top;
            pnlActions.Location = new Point(0, 430);
            pnlActions.Margin = new Padding(4, 5, 4, 5);
            pnlActions.Name = "pnlActions";
            pnlActions.Size = new Size(928, 92);
            pnlActions.TabIndex = 2;
            // 
            // btnExport
            // 
            btnExport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExport.BackColor = Color.FromArgb(39, 174, 96);
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnExport.ForeColor = Color.White;
            btnExport.Location = new Point(568, 15);
            btnExport.Margin = new Padding(4, 5, 4, 5);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(160, 62);
            btnExport.TabIndex = 2;
            btnExport.Text = "📥 Export CSV";
            btnExport.UseVisualStyleBackColor = false;
            btnExport.Click += btnExport_Click;
            // 
            // btnPrint
            // 
            btnPrint.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPrint.BackColor = Color.FromArgb(155, 89, 182);
            btnPrint.FlatStyle = FlatStyle.Flat;
            btnPrint.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnPrint.ForeColor = Color.White;
            btnPrint.Location = new Point(736, 15);
            btnPrint.Margin = new Padding(4, 5, 4, 5);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(160, 62);
            btnPrint.TabIndex = 1;
            btnPrint.Text = "🖨️ Print";
            btnPrint.UseVisualStyleBackColor = false;
            btnPrint.Click += btnPrint_Click;
            // 
            // lblRecordCount
            // 
            lblRecordCount.AutoSize = true;
            lblRecordCount.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            lblRecordCount.Location = new Point(27, 31);
            lblRecordCount.Margin = new Padding(4, 0, 4, 0);
            lblRecordCount.Name = "lblRecordCount";
            lblRecordCount.Size = new Size(152, 25);
            lblRecordCount.TabIndex = 0;
            lblRecordCount.Text = "Total Records: 0";
            // 
            // pnlStatistics
            // 
            pnlStatistics.BackColor = Color.White;
            pnlStatistics.Controls.Add(grpStatistics);
            pnlStatistics.Location = new Point(0, 800);
            pnlStatistics.Margin = new Padding(4, 5, 4, 5);
            pnlStatistics.Name = "pnlStatistics";
            pnlStatistics.Padding = new Padding(13, 15, 13, 15);
            pnlStatistics.Size = new Size(928, 154);
            pnlStatistics.TabIndex = 3;
            pnlStatistics.Paint += pnlStatistics_Paint;
            // 
            // grpStatistics
            // 
            grpStatistics.Controls.Add(lblCompletionRate);
            grpStatistics.Controls.Add(lblNoShow);
            grpStatistics.Controls.Add(lblCancelled);
            grpStatistics.Controls.Add(lblCompleted);
            grpStatistics.Controls.Add(lblTotalAppointments);
            grpStatistics.Dock = DockStyle.Fill;
            grpStatistics.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            grpStatistics.Location = new Point(13, 15);
            grpStatistics.Margin = new Padding(4, 5, 4, 5);
            grpStatistics.Name = "grpStatistics";
            grpStatistics.Padding = new Padding(4, 5, 4, 5);
            grpStatistics.Size = new Size(902, 124);
            grpStatistics.TabIndex = 0;
            grpStatistics.TabStop = false;
            grpStatistics.Text = "Statistics";
            grpStatistics.Enter += grpStatistics_Enter;
            // 
            // lblCompletionRate
            // 
            lblCompletionRate.AutoSize = true;
            lblCompletionRate.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lblCompletionRate.ForeColor = Color.FromArgb(241, 196, 15);
            lblCompletionRate.Location = new Point(640, 54);
            lblCompletionRate.Margin = new Padding(4, 0, 4, 0);
            lblCompletionRate.Name = "lblCompletionRate";
            lblCompletionRate.Size = new Size(210, 28);
            lblCompletionRate.TabIndex = 4;
            lblCompletionRate.Text = "Completion Rate: 0%";
            // 
            // lblNoShow
            // 
            lblNoShow.AutoSize = true;
            lblNoShow.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lblNoShow.ForeColor = Color.FromArgb(149, 165, 166);
            lblNoShow.Location = new Point(478, 54);
            lblNoShow.Margin = new Padding(4, 0, 4, 0);
            lblNoShow.Name = "lblNoShow";
            lblNoShow.Size = new Size(122, 28);
            lblNoShow.TabIndex = 3;
            lblNoShow.Text = "No-Show: 0";
            // 
            // lblCancelled
            // 
            lblCancelled.AutoSize = true;
            lblCancelled.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lblCancelled.ForeColor = Color.FromArgb(231, 76, 60);
            lblCancelled.Location = new Point(142, 54);
            lblCancelled.Margin = new Padding(4, 0, 4, 0);
            lblCancelled.Name = "lblCancelled";
            lblCancelled.Size = new Size(126, 28);
            lblCancelled.TabIndex = 2;
            lblCancelled.Text = "Cancelled: 0";
            // 
            // lblCompleted
            // 
            lblCompleted.AutoSize = true;
            lblCompleted.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lblCompleted.ForeColor = Color.FromArgb(46, 204, 113);
            lblCompleted.Location = new Point(298, 54);
            lblCompleted.Margin = new Padding(4, 0, 4, 0);
            lblCompleted.Name = "lblCompleted";
            lblCompleted.Size = new Size(137, 28);
            lblCompleted.TabIndex = 1;
            lblCompleted.Text = "Completed: 0";
            // 
            // lblTotalAppointments
            // 
            lblTotalAppointments.AutoSize = true;
            lblTotalAppointments.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lblTotalAppointments.ForeColor = Color.FromArgb(52, 152, 219);
            lblTotalAppointments.Location = new Point(14, 54);
            lblTotalAppointments.Margin = new Padding(4, 0, 4, 0);
            lblTotalAppointments.Name = "lblTotalAppointments";
            lblTotalAppointments.Size = new Size(82, 28);
            lblTotalAppointments.TabIndex = 0;
            lblTotalAppointments.Text = "Total: 0";
            // 
            // pnlMain
            // 
            pnlMain.Controls.Add(dgvReport);
            pnlMain.Location = new Point(0, 522);
            pnlMain.Margin = new Padding(4, 5, 4, 5);
            pnlMain.Name = "pnlMain";
            pnlMain.Padding = new Padding(13, 15, 13, 1);
            pnlMain.Size = new Size(928, 250);
            pnlMain.TabIndex = 4;
            pnlMain.Paint += pnlMain_Paint;
            // 
            // dgvReport
            // 
            dgvReport.AllowUserToAddRows = false;
            dgvReport.AllowUserToDeleteRows = false;
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReport.BackgroundColor = Color.White;
            dgvReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReport.Location = new Point(13, 15);
            dgvReport.Margin = new Padding(4, 5, 4, 5);
            dgvReport.MinimumSize = new Size(0, 200);
            dgvReport.Name = "dgvReport";
            dgvReport.ReadOnly = true;
            dgvReport.RowHeadersWidth = 51;
            dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReport.Size = new Size(902, 200);
            dgvReport.TabIndex = 0;
            // 
            // AppointmentReportsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(236, 240, 241);
            ClientSize = new Size(928, 953);
            Controls.Add(pnlMain);
            Controls.Add(pnlStatistics);
            Controls.Add(pnlActions);
            Controls.Add(pnlFilters);
            Controls.Add(pnlTop);
            Margin = new Padding(4, 5, 4, 5);
            Name = "AppointmentReportsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Appointment Reports";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlFilters.ResumeLayout(false);
            grpFilters.ResumeLayout(false);
            grpFilters.PerformLayout();
            pnlActions.ResumeLayout(false);
            pnlActions.PerformLayout();
            pnlStatistics.ResumeLayout(false);
            grpStatistics.ResumeLayout(false);
            grpStatistics.PerformLayout();
            pnlMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop;
        private Label lblTitle;
        private Button btnClose;
        private Panel pnlFilters;
        private GroupBox grpFilters;
        private DateTimePicker dtpStartDate;
        private Label lblStartDate;
        private DateTimePicker dtpEndDate;
        private Label lblEndDate;
        private ComboBox cboDoctor;
        private Label lblDoctor;
        private ComboBox cboStatus;
        private Label lblStatus;
        private ComboBox cboReportType;
        private Label lblReportType;
        private Button btnGenerateReport;
        private Button btnClear;
        private Button btnToday;
        private Button btnThisWeek;
        private Button btnThisMonth;
        private Button btnLastMonth;
        private Panel pnlActions;
        private Button btnExport;
        private Label lblRecordCount;
        private Panel pnlStatistics;
        private GroupBox grpStatistics;
        private Label lblTotalAppointments;
        private Label lblCompleted;
        private Label lblCancelled;
        private Label lblNoShow;
        private Label lblCompletionRate;
        private Panel pnlMain;
        private DataGridView dgvReport;
        private Button btnPrint;
        private Button btnAll;
    }
}