using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using System.Linq;
using static Voltes.DatabaseHelper;

namespace Voltes
{
    public partial class Form1 : Form
    {
        private bool isFormLoading;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                isFormLoading = true; // Set flag to indicate form is loading

                dtpDateOfBirth.MaxDate = DateTime.Today;
                dtpDateOfBirth.MinDate = new DateTime(1900, 1, 1);
                dtpDateOfVisit.MaxDate = DateTime.Today;
                dtpDateOfVisit.MinDate = new DateTime(2000, 1, 1);
                dtpAppointmentDate.MinDate = DateTime.Today;
                dtpAppointmentDate.MinDate = DateTime.Today;
                dtpAppointmentDate.MaxDate = DateTime.Today.AddMonths(3);
                SetupPrescriptionDataGrid();
                dgvPrescriptionMedicines.CellEndEdit += dgvPrescriptionMedicines_CellEndEdit;
                PopulateTimeSlots();
                cboConsultationID.SelectedIndexChanged += cboConsultationID_SelectedIndexChanged;
                PopulateStatusDropdowns();
                PopulateDaysOfWeek();

                if (DatabaseHelper.TestConnection())
                {
                    LoadPatients();
                    LoadDoctors();
                    LoadVisits();
                    LoadComboBoxes();
                    LoadAppointments();
                    LoadSchedules();
                    LoadWeeklyScheduleView();
                    LoadAppointments();
                    LoadAppointmentComboBoxes();
                    LoadSchedules();
                    LoadWeeklyScheduleView();
                    LoadScheduleComboBoxes();
                    LoadInventoryGrid(); // ADDED THIS LINE
                    LoadPrescriptionIdsForPrint();
                }
                isFormLoading = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // ==================== HELPER METHODS ====================

        private void PopulateTimeSlots()
        {
            cboTimeSlot.Items.Clear();
            for (int hour = 8; hour <= 17; hour++)
            {
                cboTimeSlot.Items.Add($"{hour:00}:00-{hour + 1:00}:00");
            }
            cboTimeSlot.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboTimeSlot.AutoCompleteSource = AutoCompleteSource.ListItems;
        }

        private void PopulateStatusDropdowns()
        {

            cboAppointmentStatus.Items.Clear();
            cboAppointmentStatus.Items.AddRange(new string[] { "Scheduled", "Completed", "Cancelled", "No-Show" });
            cboAppointmentStatus.SelectedIndex = 0;


            cboScheduleStatus.Items.Clear();
            cboScheduleStatus.Items.AddRange(new string[] { "Available", "Unavailable" });
            cboScheduleStatus.SelectedIndex = 0;
            cboTimeSlot.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboTimeSlot.AutoCompleteSource = AutoCompleteSource.ListItems;
        }

        private void PopulateDaysOfWeek()
        {
            cboDayOfWeek.Items.Clear();
            cboDayOfWeek.Items.AddRange(new string[] {
                "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"
            });
            cboTimeSlot.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboTimeSlot.AutoCompleteSource = AutoCompleteSource.ListItems;
        }
        private string NormalizeTimeFormat(string time)
        {
            time = time.Trim();


            if (time.ToUpper().EndsWith("AM") || time.ToUpper().EndsWith("PM"))
            {
                string timePart = time.Substring(0, time.Length - 2).Trim();
                string ampm = time.Substring(time.Length - 2).ToUpper();
                return timePart + " " + ampm;
            }

            return time;
        }


        private bool IsEndTimeAfterStartTime(string startTime, string endTime)
        {
            try
            {
                DateTime start = DateTime.Parse(startTime);
                DateTime end = DateTime.Parse(endTime);

                return end > start;
            }
            catch
            {
                return false;
            }
        }

        // ==================== PATIENTS SECTION ====================

