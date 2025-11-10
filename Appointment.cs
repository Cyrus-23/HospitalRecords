using System;
using System.Data;
using System.Windows.Forms;
using System.Drawing;
using MySql.Data.MySqlClient;

namespace Voltes
{
    public partial class BookAppointmentForm : Form
    {
        private int currentUserId;
        private string currentUsername;

        // Constructor with parameters (for when user is logged in)
        public BookAppointmentForm(int userId, string username)
        {
            InitializeComponent();
            currentUserId = userId;
            currentUsername = username;

            InitializeFormData();
            LoadAllAppointments();
            btnClose.Click += btnClose_Click;
        }

        // Default constructor (for testing or direct access)
        public BookAppointmentForm() : this(1, "System")
        {
        }

        private void InitializeFormData()
        {
            txtAppointmentID.Text = DatabaseHelper.GenerateAppointmentId();
            LoadPatients();
            LoadDoctors();
            PopulateTimeSlots();
            PopulateAppointmentStatus();

            // Set date constraints
            dtpAppointmentDate.MinDate = DateTime.Today;
            dtpAppointmentDate.MaxDate = DateTime.Today.AddMonths(3);
            dtpAppointmentDate.Value = DateTime.Today;

            // Wire up doctor selection event
            cboAppointmentDoctor.SelectedIndexChanged += cboAppointmentDoctor_SelectedIndexChanged;
        }

