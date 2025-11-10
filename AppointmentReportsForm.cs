using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1.Cmp;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Voltes
{
    public partial class AppointmentReportsForm : Form
    {
        private int currentUserId;
        private string currentUsername;

        public AppointmentReportsForm(int userId, string username)
        {
            InitializeComponent();
            currentUserId = userId;
            currentUsername = username;
            InitializeFormData();
        }

        public AppointmentReportsForm() : this(1, "System")
        {
        }

        private void InitializeFormData()
        {
            // Set to current month by default
            DateTime today = DateTime.Now.Date;
            dtpStartDate.Value = new DateTime(today.Year, today.Month, 1);
            dtpEndDate.Value = today;

            LoadDoctorsFilter();
            LoadStatusFilter();
            cboReportType.SelectedIndex = 0;
            GenerateReport();
        }

        private void LoadDoctorsFilter()
        {
            try
            {
                DataTable dt = DatabaseHelper.GetDoctorsForComboBox();

                // Add "All Doctors" option
                DataRow allRow = dt.NewRow();
                allRow["doctor_id"] = "";
                allRow["name"] = "All Doctors";
                allRow["specialty"] = "";
                dt.Rows.InsertAt(allRow, 0);

                cboDoctor.DisplayMember = "name";
                cboDoctor.ValueMember = "doctor_id";
                cboDoctor.DataSource = dt;
                cboDoctor.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading doctors: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadStatusFilter()
        {
            cboStatus.Items.Clear();
            cboStatus.Items.Add("All Status");
            cboStatus.Items.Add("Scheduled");
            cboStatus.Items.Add("Confirmed");
            cboStatus.Items.Add("Completed");
            cboStatus.Items.Add("Cancelled");
            cboStatus.Items.Add("No-Show");
            cboStatus.SelectedIndex = 0;
        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            GenerateReport();
        }

        private void GenerateReport()
        {
            try
            {
                DateTime startDate = dtpStartDate.Value.Date;
                DateTime endDate = dtpEndDate.Value.Date;

                // Validate date range
                if (startDate > endDate)
                {
                    MessageBox.Show("Start date cannot be later than end date!", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string status = cboStatus.SelectedIndex == 0 ? "" : cboStatus.Text;
                string doctorId = cboDoctor.SelectedValue?.ToString() ?? "";

                DataTable dt = null;
                string reportTitle = "";

                switch (cboReportType.SelectedIndex)
                {
                    case 0: // Detailed Report
                        dt = DatabaseHelper.GetAppointmentReport(startDate, endDate, status, doctorId);
                        reportTitle = "Detailed Appointment Report";
                        break;

                    case 1: // Daily Summary
                        dt = DatabaseHelper.GetDailySummaryReport(startDate, endDate, status, doctorId);
                        reportTitle = "Daily Summary Report";
                        break;

                    case 2: // Weekly Summary
                        dt = DatabaseHelper.GetWeeklySummaryReport(startDate, endDate, status, doctorId);
                        reportTitle = "Weekly Summary Report";
                        break;

                    case 3: // Monthly Summary
                        dt = DatabaseHelper.GetMonthlySummaryReport(startDate, endDate, status, doctorId);
                        reportTitle = "Monthly Summary Report";
                        break;

                    case 4: // Doctor Summary
                        dt = DatabaseHelper.GetDoctorSummaryReport(startDate, endDate, status, doctorId);
                        reportTitle = "Doctor Summary Report";
                        break;

                    case 5: // Status Summary
                        dt = DatabaseHelper.GetStatusSummaryReport(startDate, endDate, status, doctorId);
                        reportTitle = "Status Summary Report";
                        break;
                }

                if (dt != null && dt.Rows.Count > 0)
                {
                    dgvReport.DataSource = dt;
                    FormatDataGridView();

                    lblRecordCount.Text = $"Total Records: {dt.Rows.Count}";
                    DisplayStatistics(startDate, endDate, status, doctorId);

                }
                else
                {
                    dgvReport.DataSource = null;
                    lblRecordCount.Text = "Total Records: 0";
                    ClearStatistics();
                    MessageBox.Show("No data found for the selected criteria.", "No Data",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating report:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatDataGridView()
        {
            if (dgvReport.Columns.Count > 0)
            {
                dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvReport.AllowUserToAddRows = false;
                dgvReport.ReadOnly = true;
                dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                // Alternate row colors
                dgvReport.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;

                // Format date columns
                foreach (DataGridViewColumn col in dgvReport.Columns)
                {
                    if (col.Name.Contains("Date") || col.Name.Contains("date"))
                    {
                        col.DefaultCellStyle.Format = "yyyy-MM-dd";
                    }
                }
            }
        }

        private void DisplayStatistics(DateTime startDate, DateTime endDate, string status, string doctorId)
        {
            try
            {
                DataTable stats = DatabaseHelper.GetAppointmentStatistics(startDate, endDate, status, doctorId);

                if (stats.Rows.Count > 0)
                {
                    DataRow row = stats.Rows[0];

                    lblTotalAppointments.Text = $"Total: {row["Total"]}";
                    lblCompleted.Text = $"Completed: {row["Completed"]}";
                    lblCancelled.Text = $"Cancelled: {row["Cancelled"]}";
                    lblNoShow.Text = $"No-Show: {row["NoShow"]}";

                    int total = Convert.ToInt32(row["Total"]);
                    int completed = Convert.ToInt32(row["Completed"]);

                    if (total > 0)
                    {
                        double completionRate = (completed * 100.0) / total;
                        lblCompletionRate.Text = $"Completion Rate: {completionRate:F2}%";
                    }
                    else
                    {
                        lblCompletionRate.Text = "Completion Rate: 0%";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading statistics:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearStatistics()
        {
            lblTotalAppointments.Text = "Total: 0";
            lblCompleted.Text = "Completed: 0";
            lblCancelled.Text = "Cancelled: 0";
            lblNoShow.Text = "No-Show: 0";
            lblCompletionRate.Text = "Completion Rate: 0%";
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvReport.Rows.Count == 0)
                {
                    MessageBox.Show("No data to export!", "Export Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                SaveFileDialog sfd = new SaveFileDialog
                {
                    Filter = "CSV files (.csv)|.csv|All files (.)|*.*",
                    FileName = $"AppointmentReport_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
                };

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (System.IO.StreamWriter sw = new System.IO.StreamWriter(sfd.FileName))
                    {
                        // Write headers
                        for (int i = 0; i < dgvReport.Columns.Count; i++)
                        {
                            sw.Write(dgvReport.Columns[i].HeaderText);
                            if (i < dgvReport.Columns.Count - 1)
                                sw.Write(",");
                        }
                        sw.WriteLine();

                        // Write data
                        foreach (DataGridViewRow row in dgvReport.Rows)
                        {
                            for (int i = 0; i < dgvReport.Columns.Count; i++)
                            {
                                sw.Write(row.Cells[i].Value?.ToString() ?? "");
                                if (i < dgvReport.Columns.Count - 1)
                                    sw.Write(",");
                            }
                            sw.WriteLine();
                        }
                    }

                    MessageBox.Show("Report exported successfully!", "Export Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting report:\n{ex.Message}", "Export Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvReport.Rows.Count == 0)
                {
                    MessageBox.Show("No data to print!", "Print Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Create print preview
                PrintPreviewDialog ppd = new PrintPreviewDialog();
                System.Drawing.Printing.PrintDocument pd = new System.Drawing.Printing.PrintDocument();
                pd.PrintPage += Pd_PrintPage;
                ppd.Document = pd;
                ppd.ShowDialog();

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error printing report:\n{ex.Message}", "Print Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int currentPrintRow = 0;

        private void Pd_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            int x = 50;
            int y = 50;
            int rowHeight = 20;

            // Print title
            e.Graphics.DrawString($"{cboReportType.Text}", new Font("Arial", 16, FontStyle.Bold), Brushes.Black, x, y);
            y += 40;

            e.Graphics.DrawString($"Period: {dtpStartDate.Value:yyyy-MM-dd} to {dtpEndDate.Value:yyyy-MM-dd}",
                new Font("Arial", 10), Brushes.Black, x, y);
            y += 30;

            // Print headers
            int colX = x;
            foreach (DataGridViewColumn col in dgvReport.Columns)
            {
                e.Graphics.DrawString(col.HeaderText, new Font("Arial", 10, FontStyle.Bold),
                    Brushes.Black, colX, y);
                colX += 150;
            }
            y += rowHeight + 10;

            // Print rows
            while (currentPrintRow < dgvReport.Rows.Count && y < e.MarginBounds.Bottom)
            {
                colX = x;
                foreach (DataGridViewCell cell in dgvReport.Rows[currentPrintRow].Cells)
                {
                    e.Graphics.DrawString(cell.Value?.ToString() ?? "", new Font("Arial", 9),
                        Brushes.Black, colX, y);
                    colX += 150;
                }
                y += rowHeight;
                currentPrintRow++;
            }

            e.HasMorePages = currentPrintRow < dgvReport.Rows.Count;
            if (!e.HasMorePages)
                currentPrintRow = 0;
        }

        private void btnQuickFilter_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            DateTime today = DateTime.Now.Date;

            switch (btn.Text)
            {
                case "Today":
                    dtpStartDate.Value = today;
                    dtpEndDate.Value = today;
                    break;

                case "This Week":
                    int diff = (7 + (today.DayOfWeek - DayOfWeek.Monday)) % 7;
                    DateTime startOfWeek = today.AddDays(-1 * diff);
                    dtpStartDate.Value = startOfWeek;
                    dtpEndDate.Value = startOfWeek.AddDays(6); // Sunday
                    break;

                case "This Month":
                    dtpStartDate.Value = new DateTime(today.Year, today.Month, 1);
                    dtpEndDate.Value = new DateTime(today.Year, today.Month,
                        DateTime.DaysInMonth(today.Year, today.Month));
                    break;

                case "Last Month":
                    DateTime lastMonth = today.AddMonths(-1);
                    dtpStartDate.Value = new DateTime(lastMonth.Year, lastMonth.Month, 1);
                    dtpEndDate.Value = new DateTime(lastMonth.Year, lastMonth.Month,
                        DateTime.DaysInMonth(lastMonth.Year, lastMonth.Month));
                    break;
            }

            GenerateReport();
        }

        private void btnAll_Click_1(object sender, EventArgs e)
        {
            dtpStartDate.Value = new DateTime(2000, 1, 1);
            dtpEndDate.Value = DateTime.Now.AddYears(10);
            GenerateReport();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            cboDoctor.SelectedIndex = 0;
            cboStatus.SelectedIndex = 0;
            cboReportType.SelectedIndex = 0;
            dtpStartDate.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpEndDate.Value = DateTime.Now;
            dgvReport.DataSource = null;
            ClearStatistics();
            lblRecordCount.Text = "Total Records: 0";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cboReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Auto-generate when report type changes
            if (dgvReport.Rows.Count > 0)
            {
                GenerateReport();
            }
        }

        private void pnlTop_Paint(object sender, PaintEventArgs e)
        {

        }

        private void grpStatistics_Enter(object sender, EventArgs e)
        {

        }

        private void lblStartDate_Click(object sender, EventArgs e)
        {

        }

        private void lblReportType_Click(object sender, EventArgs e)
        {

        }

        private void pnlStatistics_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlMain_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cboStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        
    }
}