        private void LoadPatients()
        {
            try
            {
                string query = "SELECT patient_id AS 'Patient ID', name AS 'Name', date_of_birth AS 'Date of Birth', contact_number AS 'Contact Number' FROM Patients";
                DataTable dt = DatabaseHelper.GetData(query);
                dgvPatients.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnAddPatient_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtPatientName.Text.Trim() == "")
                {
                    MessageBox.Show("Please enter patient name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (txtContactNumber.Text.Trim() == "")
                {
                    MessageBox.Show("Please enter contact number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!txtContactNumber.Text.All(char.IsDigit))
                {
                    MessageBox.Show("Contact number must contain numbers only.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (txtContactNumber.Text.Length != 11)
                {
                    MessageBox.Show("Contact number must be exactly 11 digits.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string id = DatabaseHelper.GeneratePatientId();
                txtPatientID.Text = id;

                if (DatabaseHelper.AddPatient(id, txtPatientName.Text.Trim(), dtpDateOfBirth.Value, txtContactNumber.Text))
                {
                    Patient newPatient = new Patient(id, txtPatientName.Text.Trim(), dtpDateOfBirth.Value, txtContactNumber.Text);
                    MessageBox.Show("Patient added successfully!\n\n" + newPatient.DisplayInfo(),
                                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ClearFields();
                    LoadPatients();
                    LoadComboBoxes();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnUpdatePatient_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtPatientID.Text == "")
                {
                    MessageBox.Show("Please select a patient from the table.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (txtPatientName.Text.Trim() == "")
                {
                    MessageBox.Show("Please enter patient name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (txtContactNumber.Text.Trim() == "")
                {
                    MessageBox.Show("Please enter contact number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!txtContactNumber.Text.All(char.IsDigit))
                {
                    MessageBox.Show("Contact number must contain numbers only.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (txtContactNumber.Text.Length != 11)
                {
                    MessageBox.Show("Contact number must be exactly 11 digits.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show("Update this patient?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    if (DatabaseHelper.UpdatePatient(txtPatientID.Text, txtPatientName.Text.Trim(),
                                                     dtpDateOfBirth.Value, txtContactNumber.Text))
                    {
                        MessageBox.Show("Patient updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearFields();
                        LoadPatients();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnDeletePatient_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtPatientID.Text == "")
                {
                    MessageBox.Show("Please select a patient from the table.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show("Delete this patient? This will also delete all related visits and appointments!\n\nThis cannot be undone!",
                                                      "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    if (DatabaseHelper.DeletePatient(txtPatientID.Text))
                    {
                        MessageBox.Show("Patient deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearFields();
                        LoadPatients();
                        LoadVisits();
                        LoadAppointments();
                        LoadComboBoxes();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnSearchPatient_Click(object sender, EventArgs e)
        {
            try
            {
                string search = txtSearchPatient.Text.Trim();

                if (search == "")
                {
                    LoadPatients();
                    return;
                }

                DataTable dt = DatabaseHelper.SearchPatients(search);
                dgvPatients.DataSource = dt;

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("No patients found.", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnClearPatient_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtPatientID.Text = "";
            txtPatientName.Text = "";
            txtContactNumber.Text = "";
            txtSearchPatient.Text = "";
        }

        private void dgvPatients_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = dgvPatients.Rows[e.RowIndex];

                    txtPatientID.Text = row.Cells["Patient ID"].Value.ToString();
                    txtPatientName.Text = row.Cells["Name"].Value.ToString();
                    txtContactNumber.Text = row.Cells["Contact Number"].Value.ToString();
                    dtpDateOfBirth.Value = Convert.ToDateTime(row.Cells["Date of Birth"].Value);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // ==================== DOCTORS SECTION ====================

        private void LoadDoctors()
        {
            try
            {
                string query = "SELECT doctor_id AS 'Doctor ID', name AS 'Name', specialty AS 'Specialty' FROM Doctors ORDER BY doctor_id";
                DataTable dt = DatabaseHelper.GetData(query);
                dgvDoctors.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading doctors: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddDoctor_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtDoctorName.Text.Trim() == "")
                {
                    MessageBox.Show("Please enter doctor name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (txtSpecialization.Text.Trim() == "")
                {
                    MessageBox.Show("Please enter specialty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string id = DatabaseHelper.GenerateDoctorId();
                txtDoctorID.Text = id;

                if (DatabaseHelper.AddDoctor(id, txtDoctorName.Text.Trim(), txtSpecialization.Text.Trim()))
                {
                    Doctor newDoctor = new Doctor(id, txtDoctorName.Text.Trim(), txtSpecialization.Text.Trim());
                    MessageBox.Show("Doctor added successfully!\n\n" + newDoctor.DisplayInfo(),
                                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ClearDoctorFields();
                    LoadDoctors();
                    LoadComboBoxes();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnUpdateDoctor_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtDoctorID.Text == "")
                {
                    MessageBox.Show("Please select a doctor from the table.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (txtDoctorName.Text.Trim() == "")
                {
                    MessageBox.Show("Please enter doctor name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (txtSpecialization.Text.Trim() == "")
                {
                    MessageBox.Show("Please enter specialty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show("Update this doctor?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    if (DatabaseHelper.UpdateDoctor(txtDoctorID.Text, txtDoctorName.Text.Trim(), txtSpecialization.Text.Trim()))
                    {
                        MessageBox.Show("Doctor updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearDoctorFields();
                        LoadDoctors();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnDeleteDoctor_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtDoctorID.Text == "")
                {
                    MessageBox.Show("Please select a doctor from the table.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show("Delete this doctor? This will also delete all related visits, appointments, and schedules!\n\nThis cannot be undone!",
                                                      "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    if (DatabaseHelper.DeleteDoctor(txtDoctorID.Text))
                    {
                        MessageBox.Show("Doctor deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearDoctorFields();
                        LoadDoctors();
                        LoadVisits();
                        LoadAppointments();
                        LoadSchedules();
                        LoadComboBoxes();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnSearchDoctor_Click(object sender, EventArgs e)
        {
            try
            {
                string search = txtSearchDoctor.Text.Trim();

                if (search == "")
                {
                    LoadDoctors();
                    return;
                }

                DataTable dt = DatabaseHelper.SearchDoctors(search);
                dgvDoctors.DataSource = dt;

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("No doctors found.", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void dgvDoctors_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = dgvDoctors.Rows[e.RowIndex];

                    txtDoctorID.Text = row.Cells["Doctor ID"].Value.ToString();
                    txtDoctorName.Text = row.Cells["Name"].Value.ToString();
                    txtSpecialization.Text = row.Cells["Specialty"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnClearDoctor_Click(object sender, EventArgs e)
        {
            ClearDoctorFields();
        }

        private void ClearDoctorFields()
        {
            txtDoctorID.Text = "";
            txtDoctorName.Text = "";
            txtSpecialization.Text = "";
            txtSearchDoctor.Text = "";
        }

        private void tabPageDoctors_Click(object sender, EventArgs e)
        {
            LoadDoctors();
        }

        // ==================== VISITS SECTION ====================

        private void LoadComboBoxes()
        {
            try
            {
                cboPatientID.SelectedIndexChanged -= cboPatientID_SelectedIndexChanged;
                cboDoctorID.SelectedIndexChanged -= cboDoctorID_SelectedIndexChanged;
                cboPatientID.TextChanged -= cboPatientID_TextChanged;
                cboDoctorID.TextChanged -= cboDoctorID_TextChanged;

                // Load patients combo box
                DataTable dtPatients = DatabaseHelper.GetPatientsForComboBox();
                cboPatientID.DisplayMember = "patient_id";
                cboPatientID.ValueMember = "patient_id";
                cboPatientID.DataSource = dtPatients;
                cboPatientID.SelectedIndex = -1;
                cboPatientID.DropDownStyle = ComboBoxStyle.DropDown;
                cboPatientID.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                cboPatientID.AutoCompleteSource = AutoCompleteSource.ListItems;

                // Load doctors combo box
                DataTable dtDoctors = DatabaseHelper.GetDoctorsForComboBox();
                cboDoctorID.DisplayMember = "doctor_id";
                cboDoctorID.ValueMember = "doctor_id";
                cboDoctorID.DataSource = dtDoctors;
                cboDoctorID.SelectedIndex = -1;
                cboDoctorID.DropDownStyle = ComboBoxStyle.DropDown;
                cboDoctorID.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                cboDoctorID.AutoCompleteSource = AutoCompleteSource.ListItems;

                // Load prescription doctors combo box - CHANGED FROM txtPresDoctorName TO cmbDoctorsPrescription
                DataTable dtPrescriptionDoctors = DatabaseHelper.GetDoctorsForComboBox();
                cmbDoctorsPrescription.DisplayMember = "name";
                cmbDoctorsPrescription.ValueMember = "doctor_id";
                cmbDoctorsPrescription.DataSource = dtPrescriptionDoctors;
                cmbDoctorsPrescription.SelectedIndex = -1;
                cmbDoctorsPrescription.DropDownStyle = ComboBoxStyle.DropDown;
                cmbDoctorsPrescription.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                cmbDoctorsPrescription.AutoCompleteSource = AutoCompleteSource.ListItems;

                // Load appointment patient combo box
                DataTable dtPatientsAppt = DatabaseHelper.GetPatientsForComboBox();
                cboAppointmentPatient.DisplayMember = "name";
                cboAppointmentPatient.ValueMember = "patient_id";
                cboAppointmentPatient.DataSource = dtPatientsAppt;
                cboAppointmentPatient.SelectedIndex = -1;
                cboAppointmentPatient.DropDownStyle = ComboBoxStyle.DropDown;
                cboAppointmentPatient.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                cboAppointmentPatient.AutoCompleteSource = AutoCompleteSource.ListItems;

                // Load appointment doctor combo box
                DataTable dtDoctorsAppt = DatabaseHelper.GetDoctorsForComboBox();
                cboAppointmentDoctor.DisplayMember = "name";
                cboAppointmentDoctor.ValueMember = "doctor_id";
                cboAppointmentDoctor.DataSource = dtDoctorsAppt;
                cboAppointmentDoctor.SelectedIndex = -1;
                cboAppointmentDoctor.DropDownStyle = ComboBoxStyle.DropDown;
                cboAppointmentDoctor.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                cboAppointmentDoctor.AutoCompleteSource = AutoCompleteSource.ListItems;

                // Load schedule doctor combo box
                DataTable dtDoctorsSched = DatabaseHelper.GetDoctorsForComboBox();
                cboScheduleDoctor.DisplayMember = "name";
                cboScheduleDoctor.ValueMember = "doctor_id";
                cboScheduleDoctor.DataSource = dtDoctorsSched;
                cboScheduleDoctor.SelectedIndex = -1;
                cboScheduleDoctor.DropDownStyle = ComboBoxStyle.DropDown;
                cboScheduleDoctor.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                cboScheduleDoctor.AutoCompleteSource = AutoCompleteSource.ListItems;

                cboPatientID.SelectedIndexChanged += cboPatientID_SelectedIndexChanged;
                cboDoctorID.SelectedIndexChanged += cboDoctorID_SelectedIndexChanged;
                cboPatientID.TextChanged += cboPatientID_TextChanged;
                cboDoctorID.TextChanged += cboDoctorID_TextChanged;

                // Load consultation combo box - JUST VISIT IDs
                DataTable dtConsultations = DatabaseHelper.GetVisitIdsForComboBox();
                cboConsultationID.DisplayMember = "visit_id";
                cboConsultationID.ValueMember = "visit_id";
                cboConsultationID.DataSource = dtConsultations;
                cboConsultationID.SelectedIndex = -1;
                cboConsultationID.DropDownStyle = ComboBoxStyle.DropDown;
                cboConsultationID.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                cboConsultationID.AutoCompleteSource = AutoCompleteSource.ListItems;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading dropdowns: " + ex.Message);
            }
        }
        private void cboPatientID_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string typedText = cboPatientID.Text.Trim();

                if (typedText != "")
                {
                    string name = DatabaseHelper.GetPatientName(typedText);

                    if (name != "")
                    {
                        txtNameP.Text = name;
                    }
                    else
                    {
                        txtNameP.Text = "";
                    }
                }
                else
                {
                    txtNameP.Text = "";
                }
            }
            catch (Exception ex)
            {

                txtNameP.Text = "";
            }
        }

        private void cboDoctorID_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string typedText = cboDoctorID.Text.Trim();

                if (typedText != "")
                {

                    string name = DatabaseHelper.GetDoctorName(typedText);

                    if (name != "")
                    {
                        txtNameD.Text = name;
                    }
                    else
                    {
                        txtNameD.Text = "";
                    }
                }
                else
                {
                    txtNameD.Text = "";
                }
            }
            catch (Exception ex)
            {

                txtNameD.Text = "";
            }
        }

        private void LoadVisits()
        {
            try
            {
                string query = "SELECT visit_id AS 'Visit ID', " +
                              "patient_id AS 'Patient ID', " +
                              "doctor_id AS 'Doctor ID', " +
                              "date_of_visit AS 'Date of Visit', " +
                              "diagnosis AS 'Diagnosis', " +
                              "treatment AS 'Treatment' " +
                              "FROM Visits ORDER BY date_of_visit DESC";

                DataTable dt = DatabaseHelper.GetData(query);
                dgvVisits.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnAddVisit_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboPatientID.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a patient.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cboDoctorID.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a doctor.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (txtDiagnosis.Text.Trim() == "")
                {
                    MessageBox.Show("Please enter diagnosis.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (txtTreatment.Text.Trim() == "")
                {
                    MessageBox.Show("Please enter treatment.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string id = DatabaseHelper.GenerateVisitId();
                txtVisitID.Text = id;
                string patientId = cboPatientID.SelectedValue.ToString();
                string doctorId = cboDoctorID.SelectedValue.ToString();

                if (DatabaseHelper.AddVisit(id, patientId, doctorId, dtpDateOfVisit.Value,
                                           txtDiagnosis.Text.Trim(), txtTreatment.Text.Trim()))
                {
                    Visit newVisit = new Visit(id, patientId, doctorId, dtpDateOfVisit.Value,
                                              txtDiagnosis.Text.Trim(), txtTreatment.Text.Trim());
                    MessageBox.Show("Visit added successfully!\n\n" + newVisit.DisplayInfo(),
                                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ClearVisitFields();
                    LoadVisits();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnUpdateVisit_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtVisitID.Text == "")
                {
                    MessageBox.Show("Please select a visit from the table.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cboPatientID.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a patient.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cboDoctorID.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a doctor.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (txtDiagnosis.Text.Trim() == "")
                {
                    MessageBox.Show("Please enter diagnosis.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (txtTreatment.Text.Trim() == "")
                {
                    MessageBox.Show("Please enter treatment.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show("Update this visit?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    if (DatabaseHelper.UpdateVisit(txtVisitID.Text, cboPatientID.SelectedValue.ToString(),
                                                   cboDoctorID.SelectedValue.ToString(), dtpDateOfVisit.Value,
                                                   txtDiagnosis.Text.Trim(), txtTreatment.Text.Trim()))
                    {
                        MessageBox.Show("Visit updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearVisitFields();
                        LoadVisits();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnDeleteVisit_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtVisitID.Text == "")
                {
                    MessageBox.Show("Please select a visit from the table.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show("Delete this visit? This cannot be undone!",
                                                      "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    if (DatabaseHelper.DeleteVisit(txtVisitID.Text))
                    {
                        MessageBox.Show("Visit deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearVisitFields();
                        LoadVisits();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        private void btnSearchVisit_Click(object sender, EventArgs e)
        {
            try
            {
                string search = txtSearchVisit.Text.Trim();

                if (search == "")
                {
                    LoadVisits();
                    return;
                }

                string query = "SELECT visit_id AS 'Visit ID', " +
                              "patient_id AS 'Patient ID', " +
                              "doctor_id AS 'Doctor ID', " +
                              "date_of_visit AS 'Date of Visit', " +
                              "diagnosis AS 'Diagnosis', " +
                              "treatment AS 'Treatment' " +
                              "FROM Visits " +
                              "WHERE visit_id LIKE @keyword " +
                              "OR patient_id LIKE @keyword " +
                              "OR doctor_id LIKE @keyword";

                MySqlParameter[] parameters = {
                    new MySqlParameter("@keyword", "%" + search + "%")
                };

                DataTable dt = DatabaseHelper.GetData(query, parameters);
                dgvVisits.DataSource = dt;

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("No visits found.", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnClearVisit_Click(object sender, EventArgs e)
        {
            ClearVisitFields();
        }

        private void ClearVisitFields()
        {
            txtVisitID.Text = "";
            cboPatientID.SelectedIndex = -1;
            cboDoctorID.SelectedIndex = -1;
            txtNameP.Text = "";
            txtNameD.Text = "";
            dtpDateOfVisit.Value = DateTime.Today;
            txtDiagnosis.Text = "";
            txtTreatment.Text = "";
            txtSearchVisit.Text = "";
        }

        private void dgvVisits_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = dgvVisits.Rows[e.RowIndex];

                    txtVisitID.Text = row.Cells["Visit ID"].Value.ToString();

                    string patientId = row.Cells["Patient ID"].Value.ToString();
                    string doctorId = row.Cells["Doctor ID"].Value.ToString();

                    cboPatientID.SelectedValue = patientId;
                    cboDoctorID.SelectedValue = doctorId;

                    UpdatePatientName(patientId);
                    UpdateDoctorName(doctorId);

                    dtpDateOfVisit.Value = Convert.ToDateTime(row.Cells["Date of Visit"].Value);
                    txtDiagnosis.Text = row.Cells["Diagnosis"].Value.ToString();
                    txtTreatment.Text = row.Cells["Treatment"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        private void cboPatientID_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cboPatientID.SelectedIndex != -1)
                {
                    string patientId = cboPatientID.SelectedValue.ToString();
                    UpdatePatientName(patientId);
                }
                else
                {
                    txtNameP.Text = "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void cboDoctorID_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cboDoctorID.SelectedIndex != -1)
                {
                    string doctorId = cboDoctorID.SelectedValue.ToString();
                    UpdateDoctorName(doctorId);
                }
                else
                {
                    txtNameD.Text = "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void UpdatePatientName(string patientId)
        {
            try
            {
                string name = DatabaseHelper.GetPatientName(patientId);
                txtNameP.Text = name;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error getting patient name: " + ex.Message);
            }
        }

        private void UpdateDoctorName(string doctorId)
        {
            try
            {
                string name = DatabaseHelper.GetDoctorName(doctorId);
                txtNameD.Text = name;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error getting doctor name: " + ex.Message);
            }
        }

        private void tabPageVisits_Click(object sender, EventArgs e)
        {
            LoadVisits();
            LoadComboBoxes();
        }

        // ==================== APPOINTMENTS SECTION ====================

        private void LoadAppointments()
        {
            try
            {
                string query = "SELECT appointment_id AS 'Appointment ID', " +
                              "patient_id AS 'Patient ID', " +
                              "doctor_id AS 'Doctor ID', " +
                              "appointment_date AS 'Date', " +
                              "time_slot AS 'Time Slot', " +
                              "purpose AS 'Purpose', " +
                              "status AS 'Status' " +
                              "FROM Appointments " +
                              "WHERE appointment_date >= CURDATE() " +
                              "ORDER BY appointment_date, time_slot";

                DataTable dt = DatabaseHelper.GetData(query);
                dgvAppointments.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading appointments: " + ex.Message);
            }
        }

        private void LoadAppointmentComboBoxes()
        {
            try
            {
                DataTable dtPatients = DatabaseHelper.GetPatientsForComboBox();
                cboAppointmentPatient.DisplayMember = "name";
                cboAppointmentPatient.ValueMember = "patient_id";
                cboAppointmentPatient.DataSource = dtPatients;
                cboAppointmentPatient.SelectedIndex = -1;
                cboAppointmentPatient.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                cboAppointmentPatient.AutoCompleteSource = AutoCompleteSource.ListItems;

                DataTable dtDoctors = DatabaseHelper.GetDoctorsForComboBox();
                cboAppointmentDoctor.DisplayMember = "name";
                cboAppointmentDoctor.ValueMember = "doctor_id";
                cboAppointmentDoctor.DataSource = dtDoctors;
                cboAppointmentDoctor.SelectedIndex = -1;
                cboAppointmentDoctor.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                cboAppointmentDoctor.AutoCompleteSource = AutoCompleteSource.ListItems;

                cboAppointmentStatus.Items.Clear();
                cboAppointmentStatus.Items.Add("Scheduled");
                cboAppointmentStatus.Items.Add("Confirmed");
                cboAppointmentStatus.Items.Add("Completed");
                cboAppointmentStatus.Items.Add("Cancelled");
                cboAppointmentStatus.SelectedIndex = 0;
                cboAppointmentStatus.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                cboAppointmentStatus.AutoCompleteSource = AutoCompleteSource.ListItems;

                LoadTimeSlots();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading appointment dropdowns: " + ex.Message);
            }
        }

        private void LoadTimeSlots()
        {
            cboTimeSlot.Items.Clear();


            for (int hour = 8; hour <= 20; hour++)
            {
                for (int minute = 0; minute < 60; minute += 30)
                {
                    if (hour == 20 && minute > 0) break;

                    string ampm = hour < 12 ? "AM" : "PM";
                    int displayHour = hour > 12 ? hour - 12 : (hour == 0 ? 12 : hour);
                    string timeSlot = $"{displayHour:D2}:{minute:D2} {ampm}";
                    cboTimeSlot.Items.Add(timeSlot);
                }
            }
            cboTimeSlot.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboTimeSlot.AutoCompleteSource = AutoCompleteSource.ListItems;
        }

        private void btnBookAppointment_Click(object sender, EventArgs e)
        {
            try
            {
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

                string doctorId = cboAppointmentDoctor.SelectedValue.ToString();
                string doctorName = cboAppointmentDoctor.Text;
                DateTime selectedDate = dtpAppointmentDate.Value;
                string selectedDay = selectedDate.DayOfWeek.ToString();
                string timeSlot = cboTimeSlot.Text;
                string appointmentDate = selectedDate.ToString("yyyy-MM-dd");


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
                string patientId = cboAppointmentPatient.SelectedValue.ToString();
                string patientDoubleBookQuery = @"
            SELECT a.appointment_id, a.time_slot, d.name AS doctor_name
            FROM Appointments a
            JOIN Doctors d ON a.doctor_id = d.doctor_id
            WHERE a.patient_id = @patientId
            AND a.appointment_date = @date
            AND a.status IN ('Scheduled', 'Confirmed')";

                MySqlParameter[] patientParams = {
            new MySqlParameter("@patientId", patientId),
            new MySqlParameter("@date", appointmentDate)
        };

                DataTable patientDt = DatabaseHelper.GetData(patientDoubleBookQuery, patientParams);

                if (patientDt.Rows.Count > 0)
                {
                    string existingTime = patientDt.Rows[0]["time_slot"].ToString();
                    string existingDoctor = patientDt.Rows[0]["doctor_name"].ToString();
                    string existingApptId = patientDt.Rows[0]["appointment_id"].ToString();

                    DialogResult confirmResult = MessageBox.Show(
                        $"PATIENT ALREADY HAS APPOINTMENT!\n\n" +
                        $"This patient already has an appointment on this date:\n\n" +
                        $"Existing Appointment:\n" +
                        $"• Date: {selectedDate.ToString("MMMM dd, yyyy")}\n" +
                        $"• Time: {existingTime}\n" +
                        $"• Doctor: Dr. {existingDoctor}\n" +
                        $"• ID: {existingApptId}\n\n" +
                        $"Do you still want to book another appointment on the same day?",
                        "Patient Double Booking Warning",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (confirmResult == DialogResult.No)
                    {
                        return;
                    }
                }
                string id = DatabaseHelper.GenerateAppointmentId();
                txtAppointmentID.Text = id;

                if (DatabaseHelper.AddAppointment(
                    id,
                    patientId,
                    doctorId,
                    selectedDate,
                    timeSlot,
                    txtPurpose.Text.Trim(),
                    cboAppointmentStatus.Text))
                {
                    MessageBox.Show($"APPOINTMENT BOOKED SUCCESSFULLY!\n\n" +
                                  $"Appointment Details:\n" +
                                  $"━━━━━━━━━━━━━━━━━━━━━━\n" +
                                  $"Appointment ID: {id}\n" +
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

                    ClearAppointmentFields();
                    LoadAppointments();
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
                        ClearAppointmentFields();
                        LoadAppointments();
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
                    if (DatabaseHelper.DeleteAppointment(txtAppointmentID.Text))
                    {
                        MessageBox.Show("Appointment cancelled successfully!",
                                      "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearAppointmentFields();
                        LoadAppointments();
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
                string search = txtSearchAppointments.Text.Trim();

                if (search == "")
                {
                    LoadAppointments();
                    return;
                }

                DataTable dt = DatabaseHelper.SearchAppointments(search);
                dgvAppointments.DataSource = dt;

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("No appointments found matching your search.",
                                  "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching appointments: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearAppointment_Click(object sender, EventArgs e)
        {
            ClearAppointmentFields();
        }

        private void ClearAppointmentFields()
        {
            txtAppointmentID.Clear();
            cboAppointmentPatient.SelectedIndex = -1;
            cboAppointmentDoctor.SelectedIndex = -1;
            dtpAppointmentDate.Value = DateTime.Today;
            cboTimeSlot.SelectedIndex = -1;
            txtPurpose.Clear();
            cboAppointmentStatus.SelectedIndex = 0;
            txtSearchAppointments.Clear();
        }

        private void dgvAppointments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = dgvAppointments.Rows[e.RowIndex];

                    txtAppointmentID.Text = row.Cells["Appointment ID"].Value.ToString();
                    cboAppointmentPatient.SelectedValue = row.Cells["Patient ID"].Value.ToString();
                    cboAppointmentDoctor.SelectedValue = row.Cells["Doctor ID"].Value.ToString();
                    dtpAppointmentDate.Value = Convert.ToDateTime(row.Cells["Date"].Value);
                    cboTimeSlot.Text = row.Cells["Time Slot"].Value.ToString();
                    txtPurpose.Text = row.Cells["Purpose"].Value.ToString();
                    cboAppointmentStatus.Text = row.Cells["Status"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading appointment details: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== DOCTOR SCHEDULES SECTION ====================

        private void LoadSchedules()
        {
            try
            {
                string query = "SELECT schedule_id AS 'Schedule ID', " +
                              "doctor_id AS 'Doctor ID', " +
                              "day_of_week AS 'Day', " +
                              "start_time AS 'Start Time', " +
                              "end_time AS 'End Time', " +
                              "status AS 'Status' " +
                              "FROM DoctorSchedules " +
                              "ORDER BY FIELD(day_of_week, 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday', 'Sunday'), start_time";

                DataTable dt = DatabaseHelper.GetData(query);
                dgvSchedules.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading schedules: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadWeeklyScheduleView()
        {
            try
            {
                string query = @"SELECT 
                            d.name AS 'Doctor', 
                            ds.day_of_week AS 'Day', 
                            ds.start_time AS 'Start Time', 
                            ds.end_time AS 'End Time', 
                            ds.status AS 'Status',
                            d.specialty AS 'Specialty'
                        FROM DoctorSchedules ds 
                        JOIN Doctors d ON ds.doctor_id = d.doctor_id 
                        ORDER BY 
                            d.name, 
                            FIELD(ds.day_of_week, 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday', 'Sunday'),
                            ds.start_time";

                DataTable dt = DatabaseHelper.GetData(query);
                dgvWeeklyView.DataSource = dt;

                if (dgvWeeklyView.Rows.Count > 0)
                {
                    foreach (DataGridViewRow row in dgvWeeklyView.Rows)
                    {
                        if (row.Cells["Status"].Value != null)
                        {
                            string status = row.Cells["Status"].Value.ToString();

                            switch (status)
                            {
                                case "Available":
                                    row.DefaultCellStyle.BackColor = Color.LightGreen;
                                    break;
                                case "On Leave":
                                    row.DefaultCellStyle.BackColor = Color.LightCoral;
                                    break;
                                case "Busy":
                                    row.DefaultCellStyle.BackColor = Color.LightYellow;
                                    break;
                                default:
                                    row.DefaultCellStyle.BackColor = Color.White;
                                    break;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading weekly view: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadScheduleComboBoxes()
        {
            try
            {
                DataTable dtDoctors = DatabaseHelper.GetDoctorsForComboBox();
                cboScheduleDoctor.DisplayMember = "name";
                cboScheduleDoctor.ValueMember = "doctor_id";
                cboScheduleDoctor.DataSource = dtDoctors;
                cboScheduleDoctor.SelectedIndex = -1;


                cboScheduleDoctor.DropDownStyle = ComboBoxStyle.DropDown;
                cboScheduleDoctor.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                cboScheduleDoctor.AutoCompleteSource = AutoCompleteSource.ListItems;


                cboDayOfWeek.Items.Clear();
                cboDayOfWeek.Items.AddRange(new string[] {
            "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"
        });

                cboScheduleStatus.Items.Clear();
                cboScheduleStatus.Items.AddRange(new string[] {
            "Available", "On Leave", "Busy"
        });
                cboScheduleStatus.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading schedule dropdowns: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddSchedule_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboScheduleDoctor.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a doctor.", "Validation Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboScheduleDoctor.Focus();
                    return;
                }
                if (cboDayOfWeek.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a day of week.", "Validation Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboDayOfWeek.Focus();
                    return;
                }


                string doctorId = cboScheduleDoctor.SelectedValue.ToString();
                string doctorName = cboScheduleDoctor.Text;
                string selectedDay = cboDayOfWeek.Text;

                string checkExistingQuery = @"
            SELECT schedule_id, start_time, end_time, status 
            FROM DoctorSchedules 
            WHERE doctor_id = @doctorId 
            AND day_of_week = @dayOfWeek";

                MySqlParameter[] checkParams = {
            new MySqlParameter("@doctorId", doctorId),
            new MySqlParameter("@dayOfWeek", selectedDay)
        };

                DataTable existingDt = DatabaseHelper.GetData(checkExistingQuery, checkParams);

                if (existingDt.Rows.Count > 0)
                {
                    string existingScheduleId = existingDt.Rows[0]["schedule_id"].ToString();
                    string existingStartTime = existingDt.Rows[0]["start_time"].ToString();
                    string existingEndTime = existingDt.Rows[0]["end_time"].ToString();
                    string existingStatus = existingDt.Rows[0]["status"].ToString();

                    MessageBox.Show($"SCHEDULE ALREADY EXISTS!\n\n" +
                                  $"Dr. {doctorName} already has a schedule on {selectedDay}s:\n\n" +
                                  $"Existing Schedule:\n" +
                                  $"• Schedule ID: {existingScheduleId}\n" +
                                  $"• Time: {existingStartTime} - {existingEndTime}\n" +
                                  $"• Status: {existingStatus}\n\n" +
                                  $"A doctor can only have ONE schedule per day.\n\n" +
                                  $"Please:\n" +
                                  $"• Select a different day, OR\n" +
                                  $"• Update the existing schedule instead of adding new one",
                                  "Duplicate Schedule",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Warning);
                    cboDayOfWeek.Focus();
                    return;
                }

                if (txtStartTime.Text.Trim() == "" || txtEndTime.Text.Trim() == "")
                {
                    MessageBox.Show("Please enter start and end times.\n\nFormat: HH:MM AM/PM\nExample: 08:00 AM or 05:00 PM",
                                  "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtStartTime.Focus();
                    return;
                }

                string startTime = txtStartTime.Text.Trim();
                string endTime = txtEndTime.Text.Trim();


                string timePattern = @"^(0?[1-9]|1[0-2]):[0-5][0-9]\s?(AM|PM|am|pm)$";

                if (!System.Text.RegularExpressions.Regex.IsMatch(startTime, timePattern))
                {
                    MessageBox.Show("Incorrect Start Time format!\n\n" +
                                  "Required format: HH:MM AM/PM\n\n" +
                                  "Examples:\n" +
                                  "• 08:00 AM\n" +
                                  "• 09:30 AM\n" +
                                  "• 02:00 PM\n" +
                                  "• 05:30 PM\n\n" +
                                  "You entered: " + startTime,
                                  "Invalid Format",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Error);
                    txtStartTime.Focus();
                    txtStartTime.SelectAll();
                    return;
                }

                if (!System.Text.RegularExpressions.Regex.IsMatch(endTime, timePattern))
                {
                    MessageBox.Show("Incorrect End Time format!\n\n" +
                                  "Required format: HH:MM AM/PM\n\n" +
                                  "Examples:\n" +
                                  "• 08:00 AM\n" +
                                  "• 09:30 AM\n" +
                                  "• 02:00 PM\n" +
                                  "• 05:30 PM\n\n" +
                                  "You entered: " + endTime,
                                  "Invalid Format",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Error);
                    txtEndTime.Focus();
                    txtEndTime.SelectAll();
                    return;
                }


                startTime = NormalizeTimeFormat(startTime);
                endTime = NormalizeTimeFormat(endTime);


                if (!IsEndTimeAfterStartTime(startTime, endTime))
                {
                    MessageBox.Show(" End time must be after start time!\n\n" +
                                  $"Start: {startTime}\n" +
                                  $"End: {endTime}",
                                  "Invalid Time Range",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Warning);
                    txtEndTime.Focus();
                    return;
                }


                string id = DatabaseHelper.GenerateScheduleId();
                txtScheduleID.Text = id;

                if (DatabaseHelper.AddSchedule(
                    id,
                    doctorId,
                    selectedDay,
                    startTime,
                    endTime,
                    cboScheduleStatus.Text))
                {
                    MessageBox.Show("Schedule added successfully!\n\n" +
                                  $"Doctor: {doctorName}\n" +
                                  $"Day: {selectedDay}\n" +
                                  $"Time: {startTime} - {endTime}\n" +
                                  $"Status: {cboScheduleStatus.Text}",
                                  "Success",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Information);

                    ClearScheduleFields();
                    LoadSchedules();
                    LoadWeeklyScheduleView();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding schedule: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateSchedule_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtScheduleID.Text.Trim() == "")
                {
                    MessageBox.Show("Please select a schedule from the table to update.",
                                  "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cboScheduleDoctor.SelectedIndex == -1 || cboDayOfWeek.SelectedIndex == -1 ||
                    txtStartTime.Text.Trim() == "" || txtEndTime.Text.Trim() == "")
                {
                    MessageBox.Show("Please fill in all fields.", "Validation Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }


                string startTime = txtStartTime.Text.Trim();
                string endTime = txtEndTime.Text.Trim();
                string timePattern = @"^(0?[1-9]|1[0-2]):[0-5][0-9]\s?(AM|PM|am|pm)$";

                if (!System.Text.RegularExpressions.Regex.IsMatch(startTime, timePattern))
                {
                    MessageBox.Show("Incorrect Start Time format!\n\nRequired: HH:MM AM/PM",
                                  "Invalid Format", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtStartTime.Focus();
                    return;
                }

                if (!System.Text.RegularExpressions.Regex.IsMatch(endTime, timePattern))
                {
                    MessageBox.Show("Incorrect End Time format!\n\nRequired: HH:MM AM/PM",
                                  "Invalid Format", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtEndTime.Focus();
                    return;
                }

                startTime = NormalizeTimeFormat(startTime);
                endTime = NormalizeTimeFormat(endTime);

                if (!IsEndTimeAfterStartTime(startTime, endTime))
                {
                    MessageBox.Show("End time must be after start time!",
                                  "Invalid Time Range", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to update this schedule?",
                    "Confirm Update",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    if (DatabaseHelper.UpdateSchedule(
                        txtScheduleID.Text,
                        cboScheduleDoctor.SelectedValue.ToString(),
                        cboDayOfWeek.Text,
                        startTime,
                        endTime,
                        cboScheduleStatus.Text))
                    {
                        MessageBox.Show("Schedule updated successfully!", "Success",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearScheduleFields();
                        LoadSchedules();
                        LoadWeeklyScheduleView();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating schedule: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteSchedule_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtScheduleID.Text.Trim() == "")
                {
                    MessageBox.Show("Please select a schedule from the table to delete.",
                                  "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this schedule?\n\nThis action cannot be undone!",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    if (DatabaseHelper.DeleteSchedule(txtScheduleID.Text))
                    {
                        MessageBox.Show("Schedule deleted successfully!", "Success",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearScheduleFields();
                        LoadSchedules();
                        LoadWeeklyScheduleView();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting schedule: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearchSchedule_Click(object sender, EventArgs e)
        {
            try
            {
                string search = txtSearchSchedule.Text.Trim();

                if (search == "")
                {
                    LoadSchedules();
                    return;
                }

                DataTable dt = DatabaseHelper.SearchSchedules(search);
                dgvSchedules.DataSource = dt;

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("No schedules found matching your search.",
                                  "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching schedules: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearSchedule_Click(object sender, EventArgs e)
        {
            ClearScheduleFields();
        }

        private void ClearScheduleFields()
        {
            txtScheduleID.Clear();
            cboScheduleDoctor.SelectedIndex = -1;
            cboDayOfWeek.SelectedIndex = -1;
            txtStartTime.Clear();
            txtEndTime.Clear();
            cboScheduleStatus.SelectedIndex = 0;
            txtSearchSchedule.Clear();
        }
        private void LoadAppointmentsss()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection("Server=localhost;Database=hospital_records_db;Uid=root;Pwd=;"))
                {
                    conn.Open();
                    string query = @"SELECT 
                                a.appointment_id AS 'Appointment ID',
                                p.patient_id AS 'Patient ID',
                                p.name AS 'Patient Name',
                                d.doctor_id AS 'Doctor ID',
                                d.name AS 'Doctor Name',
                                a.date AS 'Date',
                                a.time_slot AS 'Time Slot',
                                a.purpose AS 'Purpose',
                                a.status AS 'Status'
                             FROM appointments a
                             JOIN patients p ON a.patient_id = p.patient_id
                             JOIN doctors d ON a.doctor_id = d.doctor_id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvAppointments.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading appointments: " + ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvSchedules_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = dgvSchedules.Rows[e.RowIndex];


                    txtScheduleID.Text = row.Cells["Schedule ID"].Value.ToString();

                    string doctorId = row.Cells["Doctor ID"].Value.ToString();
                    cboScheduleDoctor.SelectedValue = doctorId;

                    string day = row.Cells["Day"].Value.ToString();
                    cboDayOfWeek.Text = day;


                    string startTime = row.Cells["Start Time"].Value.ToString();
                    txtStartTime.Text = startTime;


                    string endTime = row.Cells["End Time"].Value.ToString();
                    txtEndTime.Text = endTime;


                    string status = row.Cells["Status"].Value.ToString();
                    cboScheduleStatus.Text = status;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading schedule details: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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

                    string statusIcon = status == "Available" ? "" : "";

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



        private void label2_Click(object sender, EventArgs e) { }
        private void label11_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void label17_Click(object sender, EventArgs e) { }
        private void label18_Click(object sender, EventArgs e) { }
        private void txtNameD_TextChanged(object sender, EventArgs e) { }
        private void groupBox4_Enter(object sender, EventArgs e) { }
        private void label10_Click(object sender, EventArgs e) { }
        private void dgvVisits_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void cboTimeSlot_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            AppointmentReportsForm Reports = new AppointmentReportsForm();
            Reports.Show();
            this.Hide();
        }
        private void SetupPrescriptionDataGrid()
        {
            dgvPrescriptionMedicines.Columns.Clear();

            dgvPrescriptionMedicines.Columns.Add("MedicineName", "Medicine Name");
            dgvPrescriptionMedicines.Columns.Add("Dosage", "Dosage");
            dgvPrescriptionMedicines.Columns.Add("Frequency", "Frequency (per day)");
            dgvPrescriptionMedicines.Columns.Add("Duration", "Duration (days)");
            dgvPrescriptionMedicines.Columns.Add("Quantity", "Total Quantity");
            dgvPrescriptionMedicines.Columns.Add("Instructions", "Instructions");

            dgvPrescriptionMedicines.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPrescriptionMedicines.AllowUserToAddRows = true;
            dgvPrescriptionMedicines.EditMode = DataGridViewEditMode.EditOnEnter;
        }

        private void btnGeneratePresID_Click(object sender, EventArgs e)
        {
            try
            {
                string prescriptionId = DatabaseHelper.GeneratePrescriptionId();

                if (string.IsNullOrWhiteSpace(prescriptionId))
                {
                    MessageBox.Show("Failed to generate Prescription ID. Please try again.",
                                  "Error",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Error);
                    return;
                }

                txtPrescriptionID.Text = prescriptionId;
                dtpPrescriptionDate.Value = DateTime.Now;
                dtpValidUntil.Value = DateTime.Now.AddDays(30);

                MessageBox.Show($"New Prescription ID generated successfully:\n\n{prescriptionId}\n\nDate: {DateTime.Now:MMMM dd, yyyy}\nValid Until: {DateTime.Now.AddDays(30):MMMM dd, yyyy}",
                               "ID Generated",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating prescription ID:\n\n{ex.Message}",
                               "Error",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Error);
            }
        }

        private void btnAddPrescriptionMedicine_Click(object sender, EventArgs e)
        {
            try
            {
                // Add a new empty row for user to enter medicine details
                int rowIndex = dgvPrescriptionMedicines.Rows.Add();
                dgvPrescriptionMedicines.CurrentCell = dgvPrescriptionMedicines.Rows[rowIndex].Cells[0];
                dgvPrescriptionMedicines.BeginEdit(true);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding medicine row: " + ex.Message,
                               "Error",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Error);
            }
        }

        private void btnRemovePrescriptionMedicine_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvPrescriptionMedicines.SelectedRows.Count > 0)
                {
                    DialogResult result = MessageBox.Show(
                        "Remove selected medicine from prescription?",
                        "Confirm Remove",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        foreach (DataGridViewRow row in dgvPrescriptionMedicines.SelectedRows)
                        {
                            if (!row.IsNewRow)
                            {
                                dgvPrescriptionMedicines.Rows.Remove(row);
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Please select a medicine row to remove.",
                                   "No Selection",
                                   MessageBoxButtons.OK,
                                   MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error removing medicine: " + ex.Message,
                               "Error",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Error);
            }
        }

        private void btnClearPrescriptionMedicines_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show(
                    "Clear all medicines from prescription?",
                    "Confirm Clear",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    dgvPrescriptionMedicines.Rows.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error clearing medicines: " + ex.Message,
                               "Error",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Error);
            }
        }

        private void dgvPrescriptionMedicines_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;
                DataGridViewRow row = dgvPrescriptionMedicines.Rows[e.RowIndex];

                // column internal names are "Frequency" and "Duration"
                var freqCell = row.Cells["Frequency"];
                var durCell = row.Cells["Duration"];
                if (freqCell?.Value != null && durCell?.Value != null)
                {
                    if (int.TryParse(freqCell.Value.ToString(), out int frequency) &&
                        int.TryParse(durCell.Value.ToString(), out int duration))
                    {
                        int totalQuantity = frequency * duration;
                        row.Cells["Quantity"].Value = totalQuantity;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error calculating quantity: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvPrescriptionMedicines_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Allow editing when cell is clicked
        }

        private void btnNewPrescription_Click(object sender, EventArgs e)
        {
            ClearPrescriptionFields();
            btnGeneratePresID_Click(sender, e);
        }

        private void ClearPrescriptionFields()
        {
            txtPrescriptionID.Clear();
            cboConsultationID.SelectedIndex = -1;
            txtPresiptionName.Clear();
            txtPrescriptionDiagnosis.Clear();
            txtPrescriptionTreatment.Clear();
            dtpPrescriptionDate.Value = DateTime.Now;
            dtpValidUntil.Value = DateTime.Now.AddDays(30);
            dgvPrescriptionMedicines.Rows.Clear();
            cmbDoctorsPrescription.SelectedIndex = -1;
            txtDocId.Clear();
            chkSignatureRequired.Checked = true;
        }
        private bool ValidatePrescription()
        {
            // Prescription ID validation
            if (string.IsNullOrWhiteSpace(txtPrescriptionID.Text))
            {
                MessageBox.Show("Please generate a Prescription ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnGeneratePresID.Focus();
                return false;
            }

            // At least one medicine
            List<DataGridViewRow> medicineRows = new List<DataGridViewRow>();
            foreach (DataGridViewRow row in dgvPrescriptionMedicines.Rows)
            {
                if (!row.IsNewRow && row.Cells["MedicineName"].Value != null && !string.IsNullOrWhiteSpace(row.Cells["MedicineName"].Value.ToString()))
                {
                    medicineRows.Add(row);
                }
            }

            if (medicineRows.Count == 0)
            {
                MessageBox.Show("Please add at least one medicine to the prescription.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnAddPrescriptionMedicine.Focus();
                return false;
            }

            // Validate each medicine row
            foreach (DataGridViewRow row in medicineRows)
            {
                string medName = row.Cells["MedicineName"].Value?.ToString().Trim() ?? "";
                string dosage = row.Cells["Dosage"].Value?.ToString().Trim() ?? "";
                string instructions = row.Cells["Instructions"].Value?.ToString().Trim() ?? "";

                // Check medicine name
                if (string.IsNullOrWhiteSpace(medName))
                {
                    MessageBox.Show("Medicine name cannot be empty.", "Validation Error",
                                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    dgvPrescriptionMedicines.CurrentCell = row.Cells["MedicineName"];
                    dgvPrescriptionMedicines.BeginEdit(true);
                    return false;
                }

                // CRITICAL: Medicine must exist in inventory
                if (!DatabaseHelper.MedicineExists(medName))
                {
                    MessageBox.Show($"❌ CRITICAL ERROR\n\n" +
                                  $"Medicine '{medName}' does NOT exist in inventory!\n\n" +
                                  "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
                                  "You cannot prescribe medicines that are not in the inventory system.\n\n" +
                                  "Required Actions:\n" +
                                  "1. Go to Inventory tab\n" +
                                  "2. Add this medicine to inventory\n" +
                                  "3. Return to prescription and try again\n" +
                                  "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━",
                                  "Medicine Not in Inventory",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Error);

                    dgvPrescriptionMedicines.CurrentCell = row.Cells["MedicineName"];
                    dgvPrescriptionMedicines.BeginEdit(true);
                    return false;
                }

            }

            return true;
        }
        private void btnSavePrescription_Click(object sender, EventArgs e)
        {
            try
            {
                // Basic validation
                if (string.IsNullOrWhiteSpace(txtPrescriptionID.Text))
                {
                    MessageBox.Show("Please generate Prescription ID first.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Check if there are any medicines added
                bool hasMedicines = false;
                foreach (DataGridViewRow row in dgvPrescriptionMedicines.Rows)
                {
                    if (!row.IsNewRow && row.Cells["MedicineName"].Value != null && !string.IsNullOrWhiteSpace(row.Cells["MedicineName"].Value.ToString()))
                    {
                        hasMedicines = true;
                        break;
                    }
                }

                if (!hasMedicines)
                {
                    MessageBox.Show("Please add at least one medicine.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbDoctorsPrescription.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a doctor.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Get all data
                string prescriptionId = txtPrescriptionID.Text.Trim();
                string consultationId = txtConsultationID.Text.Trim();
                DateTime prescriptionDate = dtpPrescriptionDate.Value;
                DateTime validUntil = dtpValidUntil.Value;
                string doctorName = cmbDoctorsPrescription.Text.Trim();
                string doctorId = cmbDoctorsPrescription.SelectedValue?.ToString();
                string licenseNumber = txtDocId.Text.Trim();
                bool signatureRequired = chkSignatureRequired.Checked;

                // Save prescription header to database
                bool headerSaved = false;
                try
                {
                    using (MySqlConnection conn = new MySqlConnection("Server=localhost;Database=hospital_records_db;Uid=root;Pwd=;"))
                    {
                        conn.Open();

                        string query = @"INSERT INTO Prescriptions 
                               (prescription_id, consultation_id, date, valid_until, doctor_name, doctor_id, license_number, signature_required) 
                               VALUES (@prescription_id, @consultation_id, @date, @valid_until, @doctor_name, @doctor_id, @license_number, @signature_required)";

                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@prescription_id", prescriptionId);
                            cmd.Parameters.AddWithValue("@consultation_id", string.IsNullOrEmpty(consultationId) ? (object)DBNull.Value : consultationId);
                            cmd.Parameters.AddWithValue("@date", prescriptionDate);
                            cmd.Parameters.AddWithValue("@valid_until", validUntil);
                            cmd.Parameters.AddWithValue("@doctor_name", doctorName);
                            cmd.Parameters.AddWithValue("@doctor_id", string.IsNullOrEmpty(doctorId) ? (object)DBNull.Value : doctorId);
                            cmd.Parameters.AddWithValue("@license_number", string.IsNullOrEmpty(licenseNumber) ? (object)DBNull.Value : licenseNumber);
                            cmd.Parameters.AddWithValue("@signature_required", signatureRequired);

                            int result = cmd.ExecuteNonQuery();
                            headerSaved = result > 0;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error saving prescription header: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!headerSaved)
                {
                    MessageBox.Show("Failed to save prescription header to database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Save medicines to database
                int savedCount = 0;
                foreach (DataGridViewRow row in dgvPrescriptionMedicines.Rows)
                {
                    if (row.IsNewRow) continue;

                    string medicineName = row.Cells["MedicineName"].Value?.ToString()?.Trim();
                    string dosage = row.Cells["Dosage"].Value?.ToString()?.Trim();
                    string frequencyStr = row.Cells["Frequency"].Value?.ToString();
                    string durationStr = row.Cells["Duration"].Value?.ToString();
                    string instructions = row.Cells["Instructions"].Value?.ToString()?.Trim();

                    // Skip empty rows
                    if (string.IsNullOrWhiteSpace(medicineName)) continue;

                    // Validate and parse numbers
                    if (int.TryParse(frequencyStr, out int frequency) && int.TryParse(durationStr, out int duration))
                    {
                        int quantity = frequency * duration;

                        // Save medicine to database
                        bool medicineSaved = false;
                        try
                        {
                            using (MySqlConnection conn = new MySqlConnection("Server=localhost;Database=hospital_records_db;Uid=root;Pwd=;"))
                            {
                                conn.Open();

                                string query = @"INSERT INTO PrescriptionMedicines 
                                       (prescription_id, medicine_name, dosage, frequency, duration, quantity, instructions) 
                                       VALUES (@prescription_id, @medicine_name, @dosage, @frequency, @duration, @quantity, @instructions)";

                                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                                {
                                    cmd.Parameters.AddWithValue("@prescription_id", prescriptionId);
                                    cmd.Parameters.AddWithValue("@medicine_name", medicineName);
                                    cmd.Parameters.AddWithValue("@dosage", dosage);
                                    cmd.Parameters.AddWithValue("@frequency", frequency);
                                    cmd.Parameters.AddWithValue("@duration", duration);
                                    cmd.Parameters.AddWithValue("@quantity", quantity);
                                    cmd.Parameters.AddWithValue("@instructions", string.IsNullOrEmpty(instructions) ? (object)DBNull.Value : instructions);

                                    int result = cmd.ExecuteNonQuery();
                                    medicineSaved = result > 0;
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Error saving medicine '{medicineName}': {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            medicineSaved = false;
                        }

                        if (medicineSaved)
                        {
                            savedCount++;

                            // Update inventory stock (deduct)
                            try
                            {
                                using (MySqlConnection conn = new MySqlConnection("Server=localhost;Database=hospital_records_db;Uid=root;Pwd=;"))
                                {
                                    conn.Open();

                                    string query = @"UPDATE Medicines 
                                           SET StockQuantity = StockQuantity - @quantity 
                                           WHERE MedicineName = @medicineName";

                                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                                    {
                                        cmd.Parameters.AddWithValue("@quantity", quantity);
                                        cmd.Parameters.AddWithValue("@medicineName", medicineName);

                                        cmd.ExecuteNonQuery();
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show($"Error updating stock for {medicineName}: {ex.Message}", "Stock Update Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                }

                // Show success message
                MessageBox.Show($"✅ PRESCRIPTION SAVED SUCCESSFULLY!\n\n" +
                               $"Prescription ID: {prescriptionId}\n" +
                               $"Date: {prescriptionDate:MMMM dd, yyyy}\n" +
                               $"Doctor: Dr. {doctorName}\n" +
                               $"Medicines Saved: {savedCount}",
                               "Success",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Information);

                // Refresh inventory and clear form
                LoadInventoryGrid();
                ClearPrescriptionFields();
                btnGeneratePresID_Click(sender, e); // Generate new ID for next prescription

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving prescription: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool SavePrescriptionToDatabase(string prescriptionId, string consultationId, DateTime date, DateTime validUntil, string doctorName, string doctorId, string licenseNumber, bool signatureRequired)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection("Server=localhost;Database=hospital_records_db;Uid=root;Pwd=;"))
                {
                    conn.Open();

                    string query = @"INSERT INTO Prescriptions 
                           (prescription_id, consultation_id, date, valid_until, doctor_name, doctor_id, license_number, signature_required) 
                           VALUES (@prescription_id, @consultation_id, @date, @valid_until, @doctor_name, @doctor_id, @license_number, @signature_required)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@prescription_id", prescriptionId);
                        cmd.Parameters.AddWithValue("@consultation_id", string.IsNullOrEmpty(consultationId) ? (object)DBNull.Value : consultationId);
                        cmd.Parameters.AddWithValue("@date", date);
                        cmd.Parameters.AddWithValue("@valid_until", validUntil);
                        cmd.Parameters.AddWithValue("@doctor_name", doctorName);
                        cmd.Parameters.AddWithValue("@doctor_id", string.IsNullOrEmpty(doctorId) ? (object)DBNull.Value : doctorId);
                        cmd.Parameters.AddWithValue("@license_number", string.IsNullOrEmpty(licenseNumber) ? (object)DBNull.Value : licenseNumber);
                        cmd.Parameters.AddWithValue("@signature_required", signatureRequired);

                        int result = cmd.ExecuteNonQuery();
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving prescription header: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }



        private void UpdateMedicineStock(string medicineName, int quantityToDeduct)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection("Server=localhost;Database=hospital_records_db;Uid=root;Pwd=;"))
                {
                    conn.Open();

                    string query = @"UPDATE Medicines 
                           SET StockQuantity = StockQuantity - @quantity 
                           WHERE MedicineName = @medicineName";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@quantity", quantityToDeduct);
                        cmd.Parameters.AddWithValue("@medicineName", medicineName);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating stock for {medicineName}: {ex.Message}", "Stock Update Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvPrescriptionMedicines_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;

                DataGridViewRow row = dgvPrescriptionMedicines.Rows[e.RowIndex];

                // If medicine name column was edited
                if (e.ColumnIndex == dgvPrescriptionMedicines.Columns["MedicineName"].Index)
                {
                    string medicineName = row.Cells["MedicineName"].Value?.ToString()?.Trim();

                    if (!string.IsNullOrWhiteSpace(medicineName))
                    {
                        // CRITICAL: Check if medicine exists in inventory
                        if (!DatabaseHelper.MedicineExists(medicineName))
                        {
                            MessageBox.Show(
                                $"❌ ERROR: Medicine '{medicineName}' NOT FOUND in inventory!\n\n" +
                                "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
                                "You cannot prescribe medicines that are not in the inventory system.\n\n" +
                                "Required Actions:\n" +
                                "1. Go to Inventory tab\n" +
                                "2. Add this medicine to inventory first\n" +
                                "3. Return to prescription and try again\n" +
                                "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━",
                                "Medicine Not in Inventory",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);

                            // Clear the invalid entry and keep focus on the cell
                            row.Cells["MedicineName"].Value = "";
                            dgvPrescriptionMedicines.CurrentCell = row.Cells["MedicineName"];
                            dgvPrescriptionMedicines.BeginEdit(true);
                            return;
                        }

                        // Get medicine details and show stock info
                        DataRow medicineData = DatabaseHelper.GetMedicineByName(medicineName);
                        if (medicineData != null)
                        {
                            int stockQty = Convert.ToInt32(medicineData["StockQuantity"]);
                            string dosageForm = medicineData["DosageForm"].ToString();
                            decimal unitPrice = Convert.ToDecimal(medicineData["UnitPrice"]);

                            // Auto-fill dosage form suggestion
                            if (row.Cells["Dosage"].Value == null || string.IsNullOrWhiteSpace(row.Cells["Dosage"].Value.ToString()))
                            {
                                row.Cells["Dosage"].Value = dosageForm;
                            }

                            // Show stock information
                            string stockStatus = stockQty > 0 ? $"✓ Available Stock: {stockQty}" : "⚠ OUT OF STOCK";
                            Color statusColor = stockQty > 0 ? Color.Green : Color.Red;

                            MessageBox.Show(
                                $"✓ Medicine Found: {medicineName}\n\n" +
                                $"━━━━━━━━━━━━━━━━━━━━━━\n" +
                                $"Stock Quantity: {stockQty}\n" +
                                $"Dosage Form: {dosageForm}\n" +
                                $"Unit Price: ₱{unitPrice:N2}\n" +
                                $"━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                                $"{stockStatus}",
                                "Medicine Information",
                                MessageBoxButtons.OK,
                                stockQty > 0 ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

                            // Highlight row based on stock
                            if (stockQty == 0)
                            {
                                row.DefaultCellStyle.BackColor = Color.LightPink;
                            }
                            else if (stockQty < 10)
                            {
                                row.DefaultCellStyle.BackColor = Color.LightYellow;
                            }
                            else
                            {
                                row.DefaultCellStyle.BackColor = Color.LightGreen;
                            }
                        }
                    }
                }

                // Auto-calculate quantity when frequency or duration changes
                if (e.ColumnIndex == dgvPrescriptionMedicines.Columns["Frequency"].Index ||
                    e.ColumnIndex == dgvPrescriptionMedicines.Columns["Duration"].Index)
                {
                    var freqCell = row.Cells["Frequency"];
                    var durCell = row.Cells["Duration"];

                    if (freqCell?.Value != null && durCell?.Value != null)
                    {
                        if (int.TryParse(freqCell.Value.ToString(), out int frequency) &&
                            int.TryParse(durCell.Value.ToString(), out int duration))
                        {
                            int totalQuantity = frequency * duration;
                            row.Cells["Quantity"].Value = totalQuantity;

                            // Check stock availability
                            string medicineName = row.Cells["MedicineName"].Value?.ToString();
                            if (!string.IsNullOrWhiteSpace(medicineName))
                            {
                                int availableStock = DatabaseHelper.GetMedicineStock(medicineName);

                                if (totalQuantity > availableStock)
                                {
                                    row.DefaultCellStyle.BackColor = Color.LightCoral;

                                    MessageBox.Show(
                                        $"⚠ INSUFFICIENT STOCK WARNING\n\n" +
                                        $"━━━━━━━━━━━━━━━━━━━━━━\n" +
                                        $"Medicine: {medicineName}\n" +
                                        $"Required Quantity: {totalQuantity}\n" +
                                        $"Available Stock: {availableStock}\n" +
                                        $"Shortage: {totalQuantity - availableStock}\n" +
                                        $"━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                                        "Please adjust the prescription or restock the medicine before dispensing.",
                                        "Low Stock Alert",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Warning);
                                }
                                else
                                {
                                    // Reset to appropriate color based on stock level
                                    if (availableStock == 0)
                                    {
                                        row.DefaultCellStyle.BackColor = Color.LightPink;
                                    }
                                    else if (availableStock < 10)
                                    {
                                        row.DefaultCellStyle.BackColor = Color.LightYellow;
                                    }
                                    else
                                    {
                                        row.DefaultCellStyle.BackColor = Color.LightGreen;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error validating medicine: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void cboConsultationID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isFormLoading) return;
            try
            {
                if (cboConsultationID.SelectedIndex == -1)
                {
                    txtPresiptionName.Clear();
                    txtPrescriptionDiagnosis.Clear();
                    txtPrescriptionTreatment.Clear();
                    return;
                }

                string visitId = cboConsultationID.SelectedValue?.ToString();

                if (!string.IsNullOrEmpty(visitId))
                {
                    DataTable dtVisit = DatabaseHelper.GetVisitById(visitId);

                    if (dtVisit.Rows.Count > 0)
                    {
                        DataRow row = dtVisit.Rows[0];

                        // Auto-fill patient name
                        string patientId = row["patient_id"].ToString();
                        string patientName = DatabaseHelper.GetPatientName(patientId);
                        txtPresiptionName.Text = patientName;

                        // Auto-fill diagnosis
                        txtPrescriptionDiagnosis.Text = row["diagnosis"].ToString();

                        // Auto-fill treatment
                        txtPrescriptionTreatment.Text = row["treatment"].ToString();

                        MessageBox.Show(
                            $"✓ Consultation/Visit Details Loaded:\n\n" +
                            $"Visit ID: {visitId}\n" +
                            $"Patient: {patientName}\n" +
                            $"Date: {Convert.ToDateTime(row["date_of_visit"]):MMMM dd, yyyy}\n" +
                            $"Doctor: {DatabaseHelper.GetDoctorName(row["doctor_id"].ToString())}",
                            "Consultation Details",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading consultation details: " + ex.Message,
                               "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPrintPrescription_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidatePrescription()) return;

                // If signature required but no license/text provided - block printing
                if (chkSignatureRequired.Checked && string.IsNullOrWhiteSpace(txtDocId.Text))
                {
                    MessageBox.Show("Doctor's license number is required for printing (signature/stamp required).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDocId.Focus();
                    return;
                }

                string prescription = GeneratePrescriptionText();
                PrescriptionPrintForm printForm = new PrescriptionPrintForm(prescription);
                printForm.ShowDialog();

                MessageBox.Show("Prescription print preview displayed.", "Print", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error printing prescription: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GeneratePrescriptionText()
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();

            sb.AppendLine("╔═══════════════════════════════════════════════════════════╗");
            sb.AppendLine("║           MEDICAL PRESCRIPTION                            ║");
            sb.AppendLine("╚═══════════════════════════════════════════════════════════╝");
            sb.AppendLine();
            sb.AppendLine($"Prescription ID: {txtPrescriptionID.Text}");
            sb.AppendLine($"Date: {dtpPrescriptionDate.Value.ToString("MMMM dd, yyyy")}");
            sb.AppendLine($"Valid Until: {dtpValidUntil.Value.ToString("MMMM dd, yyyy")}");

            if (!string.IsNullOrWhiteSpace(txtConsultationID.Text))
            {
                sb.AppendLine($"Consultation ID: {txtConsultationID.Text}");
            }

            sb.AppendLine();
            sb.AppendLine("─────────────────────────────────────────────────────────────");
            sb.AppendLine("PRESCRIBED MEDICINES:");
            sb.AppendLine("─────────────────────────────────────────────────────────────");
            sb.AppendLine();

            int medicineNumber = 1;
            foreach (DataGridViewRow row in dgvPrescriptionMedicines.Rows)
            {
                if (row.IsNewRow) continue;

                sb.AppendLine($"{medicineNumber}. {row.Cells["MedicineName"].Value}");
                sb.AppendLine($"   Dosage: {row.Cells["Dosage"].Value}");
                sb.AppendLine($"   Frequency: {row.Cells["Frequency"].Value} times daily");
                sb.AppendLine($"   Duration: {row.Cells["Duration"].Value} days");
                sb.AppendLine($"   Total Quantity: {row.Cells["Quantity"].Value} tablets/capsules");
                sb.AppendLine($"   Instructions: {row.Cells["Instructions"].Value}");
                sb.AppendLine();

                medicineNumber++;
            }

            sb.AppendLine("─────────────────────────────────────────────────────────────");
            sb.AppendLine();

            // CHANGED: Get doctor name from combo box
            if (cmbDoctorsPrescription.SelectedIndex != -1 && !string.IsNullOrWhiteSpace(cmbDoctorsPrescription.Text))
            {
                sb.AppendLine($"Prescribed by: Dr. {cmbDoctorsPrescription.Text}");

                if (!string.IsNullOrWhiteSpace(txtDocId.Text))
                {
                    sb.AppendLine($"License No.: {txtDocId.Text}");
                }

                if (chkSignatureRequired.Checked)
                {
                    sb.AppendLine();
                    sb.AppendLine("_________________________");
                    sb.AppendLine("Doctor's Signature");
                }
            }

            sb.AppendLine();
            sb.AppendLine("═════════════════════════════════════════════════════════════");
            sb.AppendLine("NOTE: This prescription is valid for 30 days from the date of issue.");
            sb.AppendLine("Please follow the prescribed dosage and instructions carefully.");
            sb.AppendLine("═════════════════════════════════════════════════════════════");

            return sb.ToString();
        }

        // ==================== INVENTORY SECTION ====================

        private void btnClearInventoryMedicine_Click(object sender, EventArgs e)
        {
            try
            {
                // Clear inventory fields
                txtMedicineID.Clear();
                txtMedicineName.Clear();

                txtDosageForm.Clear();
                txtUnitPrice.Clear();
                numStockQty.Value = 0;
                numReorderLevel.Value = 0;
                dtpExpiryDate.Value = DateTime.Now.AddMonths(6);

                txtDescription.Clear();

                MessageBox.Show("Inventory fields cleared successfully!", "Clear",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error clearing inventory fields: " + ex.Message,
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void tabPagePrescription_Click(object sender, EventArgs e)
        {
            try
            {
                // Refresh the doctors combo box when prescription tab is clicked
                DataTable dtDoctors = DatabaseHelper.GetDoctorsForComboBox();
                cmbDoctorsPrescription.DataSource = dtDoctors;
                cmbDoctorsPrescription.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading doctors: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void dgvInventory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = dgvInventory.Rows[e.RowIndex];

                    // adapt to actual column names returned by your DB
                    txtMedicineID.Text = row.Cells["MedicineID"].Value?.ToString() ?? row.Cells["Medicine ID"]?.Value?.ToString() ?? "";
                    txtMedicineName.Text = row.Cells["MedicineName"].Value?.ToString() ?? row.Cells["Medicine Name"]?.Value?.ToString() ?? "";
                    txtDosageForm.Text = row.Cells["DosageForm"]?.Value?.ToString() ?? row.Cells["Dosage"]?.Value?.ToString() ?? "";
                    txtUnitPrice.Text = decimal.TryParse(row.Cells["UnitPrice"]?.Value?.ToString(), out decimal up) ? up.ToString("0.00") : "";
                    numStockQty.Value = int.TryParse(row.Cells["StockQuantity"]?.Value?.ToString(), out int st) ? st : 0;
                    numReorderLevel.Value = int.TryParse(row.Cells["ReorderLevel"]?.Value?.ToString(), out int rl) ? rl : 0;
                    if (DateTime.TryParse(row.Cells["ExpiryDate"]?.Value?.ToString(), out DateTime exp)) dtpExpiryDate.Value = exp;
                    txtDescription.Text = row.Cells["Description"]?.Value?.ToString() ?? "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading inventory details: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // Add other inventory button click handlers
        private void btnAddInventoryMedicine_Click(object sender, EventArgs e)
        {
            try
            {
                // Basic validation
                string name = txtMedicineName.Text.Trim();
                string dosageForm = txtDosageForm.Text.Trim();
                ;
                string desc = txtDescription.Text.Trim();

                if (string.IsNullOrWhiteSpace(name))
                {
                    MessageBox.Show("Medicine name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMedicineName.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(dosageForm))
                {
                    MessageBox.Show("Dosage form is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDosageForm.Focus();
                    return;
                }

                if (!decimal.TryParse(txtUnitPrice.Text.Trim(), out decimal unitPrice) || unitPrice < 0)
                {
                    MessageBox.Show("Unit price must be a non-negative number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtUnitPrice.Focus();
                    return;
                }

                int stock = (int)numStockQty.Value;
                int reorder = (int)numReorderLevel.Value;
                DateTime expiry = dtpExpiryDate.Value;

                // Check duplicate by name
                if (DatabaseHelper.MedicineExists(name))
                {
                    MessageBox.Show("A medicine with the same name already exists. Use Update to change it.", "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Add to database (implement DatabaseHelper.AddInventoryMedicine accordingly)
                bool added = DatabaseHelper.AddInventoryMedicine(new InventoryMedicine
                {
                    MedicineName = name,

                    DosageForm = dosageForm,
                    UnitPrice = unitPrice,
                    StockQuantity = stock,
                    ReorderLevel = reorder,
                    ExpiryDate = expiry,
                    Description = desc
                });

                if (added)
                {
                    MessageBox.Show("Medicine added to inventory successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadInventoryGrid();
                    btnClearInventoryMedicine_Click(sender, e);
                }
                else
                {
                    MessageBox.Show("Failed to add medicine. See logs.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding medicine: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateInventoryMedicine_Click(object sender, EventArgs e)
        {
            try
            {
                // Add validation and update logic here
                MessageBox.Show("Update inventory medicine functionality would be implemented here",
                              "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating medicine: " + ex.Message,
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteInventoryMedicine_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMedicineID.Text))
                {
                    MessageBox.Show("Select a medicine to delete.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show("Delete selected medicine from inventory?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result != DialogResult.Yes) return;

                string id = txtMedicineID.Text.Trim();
                bool deleted = DatabaseHelper.DeleteMedicineById(id);

                if (deleted)
                {
                    MessageBox.Show("Medicine deleted.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadInventoryGrid();
                    btnClearInventoryMedicine_Click(sender, e);
                }
                else
                {
                    MessageBox.Show("Failed to delete medicine. It might be referenced elsewhere.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting medicine: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void txtSearchInventory_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string searchText = txtSearchMedicine.Text.Trim();

                // Only search if text is not empty, otherwise show all
                DataTable dt;
                if (string.IsNullOrEmpty(searchText))
                {
                    dt = DatabaseHelper.GetInventoryDataTable();
                }
                else
                {
                    dt = DatabaseHelper.SearchInventory(searchText);
                }

                dgvInventory.DataSource = dt;
            }
            catch (Exception ex)
            {
                // Silent fail for real-time search, or show a status message
            }
        }

        // Update your button click to use the same logic
        private void btnSearchInventory_Click(object sender, EventArgs e)
        {
            try
            {
                string searchText = txtSearchMedicine.Text.Trim();
                DataTable dt;

                if (string.IsNullOrEmpty(searchText))
                {
                    dt = DatabaseHelper.GetInventoryDataTable();
                    MessageBox.Show("Showing all inventory items.", "Search",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    dt = DatabaseHelper.SearchInventory(searchText);
                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show($"No items found for: {searchText}", "Search Results",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                dgvInventory.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching inventory: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // ==================== PRINT PRESCRIPTION SECTION ====================

        private void LoadPrescriptionIdsForPrint()
        {
            try
            {
                DataTable dtPrescriptions = DatabaseHelper.GetPrescriptionIdsForComboBox();
                cboPrintPrescriptionID.DisplayMember = "prescription_id";
                cboPrintPrescriptionID.ValueMember = "prescription_id";
                cboPrintPrescriptionID.DataSource = dtPrescriptions;
                cboPrintPrescriptionID.SelectedIndex = -1;
                cboPrintPrescriptionID.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                cboPrintPrescriptionID.AutoCompleteSource = AutoCompleteSource.ListItems;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading prescription IDs: " + ex.Message, "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLoadPrescription_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboPrintPrescriptionID.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a Prescription ID first.", "Validation Error",
                                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboPrintPrescriptionID.Focus();
                    return;
                }

                string prescriptionId = cboPrintPrescriptionID.SelectedValue?.ToString();

                if (string.IsNullOrEmpty(prescriptionId))
                {
                    MessageBox.Show("Invalid Prescription ID selected.", "Error",
                                   MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Get prescription details
                DataTable dtPrescription = DatabaseHelper.GetPrescriptionDetailsForPrint(prescriptionId);

                if (dtPrescription.Rows.Count == 0)
                {
                    MessageBox.Show($"No prescription found with ID: {prescriptionId}", "Not Found",
                                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Generate preview text
                string prescriptionText = GeneratePrescriptionTextForPrint(dtPrescription);
                txtPrescriptionPreview.Text = prescriptionText;

                MessageBox.Show("Prescription loaded successfully!\n\nYou can now print it.", "Success",
                               MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading prescription: " + ex.Message, "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GeneratePrescriptionTextForPrint(DataTable dtPrescription)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();

            if (dtPrescription.Rows.Count == 0) return "";

            DataRow headerRow = dtPrescription.Rows[0];

            sb.AppendLine("╔═══════════════════════════════════════════════════════════╗");
            sb.AppendLine("║           MEDICAL PRESCRIPTION                            ║");
            sb.AppendLine("╚═══════════════════════════════════════════════════════════╝");
            sb.AppendLine();
            sb.AppendLine($"Prescription ID: {headerRow["prescription_id"]}");
            sb.AppendLine($"Date: {Convert.ToDateTime(headerRow["date"]):MMMM dd, yyyy}");

            if (headerRow["valid_until"] != DBNull.Value)
            {
                sb.AppendLine($"Valid Until: {Convert.ToDateTime(headerRow["valid_until"]):MMMM dd, yyyy}");
            }

            if (headerRow["consultation_id"] != DBNull.Value && !string.IsNullOrEmpty(headerRow["consultation_id"].ToString()))
            {
                sb.AppendLine($"Consultation ID: {headerRow["consultation_id"]}");
            }

            sb.AppendLine();
            sb.AppendLine("─────────────────────────────────────────────────────────────");
            sb.AppendLine("PATIENT INFORMATION:");
            sb.AppendLine("─────────────────────────────────────────────────────────────");

            if (headerRow["patient_name"] != DBNull.Value && !string.IsNullOrEmpty(headerRow["patient_name"].ToString()))
            {
                sb.AppendLine($"Name: {headerRow["patient_name"]}");
            }

            if (headerRow["diagnosis"] != DBNull.Value && !string.IsNullOrEmpty(headerRow["diagnosis"].ToString()))
            {
                sb.AppendLine($"Diagnosis: {headerRow["diagnosis"]}");
            }

            if (headerRow["treatment"] != DBNull.Value && !string.IsNullOrEmpty(headerRow["treatment"].ToString()))
            {
                sb.AppendLine($"Treatment: {headerRow["treatment"]}");
            }

            sb.AppendLine();
            sb.AppendLine("─────────────────────────────────────────────────────────────");
            sb.AppendLine("PRESCRIBED MEDICINES:");
            sb.AppendLine("─────────────────────────────────────────────────────────────");
            sb.AppendLine();

            int medicineNumber = 1;
            foreach (DataRow row in dtPrescription.Rows)
            {
                if (row["medicine_name"] == DBNull.Value) continue;

                sb.AppendLine($"{medicineNumber}. {row["medicine_name"]}");

                if (row["dosage"] != DBNull.Value)
                    sb.AppendLine($"   Dosage: {row["dosage"]}");

                if (row["frequency"] != DBNull.Value)
                    sb.AppendLine($"   Frequency: {row["frequency"]} times daily");

                if (row["duration"] != DBNull.Value)
                    sb.AppendLine($"   Duration: {row["duration"]} days");

                if (row["quantity"] != DBNull.Value)
                    sb.AppendLine($"   Total Quantity: {row["quantity"]}");

                if (row["instructions"] != DBNull.Value && !string.IsNullOrEmpty(row["instructions"].ToString()))
                    sb.AppendLine($"   Instructions: {row["instructions"]}");

                sb.AppendLine();
                medicineNumber++;
            }

            sb.AppendLine("─────────────────────────────────────────────────────────────");
            sb.AppendLine();

            if (headerRow["doctor_name"] != DBNull.Value && !string.IsNullOrEmpty(headerRow["doctor_name"].ToString()))
            {
                sb.AppendLine($"Prescribed by: Dr. {headerRow["doctor_name"]}");

                if (headerRow["doctor_id"] != DBNull.Value && !string.IsNullOrEmpty(headerRow["doctor_id"].ToString()))
                {
                    sb.AppendLine($"Doctor ID: {headerRow["doctor_id"]}");
                }

                bool signatureRequired = headerRow["signature_required"] != DBNull.Value &&
                                        Convert.ToBoolean(headerRow["signature_required"]);

                if (signatureRequired)
                {
                    sb.AppendLine();
                    sb.AppendLine("_________________________");
                    sb.AppendLine("Doctor's Signature");
                }
            }

            sb.AppendLine();
            sb.AppendLine("═════════════════════════════════════════════════════════════");
            sb.AppendLine("NOTE: This prescription is valid for 30 days from the date of issue.");
            sb.AppendLine("Please follow the prescribed dosage and instructions carefully.");
            sb.AppendLine("═════════════════════════════════════════════════════════════");

            return sb.ToString();
        }

        private void btnPrintSelectedPrescription_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtPrescriptionPreview.Text))
                {
                    MessageBox.Show("Please load a prescription first before printing.", "No Prescription",
                                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                PrescriptionPrintForm printForm = new PrescriptionPrintForm(txtPrescriptionPreview.Text);
                printForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error printing prescription: " + ex.Message, "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefreshPrescriptions_Click(object sender, EventArgs e)
        {
            try
            {
                LoadPrescriptionIdsForPrint();
                MessageBox.Show("Prescription list refreshed!", "Success",
                               MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error refreshing prescriptions: " + ex.Message, "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearPreview_Click(object sender, EventArgs e)
        {
            txtPrescriptionPreview.Clear();
            cboPrintPrescriptionID.SelectedIndex = -1;
        }

        private void tabPagePrintPrescription_Enter(object sender, EventArgs e)
        {
            LoadPrescriptionIdsForPrint();
        }
        private void btnRefreshInventory_Click(object sender, EventArgs e)
        {
            try
            {
                LoadInventoryGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error refreshing inventory: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadInventoryGrid()
        {
            try
            {
                DataTable dtInventory = DatabaseHelper.GetInventoryDataTable(); // should return columns: MedicineID, MedicineName, Category, DosageForm, UnitPrice, StockQuantity, ReorderLevel, ExpiryDate, Supplier, Description
                dgvInventory.DataSource = dtInventory;

                // Make sure DataGridView column names match what code expects
                if (dgvInventory.Columns["MedicineID"] == null && dgvInventory.Columns["Medicine ID"] != null)
                {
                    dgvInventory.Columns["Medicine ID"].Name = "MedicineID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading inventory: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void tabPageInventory_Click(object sender, EventArgs e)
        {
            try
            {
                LoadInventoryGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading inventory: " + ex.Message, "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void RefreshDoctorsCombo()
        {
            try
            {
                DataTable dtDoctors = DatabaseHelper.GetDoctorsForComboBox();
                cmbDoctorsPrescription.DataSource = dtDoctors;
                cmbDoctorsPrescription.DisplayMember = "name"; // adjust if your DB column is different
                cmbDoctorsPrescription.ValueMember = "doctor_id";
                cmbDoctorsPrescription.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading doctors: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblFilterCategory_Click(object sender, EventArgs e)
        {

        }

        private void txtPresDoctorName_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblLicenseNumber_Click(object sender, EventArgs e)
        {

        }

        private void tabPagePrescription_Click_1(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }
    }
}