        private void LoadPatients()
        {
            try
            {
                DataTable dt = DatabaseHelper.GetPatientsForComboBox();
                cboAppointmentPatient.DisplayMember = "name";
                cboAppointmentPatient.ValueMember = "patient_id";
                cboAppointmentPatient.DataSource = dt;
                cboAppointmentPatient.SelectedIndex = -1;

                // Enable AutoComplete
                cboAppointmentPatient.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                cboAppointmentPatient.AutoCompleteSource = AutoCompleteSource.ListItems;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading patients: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDoctors()
        {
            try
            {
                DataTable dt = DatabaseHelper.GetDoctorsForComboBox();
                cboAppointmentDoctor.DisplayMember = "name";
                cboAppointmentDoctor.ValueMember = "doctor_id";
                cboAppointmentDoctor.DataSource = dt;
                cboAppointmentDoctor.SelectedIndex = -1;

                // Enable AutoComplete
                cboAppointmentDoctor.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                cboAppointmentDoctor.AutoCompleteSource = AutoCompleteSource.ListItems;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading doctors: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PopulateTimeSlots()
        {
            cboTimeSlot.Items.Clear();
            cboTimeSlot.Items.Add("08:00 AM");
            cboTimeSlot.Items.Add("08:30 AM");
            cboTimeSlot.Items.Add("09:00 AM");
            cboTimeSlot.Items.Add("09:30 AM");
            cboTimeSlot.Items.Add("10:00 AM");
            cboTimeSlot.Items.Add("10:30 AM");
            cboTimeSlot.Items.Add("11:00 AM");
            cboTimeSlot.Items.Add("11:30 AM");
            cboTimeSlot.Items.Add("12:00 PM");
            cboTimeSlot.Items.Add("12:30 PM");
            cboTimeSlot.Items.Add("01:00 PM");
            cboTimeSlot.Items.Add("01:30 PM");
            cboTimeSlot.Items.Add("02:00 PM");
            cboTimeSlot.Items.Add("02:30 PM");
            cboTimeSlot.Items.Add("03:00 PM");
            cboTimeSlot.Items.Add("03:30 PM");
            cboTimeSlot.Items.Add("04:00 PM");
            cboTimeSlot.Items.Add("04:30 PM");
            cboTimeSlot.Items.Add("05:00 PM");
            cboTimeSlot.Items.Add("05:30 PM");
            cboTimeSlot.Items.Add("06:00 PM");
            cboTimeSlot.Items.Add("06:30 PM");
            cboTimeSlot.Items.Add("07:00 PM");
            cboTimeSlot.Items.Add("07:30 PM");
            cboTimeSlot.Items.Add("08:00 PM");
            cboTimeSlot.SelectedIndex = -1;

            // Enable AutoComplete for time slots
            cboTimeSlot.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboTimeSlot.AutoCompleteSource = AutoCompleteSource.ListItems;
        }

        private void PopulateAppointmentStatus()
        {
            cboAppointmentStatus.Items.Clear();
            cboAppointmentStatus.Items.Add("Scheduled");
            cboAppointmentStatus.Items.Add("Confirmed");
            cboAppointmentStatus.Items.Add("Completed");
            cboAppointmentStatus.Items.Add("Cancelled");
            cboAppointmentStatus.Items.Add("No-Show");
            cboAppointmentStatus.SelectedIndex = 0;

            // Enable AutoComplete for status
            cboAppointmentStatus.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboAppointmentStatus.AutoCompleteSource = AutoCompleteSource.ListItems;
        }

        private void LoadAllAppointments()
        {
            try
            {
                string query = @"SELECT 
                            a.appointment_id AS 'Appointment ID',
                            p.name AS 'Patient Name',
                            d.name AS 'Doctor Name',
                            a.appointment_date AS 'Date',
                            a.time_slot AS 'Time',
                            a.purpose AS 'Purpose',
                            a.status AS 'Status'
                        FROM Appointments a
                        JOIN Patients p ON a.patient_id = p.patient_id
                        JOIN Doctors d ON a.doctor_id = d.doctor_id
                        ORDER BY a.appointment_date DESC, a.time_slot ASC";

                DataTable dt = DatabaseHelper.GetData(query);
                dgvAppointments.DataSource = dt;

                if (dgvAppointments.Columns.Count > 0)
                {
                    dgvAppointments.Columns["Date"].DefaultCellStyle.Format = "yyyy-MM-dd";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading appointments: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnBookAppointment_Click(object sender, EventArgs e)
        {
            try
            {
                // Validation
                if (cboAppointmentPatient.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a patient.", "Validation Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboAppointmentPatient.Focus();
                    return;
                }
                if (cboAppointmentDoctor.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a doctor.", "Validation Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboAppointmentDoctor.Focus();
                    return;
                }
                if (cboTimeSlot.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a time slot.", "Validation Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboTimeSlot.Focus();
                    return;
                }
                if (txtPurpose.Text.Trim() == "")
                {
                    MessageBox.Show("Please enter purpose of visit.", "Validation Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPurpose.Focus();
                    return;
                }

                string appointmentId = txtAppointmentID.Text.Trim();
                string patientId = cboAppointmentPatient.SelectedValue.ToString();
                string doctorId = cboAppointmentDoctor.SelectedValue.ToString();
                string doctorName = cboAppointmentDoctor.Text;
                DateTime selectedDate = dtpAppointmentDate.Value;
                string selectedDay = selectedDate.DayOfWeek.ToString();
                string timeSlot = cboTimeSlot.Text;
                string appointmentDate = selectedDate.ToString("yyyy-MM-dd");

                // Check if doctor has schedule on selected day
                string scheduleCheckQuery = @"
                    SELECT status, start_time, end_time 
                    FROM DoctorSchedules 
                    WHERE doctor_id = @doctorId 
                    AND day_of_week = @dayOfWeek";

                MySqlParameter[] scheduleParams = {
                    new MySqlParameter("@doctorId", doctorId),
                    new MySqlParameter("@dayOfWeek", selectedDay)
                };

                DataTable scheduleDt = DatabaseHelper.GetData(scheduleCheckQuery, scheduleParams);

                if (scheduleDt.Rows.Count == 0)
                {
                    MessageBox.Show($"Dr. {doctorName} has NO SCHEDULE on {selectedDay}s.\n\n" +
                                  "Please select another day or doctor.",
                                  "No Schedule Available",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Warning);
                    return;
                }

                string scheduleStatus = scheduleDt.Rows[0]["status"].ToString();
                string doctorStartTime = scheduleDt.Rows[0]["start_time"].ToString();
                string doctorEndTime = scheduleDt.Rows[0]["end_time"].ToString();

                // Validate time slot is within doctor's schedule
                try
                {
                    DateTime selectedTime = DateTime.Parse(timeSlot.Replace("AM", "").Replace("PM", "").Trim());
                    if (timeSlot.Contains("PM") && selectedTime.Hour < 12)
                    {
                        selectedTime = selectedTime.AddHours(12);
                    }
                    else if (timeSlot.Contains("AM") && selectedTime.Hour == 12)
                    {
                        selectedTime = selectedTime.AddHours(-12);
                    }

                    DateTime scheduleStart = DateTime.Parse(doctorStartTime);
                    DateTime scheduleEnd = DateTime.Parse(doctorEndTime);
                    TimeSpan selectedTimeOnly = selectedTime.TimeOfDay;
                    TimeSpan scheduleStartTime = scheduleStart.TimeOfDay;
                    TimeSpan scheduleEndTime = scheduleEnd.TimeOfDay;

                    if (selectedTimeOnly < scheduleStartTime || selectedTimeOnly >= scheduleEndTime)
                    {
                        MessageBox.Show($"TIME SLOT OUTSIDE DOCTOR'S SCHEDULE!\n\n" +
                                      $"Dr. {doctorName}'s schedule on {selectedDay}s:\n" +
                                      $"• Working Hours: {doctorStartTime} - {doctorEndTime}\n" +
                                      $"• Status: {scheduleStatus}\n\n" +
                                      $"You selected: {timeSlot}\n\n" +
                                      $"The selected time is OUTSIDE the doctor's working hours.\n\n" +
                                      "Please select a time slot within the doctor's schedule.",
                                      "Invalid Time Slot",
                                      MessageBoxButtons.OK,
                                      MessageBoxIcon.Warning);
                        cboTimeSlot.Focus();
                        return;
                    }
                }
                catch (FormatException)
                {
                    MessageBox.Show("Invalid time format. Please select a valid time slot.",
                                  "Format Error",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Error);
                    return;
                }

                // Check doctor availability status
                if (scheduleStatus == "On Leave")
                {
                    MessageBox.Show($"Dr. {doctorName} is ON LEAVE on {selectedDay}s.\n\n" +
                                  $"Status: {scheduleStatus}\n" +
                                  $"Schedule: {doctorStartTime} - {doctorEndTime}\n\n" +
                                  "Please select another day or doctor.",
                                  "Doctor Not Available",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Warning);
                    return;
                }

                if (scheduleStatus == "Busy")
                {
                    MessageBox.Show($"Dr. {doctorName} is BUSY on {selectedDay}s.\n\n" +
                                  $"Status: {scheduleStatus}\n" +
                                  $"Schedule: {doctorStartTime} - {doctorEndTime}\n\n" +
                                  "Please select another day or doctor.",
                                  "Doctor Not Available",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Warning);
                    return;
                }

                // Check for time slot conflicts with other patients
                string conflictCheckQuery = @"
                    SELECT a.appointment_id, p.name AS patient_name 
                    FROM Appointments a
                    JOIN Patients p ON a.patient_id = p.patient_id
                    WHERE a.doctor_id = @doctorId 
                    AND a.appointment_date = @date 
                    AND a.time_slot = @timeSlot 
                    AND a.status IN ('Scheduled', 'Confirmed')";

                MySqlParameter[] conflictParams = {
                    new MySqlParameter("@doctorId", doctorId),
                    new MySqlParameter("@date", appointmentDate),
                    new MySqlParameter("@timeSlot", timeSlot)
                };

                DataTable conflictDt = DatabaseHelper.GetData(conflictCheckQuery, conflictParams);

                if (conflictDt.Rows.Count > 0)
                {
                    string existingPatient = conflictDt.Rows[0]["patient_name"].ToString();
                    string existingAppointmentId = conflictDt.Rows[0]["appointment_id"].ToString();

                    MessageBox.Show($"TIME SLOT ALREADY BOOKED!\n\n" +
                                  $"Another patient already has an appointment at this time:\n\n" +
                                  $"Doctor: Dr. {doctorName}\n" +
                                  $"Date: {selectedDate.ToString("MMMM dd, yyyy (dddd)")}\n" +
                                  $"Time: {timeSlot}\n" +
                                  $"Booked by: {existingPatient}\n" +
                                  $"Appointment ID: {existingAppointmentId}\n\n" +
                                  "Please select another time slot.",
                                  "Booking Conflict",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Warning);
                    cboTimeSlot.Focus();
                    return;
                }

                // Check if patient already has appointment on same day AND same time
                string patientDoubleBookQuery = @"
                    SELECT a.appointment_id, a.time_slot, d.name AS doctor_name
                    FROM Appointments a
                    JOIN Doctors d ON a.doctor_id = d.doctor_id
                    WHERE a.patient_id = @patientId
                    AND a.appointment_date = @date
                    AND a.time_slot = @timeSlot
                    AND a.status IN ('Scheduled', 'Confirmed')";

                MySqlParameter[] patientParams = {
                    new MySqlParameter("@patientId", patientId),
                    new MySqlParameter("@date", appointmentDate),
                    new MySqlParameter("@timeSlot", timeSlot)
                };

                DataTable patientDt = DatabaseHelper.GetData(patientDoubleBookQuery, patientParams);

                if (patientDt.Rows.Count > 0)
                {
                    string existingDoctor = patientDt.Rows[0]["doctor_name"].ToString();
                    string existingApptId = patientDt.Rows[0]["appointment_id"].ToString();

                    MessageBox.Show(
                        $"PATIENT ALREADY HAS APPOINTMENT AT THIS TIME!\n\n" +
                        $"This patient already has an appointment at the same date and time:\n\n" +
                        $"Existing Appointment:\n" +
                        $"• Date: {selectedDate.ToString("MMMM dd, yyyy")}\n" +
                        $"• Time: {timeSlot}\n" +
                        $"• Doctor: Dr. {existingDoctor}\n" +
                        $"• ID: {existingApptId}\n\n" +
                        "A patient cannot have two appointments at the same time.\n" +
                        "Please select a different time slot.",
                        "Same Time Conflict",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // All validations passed - book the appointment
                bool success = DatabaseHelper.AddAppointment(
                    appointmentId,
                    patientId,
                    doctorId,
                    selectedDate,
                    timeSlot,
                    txtPurpose.Text.Trim(),
                    cboAppointmentStatus.Text);

                if (success)
                {
                    MessageBox.Show($"APPOINTMENT BOOKED SUCCESSFULLY!\n\n" +
                                  $"Appointment Details:\n" +
                                  $"━━━━━━━━━━━━━━━━━━━━━━\n" +
                                  $"Appointment ID: {appointmentId}\n" +
                                  $"Patient: {cboAppointmentPatient.Text}\n" +
                                  $"Doctor: Dr. {doctorName}\n" +
                                  $"Date: {selectedDate.ToString("MMMM dd, yyyy (dddd)")}\n" +
                                  $"Time: {timeSlot}\n" +
                                  $"Purpose: {txtPurpose.Text.Trim()}\n" +
                                  $"Status: {cboAppointmentStatus.Text}\n" +
                                  $"━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                                  $"Doctor's Schedule: {doctorStartTime} - {doctorEndTime}\n\n" +
                                  "Please arrive 15 minutes before your scheduled time.",
                                  "Booking Successful",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Information);



                    ClearForm();
                    LoadAllAppointments();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error booking appointment:\n{ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReschedule_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtAppointmentID.Text.Trim() == "")
                {
                    MessageBox.Show("Please select an appointment from the table to reschedule.",
                                  "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cboAppointmentPatient.SelectedIndex == -1 ||
                    cboAppointmentDoctor.SelectedIndex == -1 ||
                    cboTimeSlot.SelectedIndex == -1 ||
                    txtPurpose.Text.Trim() == "")
                {
                    MessageBox.Show("Please fill in all fields.", "Validation Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string appointmentId = txtAppointmentID.Text.Trim();
                string doctorId = cboAppointmentDoctor.SelectedValue.ToString();
                string doctorName = cboAppointmentDoctor.Text;
                DateTime selectedDate = dtpAppointmentDate.Value;
                string selectedDay = selectedDate.DayOfWeek.ToString();
                string timeSlot = cboTimeSlot.Text;
                string appointmentDate = selectedDate.ToString("yyyy-MM-dd");

                // Check doctor schedule
                string scheduleCheckQuery = @"
                    SELECT status FROM DoctorSchedules 
                    WHERE doctor_id = @doctorId AND day_of_week = @dayOfWeek";

                MySqlParameter[] scheduleParams = {
                    new MySqlParameter("@doctorId", doctorId),
                    new MySqlParameter("@dayOfWeek", selectedDay)
                };

                DataTable scheduleDt = DatabaseHelper.GetData(scheduleCheckQuery, scheduleParams);

                if (scheduleDt.Rows.Count == 0)
                {
                    MessageBox.Show($"Dr. {doctorName} has no schedule on {selectedDay}s.",
                                  "No Schedule", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string scheduleStatus = scheduleDt.Rows[0]["status"].ToString();
                if (scheduleStatus != "Available")
                {
                    MessageBox.Show($"Dr. {doctorName} is {scheduleStatus} on {selectedDay}s.\n\n" +
                                  "Please select another day or doctor.",
                                  "Doctor Not Available", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Check for conflicts (excluding current appointment)
                string conflictCheckQuery = @"
                    SELECT COUNT(*) as BookingCount 
                    FROM Appointments 
                    WHERE doctor_id = @doctorId 
                    AND appointment_date = @date 
                    AND time_slot = @timeSlot 
                    AND status IN ('Scheduled', 'Confirmed')
                    AND appointment_id != @appointmentId";

                MySqlParameter[] conflictParams = {
                    new MySqlParameter("@doctorId", doctorId),
                    new MySqlParameter("@date", appointmentDate),
                    new MySqlParameter("@timeSlot", timeSlot),
                    new MySqlParameter("@appointmentId", appointmentId)
                };

                DataTable conflictDt = DatabaseHelper.GetData(conflictCheckQuery, conflictParams);

                if (conflictDt.Rows.Count > 0 && Convert.ToInt32(conflictDt.Rows[0]["BookingCount"]) > 0)
                {
                    MessageBox.Show("This time slot is already booked by another patient!\n\n" +
                                  "Please select another time slot.",
                                  "Booking Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to reschedule this appointment?",
                    "Confirm Reschedule", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    if (DatabaseHelper.UpdateAppointment(
                        appointmentId,
                        cboAppointmentPatient.SelectedValue.ToString(),
                        doctorId,
                        selectedDate,
                        timeSlot,
                        txtPurpose.Text.Trim(),
                        cboAppointmentStatus.Text))
                    {
                        MessageBox.Show("Appointment rescheduled successfully!",
                                      "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                       

                        ClearForm();
                        LoadAllAppointments();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error rescheduling appointment:\n{ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelAppointment_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtAppointmentID.Text.Trim() == "")
                {
                    MessageBox.Show("Please select an appointment from the table to cancel.",
                                  "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to cancel this appointment?\n\n" +
                    "This action cannot be undone!",
                    "Confirm Cancellation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    string appointmentId = txtAppointmentID.Text.Trim();

                    if (DatabaseHelper.DeleteAppointment(appointmentId))
                    {
                        MessageBox.Show("Appointment cancelled successfully!",
                                      "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                       

                        ClearForm();
                        LoadAllAppointments();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cancelling appointment: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearchAppointment_Click(object sender, EventArgs e)
        {
            try
            {
                string keyword = txtSearchAppointments.Text.Trim();

                if (string.IsNullOrEmpty(keyword))
                {
                    LoadAllAppointments();
                    return;
                }

                DataTable dt = DatabaseHelper.SearchAppointments(keyword);
                dgvAppointments.DataSource = dt;

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("No appointments found matching your search.", "Search Result",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching appointments: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvAppointments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    DataGridViewRow row = dgvAppointments.Rows[e.RowIndex];

                    txtAppointmentID.Text = row.Cells["Appointment ID"].Value.ToString();
                    cboAppointmentPatient.SelectedValue = row.Cells["Patient ID"].Value.ToString();
                    cboAppointmentDoctor.SelectedValue = row.Cells["Doctor ID"].Value.ToString();
                    dtpAppointmentDate.Value = Convert.ToDateTime(row.Cells["Date"].Value);
                    cboTimeSlot.Text = row.Cells["Time"].Value.ToString();
                    txtPurpose.Text = row.Cells["Purpose"].Value.ToString();
                    cboAppointmentStatus.Text = row.Cells["Status"].Value.ToString();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading appointment details: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClearAppointment_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ClearForm()
        {
            txtAppointmentID.Text = DatabaseHelper.GenerateAppointmentId();
            cboAppointmentPatient.SelectedIndex = -1;
            cboAppointmentDoctor.SelectedIndex = -1;
            dtpAppointmentDate.Value = DateTime.Today;
            cboTimeSlot.SelectedIndex = -1;
            txtPurpose.Clear();
            cboAppointmentStatus.SelectedIndex = 0;
            txtSearchAppointments.Clear();
        }

        private void cboAppointmentDoctor_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cboAppointmentDoctor.SelectedIndex == -1)
                    return;

                string doctorId = cboAppointmentDoctor.SelectedValue.ToString();
                string doctorName = cboAppointmentDoctor.Text;

                string query = @"
                    SELECT day_of_week, start_time, end_time, status 
                    FROM DoctorSchedules 
                    WHERE doctor_id = @doctorId 
                    ORDER BY FIELD(day_of_week, 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday', 'Sunday')";

                MySqlParameter[] parameters = {
                    new MySqlParameter("@doctorId", doctorId)
                };

                DataTable dt = DatabaseHelper.GetData(query, parameters);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show($"⚠️ Dr. {doctorName} has no schedule set up yet.\n\n" +
                                  "Please contact the administrator to set up doctor's schedule.",
                                  "No Schedule Found",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Information);
                    return;
                }

                string availableDays = $"📅 Dr. {doctorName}'s Schedule:\n" +
                                      "━━━━━━━━━━━━━━━━━━━━━━\n\n";

                foreach (DataRow row in dt.Rows)
                {
                    string day = row["day_of_week"].ToString();
                    string start = row["start_time"].ToString();
                    string end = row["end_time"].ToString();
                    string status = row["status"].ToString();

                    string statusIcon = status == "Available" ? "✅" : "❌";

                    availableDays += $"{statusIcon} {day}: {start} - {end}\n" +
                                   $"   Status: {status}\n\n";
                }

                availableDays += "━━━━━━━━━━━━━━━━━━━━━━\n" +
                                "Please select a date when doctor is Available.";

                MessageBox.Show(availableDays, "Doctor's Schedule",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading doctor schedule:\n{ex.Message}",
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            AppointmentReportsForm Reports = new AppointmentReportsForm();
            Reports.Show();
            this.Hide();

        }

        private void dgvAppointments_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}