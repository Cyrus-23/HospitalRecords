using System;
using System.Data;
using MySql.Data.MySqlClient;
using System.Windows.Forms;

namespace Voltes
{
    public class DatabaseHelper
    {
        private static string connectionString = "Server=localhost;Database=hospital_records_db;Uid=root;Pwd=;";

        private static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        public static DataTable GetData(string query, MySqlParameter[] parameters = null)
        {
            DataTable dt = new DataTable();
            try
            {
                using (MySqlConnection conn = GetConnection())
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    conn.Open();
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dt;
        }

        public static bool ExecuteQuery(string query, MySqlParameter[] parameters = null)
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static bool TestConnection()
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Connection Failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static string GeneratePatientId()
        {
            try
            {
                string query = "SELECT patient_id FROM Patients ORDER BY patient_id DESC LIMIT 1";
                DataTable dt = GetData(query);

                if (dt.Rows.Count > 0)
                {
                    string lastId = dt.Rows[0]["patient_id"].ToString();
                    string numPart = lastId.Substring(3);
                    int num = int.Parse(numPart) + 1;
                    return "PAT" + num.ToString("000");
                }
                return "PAT001";
            }
            catch
            {
                return "PAT001";
            }
        }

        public static string GenerateDoctorId()
        {
            try
            {
                string query = "SELECT doctor_id FROM Doctors ORDER BY doctor_id DESC LIMIT 1";
                DataTable dt = GetData(query);

                if (dt.Rows.Count > 0)
                {
                    string lastId = dt.Rows[0]["doctor_id"].ToString();
                    string numPart = lastId.Substring(3);
                    int num = int.Parse(numPart) + 1;
                    return "DOC" + num.ToString("000");
                }
                return "DOC001";
            }
            catch
            {
                return "DOC001";
            }
        }

        public static string GenerateVisitId()
        {
            try
            {
                string query = "SELECT visit_id FROM Visits ORDER BY visit_id DESC LIMIT 1";
                DataTable dt = GetData(query);

                if (dt.Rows.Count > 0)
                {
                    string lastId = dt.Rows[0]["visit_id"].ToString();
                    string numPart = lastId.Substring(3);
                    int num = int.Parse(numPart) + 1;
                    return "VIS" + num.ToString("000");
                }
                return "VIS001";
            }
            catch
            {
                return "VIS001";
            }
        }

        public static bool AddPatient(string patientId, string name, DateTime dob, string contact)
        {
            string query = "INSERT INTO Patients (patient_id, name, date_of_birth, contact_number) " +
                          "VALUES (@id, @name, @dob, @contact)";

            MySqlParameter[] parameters = {
                new MySqlParameter("@id", patientId),
                new MySqlParameter("@name", name),
                new MySqlParameter("@dob", dob.ToString("yyyy-MM-dd")),
                new MySqlParameter("@contact", contact)
            };

            return ExecuteQuery(query, parameters);
        }

        public static bool UpdatePatient(string patientId, string name, DateTime dob, string contact)
        {
            string query = "UPDATE Patients SET name=@name, date_of_birth=@dob, contact_number=@contact " +
                          "WHERE patient_id=@id";

            MySqlParameter[] parameters = {
                new MySqlParameter("@id", patientId),
                new MySqlParameter("@name", name),
                new MySqlParameter("@dob", dob.ToString("yyyy-MM-dd")),
                new MySqlParameter("@contact", contact)
            };

            return ExecuteQuery(query, parameters);
        }

        public static bool DeletePatient(string patientId)
        {
            // First delete related visits
            string deleteVisits = "DELETE FROM Visits WHERE patient_id=@id";
            ExecuteQuery(deleteVisits, new MySqlParameter[] { new MySqlParameter("@id", patientId) });

            // Then delete patient
            string query = "DELETE FROM Patients WHERE patient_id=@id";
            return ExecuteQuery(query, new MySqlParameter[] { new MySqlParameter("@id", patientId) });
        }

        public static DataTable SearchPatients(string keyword)
        {
            string query = "SELECT patient_id AS 'Patient ID', name AS 'Name', " +
                          "date_of_birth AS 'Date of Birth', contact_number AS 'Contact Number' " +
                          "FROM Patients WHERE patient_id LIKE @keyword OR name LIKE @keyword";

            MySqlParameter[] parameters = {
                new MySqlParameter("@keyword", "%" + keyword + "%")
            };

            return GetData(query, parameters);
        }

        // Doctor CRUD with parameterized queries
        public static bool AddDoctor(string doctorId, string name, string specialty)
        {
            string query = "INSERT INTO Doctors (doctor_id, name, specialty) " +
                          "VALUES (@id, @name, @specialty)";

            MySqlParameter[] parameters = {
                new MySqlParameter("@id", doctorId),
                new MySqlParameter("@name", name),
                new MySqlParameter("@specialty", specialty)
            };

            return ExecuteQuery(query, parameters);
        }

        public static bool UpdateDoctor(string doctorId, string name, string specialty)
        {
            string query = "UPDATE Doctors SET name=@name, specialty=@specialty WHERE doctor_id=@id";

            MySqlParameter[] parameters = {
                new MySqlParameter("@id", doctorId),
                new MySqlParameter("@name", name),
                new MySqlParameter("@specialty", specialty)
            };

            return ExecuteQuery(query, parameters);
        }

        public static bool DeleteDoctor(string doctorId)
        {
            // First delete related visits
            string deleteVisits = "DELETE FROM Visits WHERE doctor_id=@id";
            ExecuteQuery(deleteVisits, new MySqlParameter[] { new MySqlParameter("@id", doctorId) });

            // Then delete doctor
            string query = "DELETE FROM Doctors WHERE doctor_id=@id";
            return ExecuteQuery(query, new MySqlParameter[] { new MySqlParameter("@id", doctorId) });
        }

        public static DataTable SearchDoctors(string keyword)
        {
            string query = "SELECT doctor_id AS 'Doctor ID', name AS 'Name', specialty AS 'Specialty' " +
                          "FROM Doctors WHERE doctor_id LIKE @keyword OR name LIKE @keyword OR specialty LIKE @keyword";

            MySqlParameter[] parameters = {
                new MySqlParameter("@keyword", "%" + keyword + "%")
            };

            return GetData(query, parameters);
        }

        // Visit CRUD with parameterized queries
        public static bool AddVisit(string visitId, string patientId, string doctorId, DateTime dateOfVisit, string diagnosis, string treatment)
        {
            string query = "INSERT INTO Visits (visit_id, patient_id, doctor_id, date_of_visit, diagnosis, treatment) " +
                          "VALUES (@visitId, @patientId, @doctorId, @date, @diagnosis, @treatment)";

            MySqlParameter[] parameters = {
                new MySqlParameter("@visitId", visitId),
                new MySqlParameter("@patientId", patientId),
                new MySqlParameter("@doctorId", doctorId),
                new MySqlParameter("@date", dateOfVisit.ToString("yyyy-MM-dd")),
                new MySqlParameter("@diagnosis", diagnosis),
                new MySqlParameter("@treatment", treatment)
            };

            return ExecuteQuery(query, parameters);
        }

        public static bool UpdateVisit(string visitId, string patientId, string doctorId, DateTime dateOfVisit, string diagnosis, string treatment)
        {
            string query = "UPDATE Visits SET patient_id=@patientId, doctor_id=@doctorId, " +
                          "date_of_visit=@date, diagnosis=@diagnosis, treatment=@treatment " +
                          "WHERE visit_id=@visitId";

            MySqlParameter[] parameters = {
                new MySqlParameter("@visitId", visitId),
                new MySqlParameter("@patientId", patientId),
                new MySqlParameter("@doctorId", doctorId),
                new MySqlParameter("@date", dateOfVisit.ToString("yyyy-MM-dd")),
                new MySqlParameter("@diagnosis", diagnosis),
                new MySqlParameter("@treatment", treatment)
            };

            return ExecuteQuery(query, parameters);
        }

        public static bool DeleteVisit(string visitId)
        {
            string query = "DELETE FROM Visits WHERE visit_id=@id";
            return ExecuteQuery(query, new MySqlParameter[] { new MySqlParameter("@id", visitId) });
        }

        public static DataTable GetPatientsForComboBox()
        {
            string query = "SELECT patient_id, name FROM Patients ORDER BY name";
            return GetData(query);
        }



        public static string GetPatientName(string patientId)
        {
            try
            {
                string query = "SELECT name FROM Patients WHERE patient_id=@id";
                MySqlParameter[] parameters = { new MySqlParameter("@id", patientId) };
                DataTable dt = GetData(query, parameters);

                return dt.Rows.Count > 0 ? dt.Rows[0]["name"].ToString() : "";
            }
            catch
            {
                return "";
            }
        }

        public static string GetDoctorName(string doctorId)
        {
            try
            {
                string query = "SELECT name FROM Doctors WHERE doctor_id=@id";
                MySqlParameter[] parameters = { new MySqlParameter("@id", doctorId) };
                DataTable dt = GetData(query, parameters);

                return dt.Rows.Count > 0 ? dt.Rows[0]["name"].ToString() : "";
            }
            catch
            {
                return "";
            }
        }
        // ==================== APPOINTMENTS METHODS ====================

        public static string GenerateAppointmentId()
        {
            try
            {
                string query = "SELECT appointment_id FROM Appointments ORDER BY appointment_id DESC LIMIT 1";
                DataTable dt = GetData(query);

                if (dt.Rows.Count > 0)
                {
                    string lastId = dt.Rows[0]["appointment_id"].ToString();
                    string numPart = lastId.Substring(3);
                    int num = int.Parse(numPart) + 1;
                    return "APT" + num.ToString("000");
                }
                return "APT001";
            }
            catch
            {
                return "APT001";
            }
        }

        public static bool AddAppointment(string appointmentId, string patientId, string doctorId,
                                          DateTime appointmentDate, string timeSlot, string purpose, string status)
        {
            string query = "INSERT INTO Appointments (appointment_id, patient_id, doctor_id, appointment_date, time_slot, purpose, status) " +
                          "VALUES (@appointmentId, @patientId, @doctorId, @date, @timeSlot, @purpose, @status)";

            MySqlParameter[] parameters = {
        new MySqlParameter("@appointmentId", appointmentId),
        new MySqlParameter("@patientId", patientId),
        new MySqlParameter("@doctorId", doctorId),
        new MySqlParameter("@date", appointmentDate.ToString("yyyy-MM-dd")),
        new MySqlParameter("@timeSlot", timeSlot),
        new MySqlParameter("@purpose", purpose),
        new MySqlParameter("@status", status)
    };

            return ExecuteQuery(query, parameters);
        }

        public static bool UpdateAppointment(string appointmentId, string patientId, string doctorId,
                                             DateTime appointmentDate, string timeSlot, string purpose, string status)
        {
            string query = "UPDATE Appointments SET patient_id=@patientId, doctor_id=@doctorId, " +
                          "appointment_date=@date, time_slot=@timeSlot, purpose=@purpose, status=@status " +
                          "WHERE appointment_id=@appointmentId";

            MySqlParameter[] parameters = {
        new MySqlParameter("@appointmentId", appointmentId),
        new MySqlParameter("@patientId", patientId),
        new MySqlParameter("@doctorId", doctorId),
        new MySqlParameter("@date", appointmentDate.ToString("yyyy-MM-dd")),
        new MySqlParameter("@timeSlot", timeSlot),
        new MySqlParameter("@purpose", purpose),
        new MySqlParameter("@status", status)
    };

            return ExecuteQuery(query, parameters);
        }

        public static bool DeleteAppointment(string appointmentId)
        {
            string query = "DELETE FROM Appointments WHERE appointment_id=@id";
            return ExecuteQuery(query, new MySqlParameter[] { new MySqlParameter("@id", appointmentId) });
        }

        public static DataTable SearchAppointments(string keyword)
        {
            string query = "SELECT appointment_id AS 'Appointment ID', patient_id AS 'Patient ID', " +
                          "doctor_id AS 'Doctor ID', appointment_date AS 'Date', time_slot AS 'Time', " +
                          "purpose AS 'Purpose', status AS 'Status' " +
                          "FROM Appointments WHERE appointment_id LIKE @keyword OR patient_id LIKE @keyword OR doctor_id LIKE @keyword";

            MySqlParameter[] parameters = {
        new MySqlParameter("@keyword", "%" + keyword + "%")
    };

            return GetData(query, parameters);
        }

        // ==================== DOCTOR SCHEDULES METHODS ====================

        public static string GenerateScheduleId()
        {
            try
            {
                string query = "SELECT schedule_id FROM DoctorSchedules ORDER BY schedule_id DESC LIMIT 1";
                DataTable dt = GetData(query);

                if (dt.Rows.Count > 0)
                {
                    string lastId = dt.Rows[0]["schedule_id"].ToString();
                    string numPart = lastId.Substring(3);
                    int num = int.Parse(numPart) + 1;
                    return "SCH" + num.ToString("000");
                }
                return "SCH001";
            }
            catch
            {
                return "SCH001";
            }
        }

        public static bool AddSchedule(string scheduleId, string doctorId, string dayOfWeek,
                                      string startTime, string endTime, string status)
        {
            string query = "INSERT INTO DoctorSchedules (schedule_id, doctor_id, day_of_week, start_time, end_time, status) " +
                          "VALUES (@scheduleId, @doctorId, @day, @startTime, @endTime, @status)";

            MySqlParameter[] parameters = {
        new MySqlParameter("@scheduleId", scheduleId),
        new MySqlParameter("@doctorId", doctorId),
        new MySqlParameter("@day", dayOfWeek),
        new MySqlParameter("@startTime", startTime),
        new MySqlParameter("@endTime", endTime),
        new MySqlParameter("@status", status)
    };

            return ExecuteQuery(query, parameters);
        }

        public static bool UpdateSchedule(string scheduleId, string doctorId, string dayOfWeek,
                                          string startTime, string endTime, string status)
        {
            string query = "UPDATE DoctorSchedules SET doctor_id=@doctorId, day_of_week=@day, " +
                          "start_time=@startTime, end_time=@endTime, status=@status " +
                          "WHERE schedule_id=@scheduleId";

            MySqlParameter[] parameters = {
        new MySqlParameter("@scheduleId", scheduleId),
        new MySqlParameter("@doctorId", doctorId),
        new MySqlParameter("@day", dayOfWeek),
        new MySqlParameter("@startTime", startTime),
        new MySqlParameter("@endTime", endTime),
        new MySqlParameter("@status", status)
    };

            return ExecuteQuery(query, parameters);
        }

        public static bool DeleteSchedule(string scheduleId)
        {
            string query = "DELETE FROM DoctorSchedules WHERE schedule_id=@id";
            return ExecuteQuery(query, new MySqlParameter[] { new MySqlParameter("@id", scheduleId) });
        }

        public static DataTable SearchSchedules(string keyword)
        {
            string query = "SELECT schedule_id AS 'Schedule ID', doctor_id AS 'Doctor ID', " +
                          "day_of_week AS 'Day', start_time AS 'Start Time', end_time AS 'End Time', " +
                          "status AS 'Status' " +
                          "FROM DoctorSchedules WHERE schedule_id LIKE @keyword OR doctor_id LIKE @keyword";

            MySqlParameter[] parameters = {
        new MySqlParameter("@keyword", "%" + keyword + "%")
    };

            return GetData(query, parameters);
        }

        // Get available time slots for a specific doctor and date
        public static DataTable GetAvailableTimeSlots(string doctorId, string dayOfWeek)
        {
            string query = "SELECT time_slot FROM DoctorSchedules WHERE doctor_id=@doctorId AND day_of_week=@day AND status='Available'";

            MySqlParameter[] parameters = {
        new MySqlParameter("@doctorId", doctorId),
        new MySqlParameter("@day", dayOfWeek)
    };

            return GetData(query, parameters);
        }

        // ==================== USER AUTHENTICATION & MANAGEMENT ====================

        public static DataTable AuthenticateUser(string username, string password)
        {
            string query = "SELECT user_id, username, full_name, role, email, created_at " +
                          "FROM Users WHERE username=@username AND password=@password AND is_active=1";

            MySqlParameter[] parameters = {
        new MySqlParameter("@username", username),
        new MySqlParameter("@password", password) // Note: In production, use hashed passwords
    };

            return GetData(query, parameters);
        }

        public static bool UpdateLastLogin(int userId)
        {
            string query = "UPDATE Users SET last_login=NOW() WHERE user_id=@userId";

            MySqlParameter[] parameters = {
        new MySqlParameter("@userId", userId)
    };

            return ExecuteQuery(query, parameters);
        }

        public static bool RegisterUser(string username, string password, string fullName,
                                       string email, string role = "Receptionist")
        {
            try
            {
                // Check if username already exists
                string checkQuery = "SELECT COUNT(*) FROM Users WHERE username=@username";
                MySqlParameter[] checkParams = { new MySqlParameter("@username", username) };

                using (MySqlConnection conn = GetConnection())
                using (MySqlCommand cmd = new MySqlCommand(checkQuery, conn))
                {
                    cmd.Parameters.AddRange(checkParams);
                    conn.Open();
                    int count = Convert.ToInt32(cmd.ExecuteScalar());

                    if (count > 0)
                    {
                        MessageBox.Show("Username already exists!", "Registration Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                }

                // Insert new user
                string query = "INSERT INTO Users (username, password, full_name, email, role, is_active, created_at) " +
                              "VALUES (@username, @password, @fullName, @email, @role, 1, NOW())";

                MySqlParameter[] parameters = {
            new MySqlParameter("@username", username),
            new MySqlParameter("@password", password), // Note: In production, hash the password
            new MySqlParameter("@fullName", fullName),
            new MySqlParameter("@email", email),
            new MySqlParameter("@role", role)
        };

                return ExecuteQuery(query, parameters);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Registration Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static bool UpdateUserProfile(int userId, string fullName, string email)
        {
            string query = "UPDATE Users SET full_name=@fullName, email=@email WHERE user_id=@userId";

            MySqlParameter[] parameters = {
        new MySqlParameter("@userId", userId),
        new MySqlParameter("@fullName", fullName),
        new MySqlParameter("@email", email)
    };

            return ExecuteQuery(query, parameters);
        }

        public static bool ChangePassword(int userId, string oldPassword, string newPassword)
        {
            try
            {
                // Verify old password
                string verifyQuery = "SELECT COUNT(*) FROM Users WHERE user_id=@userId AND password=@oldPassword";
                MySqlParameter[] verifyParams = {
            new MySqlParameter("@userId", userId),
            new MySqlParameter("@oldPassword", oldPassword)
        };

                using (MySqlConnection conn = GetConnection())
                using (MySqlCommand cmd = new MySqlCommand(verifyQuery, conn))
                {
                    cmd.Parameters.AddRange(verifyParams);
                    conn.Open();
                    int count = Convert.ToInt32(cmd.ExecuteScalar());

                    if (count == 0)
                    {
                        MessageBox.Show("Current password is incorrect!", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }

                // Update password
                string query = "UPDATE Users SET password=@newPassword WHERE user_id=@userId";
                MySqlParameter[] parameters = {
            new MySqlParameter("@userId", userId),
            new MySqlParameter("@newPassword", newPassword)
        };

                return ExecuteQuery(query, parameters);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Password Change Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static DataTable GetAllUsers()
        {
            string query = "SELECT user_id AS 'User ID', username AS 'Username', " +
                          "full_name AS 'Full Name', email AS 'Email', role AS 'Role', " +
                          "is_active AS 'Active', last_login AS 'Last Login', created_at AS 'Created' " +
                          "FROM Users ORDER BY created_at DESC";

            return GetData(query);
        }

        public static bool DeactivateUser(int userId)
        {
            string query = "UPDATE Users SET is_active=0 WHERE user_id=@userId";

            MySqlParameter[] parameters = {
        new MySqlParameter("@userId", userId)
    };

            return ExecuteQuery(query, parameters);
        }

        public static bool ActivateUser(int userId)
        {
            string query = "UPDATE Users SET is_active=1 WHERE user_id=@userId";

            MySqlParameter[] parameters = {
        new MySqlParameter("@userId", userId)
    };

            return ExecuteQuery(query, parameters);
        }

        // ==================== ACTIVITY LOG METHODS ====================




        public static DataTable GetAppointmentReport(DateTime startDate, DateTime endDate,
                                             string status = "", string doctorId = "")
        {
            string query = @"
        SELECT 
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
        WHERE a.appointment_date BETWEEN @startDate AND @endDate";

            var paramList = new System.Collections.Generic.List<MySqlParameter>
    {
        new MySqlParameter("@startDate", startDate.ToString("yyyy-MM-dd")),
        new MySqlParameter("@endDate", endDate.ToString("yyyy-MM-dd"))
    };

            if (!string.IsNullOrEmpty(status))
            {
                query += " AND a.status = @status";
                paramList.Add(new MySqlParameter("@status", status));
            }

            if (!string.IsNullOrEmpty(doctorId))
            {
                query += " AND a.doctor_id = @doctorId";
                paramList.Add(new MySqlParameter("@doctorId", doctorId));
            }

            query += " ORDER BY a.appointment_date, a.time_slot";

            return GetData(query, paramList.ToArray());
        }

        public static DataTable GetDailySummaryReport(DateTime startDate, DateTime endDate,
                                                       string status = "", string doctorId = "")
        {
            string query = @"
        SELECT 
            DATE(a.appointment_date) AS 'Date',
            COUNT(*) AS 'Total Appointments',
            SUM(CASE WHEN a.status = 'Scheduled' THEN 1 ELSE 0 END) AS 'Scheduled',
            SUM(CASE WHEN a.status = 'Confirmed' THEN 1 ELSE 0 END) AS 'Confirmed',
            SUM(CASE WHEN a.status = 'Completed' THEN 1 ELSE 0 END) AS 'Completed',
            SUM(CASE WHEN a.status = 'Cancelled' THEN 1 ELSE 0 END) AS 'Cancelled',
            SUM(CASE WHEN a.status = 'No-Show' THEN 1 ELSE 0 END) AS 'No-Show'
        FROM Appointments a
        WHERE a.appointment_date BETWEEN @startDate AND @endDate";

            var paramList = new System.Collections.Generic.List<MySqlParameter>
    {
        new MySqlParameter("@startDate", startDate.ToString("yyyy-MM-dd")),
        new MySqlParameter("@endDate", endDate.ToString("yyyy-MM-dd"))
    };

            if (!string.IsNullOrEmpty(status))
            {
                query += " AND a.status = @status";
                paramList.Add(new MySqlParameter("@status", status));
            }

            if (!string.IsNullOrEmpty(doctorId))
            {
                query += " AND a.doctor_id = @doctorId";
                paramList.Add(new MySqlParameter("@doctorId", doctorId));
            }

            query += " GROUP BY DATE(a.appointment_date) ORDER BY Date";

            return GetData(query, paramList.ToArray());
        }

        public static DataTable GetWeeklySummaryReport(DateTime startDate, DateTime endDate,
                                                        string status = "", string doctorId = "")
        {
            string query = @"
        SELECT 
            CONCAT('Week ', WEEK(a.appointment_date), ' - ', YEAR(a.appointment_date)) AS 'Week',
            MIN(DATE(a.appointment_date)) AS 'Start Date',
            MAX(DATE(a.appointment_date)) AS 'End Date',
            COUNT(*) AS 'Total Appointments',
            SUM(CASE WHEN a.status = 'Completed' THEN 1 ELSE 0 END) AS 'Completed',
            SUM(CASE WHEN a.status = 'Cancelled' THEN 1 ELSE 0 END) AS 'Cancelled'
        FROM Appointments a
        WHERE a.appointment_date BETWEEN @startDate AND @endDate";

            var paramList = new System.Collections.Generic.List<MySqlParameter>
    {
        new MySqlParameter("@startDate", startDate.ToString("yyyy-MM-dd")),
        new MySqlParameter("@endDate", endDate.ToString("yyyy-MM-dd"))
    };

            if (!string.IsNullOrEmpty(status))
            {
                query += " AND a.status = @status";
                paramList.Add(new MySqlParameter("@status", status));
            }

            if (!string.IsNullOrEmpty(doctorId))
            {
                query += " AND a.doctor_id = @doctorId";
                paramList.Add(new MySqlParameter("@doctorId", doctorId));
            }

            query += " GROUP BY YEAR(a.appointment_date), WEEK(a.appointment_date) " +
                     "ORDER BY YEAR(a.appointment_date), WEEK(a.appointment_date)";

            return GetData(query, paramList.ToArray());
        }
        public static DataTable GetVisitsForComboBox()
        {
            try
            {
                string query = @"SELECT 
            v.visit_id,
            CONCAT(v.visit_id, ' - ', p.name, ' (', DATE_FORMAT(v.date_of_visit, '%Y-%m-%d'), ')') AS display_text
            FROM Visits v
            JOIN Patients p ON v.patient_id = p.patient_id
            ORDER BY v.date_of_visit DESC
            LIMIT 100";

                return GetData(query);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading visits for combo box: " + ex.Message);
                return new DataTable();
            }
        }


        // Get only Visit IDs for combo box (no extra text)
        public static DataTable GetVisitIdsForComboBox()
        {
            try
            {
                string query = @"SELECT visit_id 
                        FROM Visits 
                        ORDER BY date_of_visit DESC 
                        LIMIT 100";

                return GetData(query);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading visit IDs: " + ex.Message);
                return new DataTable();
            }
        }

        // Keep this method as is - already provided earlier
        public static DataTable GetVisitById(string visitId)
        {
            try
            {
                string query = @"SELECT 
            v.*,
            p.name AS patient_name,
            d.name AS doctor_name
            FROM Visits v
            JOIN Patients p ON v.patient_id = p.patient_id
            JOIN Doctors d ON v.doctor_id = d.doctor_id
            WHERE v.visit_id = @id";

                MySqlParameter[] parameters = {
            new MySqlParameter("@id", visitId)
        };

                return GetData(query, parameters);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error getting visit by ID: " + ex.Message);
                return new DataTable();
            }
        }
        public static DataTable GetMonthlySummaryReport(DateTime startDate, DateTime endDate,
                                                         string status = "", string doctorId = "")
        {
            string query = @"
        SELECT 
            DATE_FORMAT(a.appointment_date, '%Y-%m') AS 'Month',
            COUNT(*) AS 'Total Appointments',
            SUM(CASE WHEN a.status = 'Scheduled' THEN 1 ELSE 0 END) AS 'Scheduled',
            SUM(CASE WHEN a.status = 'Confirmed' THEN 1 ELSE 0 END) AS 'Confirmed',
            SUM(CASE WHEN a.status = 'Completed' THEN 1 ELSE 0 END) AS 'Completed',
            SUM(CASE WHEN a.status = 'Cancelled' THEN 1 ELSE 0 END) AS 'Cancelled',
            SUM(CASE WHEN a.status = 'No-Show' THEN 1 ELSE 0 END) AS 'No-Show'
        FROM Appointments a
        WHERE a.appointment_date BETWEEN @startDate AND @endDate";

            var paramList = new System.Collections.Generic.List<MySqlParameter>
    {
        new MySqlParameter("@startDate", startDate.ToString("yyyy-MM-dd")),
        new MySqlParameter("@endDate", endDate.ToString("yyyy-MM-dd"))
    };

            if (!string.IsNullOrEmpty(status))
            {
                query += " AND a.status = @status";
                paramList.Add(new MySqlParameter("@status", status));
            }

            if (!string.IsNullOrEmpty(doctorId))
            {
                query += " AND a.doctor_id = @doctorId";
                paramList.Add(new MySqlParameter("@doctorId", doctorId));
            }

            query += " GROUP BY DATE_FORMAT(a.appointment_date, '%Y-%m') ORDER BY Month";

            return GetData(query, paramList.ToArray());
        }

        public static DataTable GetDoctorSummaryReport(DateTime startDate, DateTime endDate,
                                                        string status = "", string doctorId = "")
        {
            string query = @"
        SELECT 
            d.name AS 'Doctor Name',
            d.specialty AS 'Specialization',
            COUNT(*) AS 'Total Appointments',
            SUM(CASE WHEN a.status = 'Completed' THEN 1 ELSE 0 END) AS 'Completed',
            SUM(CASE WHEN a.status = 'Cancelled' THEN 1 ELSE 0 END) AS 'Cancelled',
            SUM(CASE WHEN a.status = 'No-Show' THEN 1 ELSE 0 END) AS 'No-Show',
            ROUND(SUM(CASE WHEN a.status = 'Completed' THEN 1 ELSE 0 END) * 100.0 / COUNT(*), 2) AS 'Completion Rate %'
        FROM Appointments a
        JOIN Doctors d ON a.doctor_id = d.doctor_id
        WHERE a.appointment_date BETWEEN @startDate AND @endDate";

            var paramList = new System.Collections.Generic.List<MySqlParameter>
    {
        new MySqlParameter("@startDate", startDate.ToString("yyyy-MM-dd")),
        new MySqlParameter("@endDate", endDate.ToString("yyyy-MM-dd"))
    };

            if (!string.IsNullOrEmpty(status))
            {
                query += " AND a.status = @status";
                paramList.Add(new MySqlParameter("@status", status));
            }

            if (!string.IsNullOrEmpty(doctorId))
            {
                query += " AND a.doctor_id = @doctorId";
                paramList.Add(new MySqlParameter("@doctorId", doctorId));
            }

            query += " GROUP BY d.doctor_id, d.name, d.specialty ORDER BY COUNT(*) DESC";

            return GetData(query, paramList.ToArray());
        }

        public static DataTable GetStatusSummaryReport(DateTime startDate, DateTime endDate,
                                                        string status = "", string doctorId = "")
        {
            string query = @"
        SELECT 
            a.status AS 'Status',
            COUNT(*) AS 'Count',
            ROUND(COUNT(*) * 100.0 / (
                SELECT COUNT(*) FROM Appointments 
                WHERE appointment_date BETWEEN @startDate AND @endDate";

            if (!string.IsNullOrEmpty(doctorId))
            {
                query += " AND doctor_id = @doctorId";
            }

            query += @"
            ), 2) AS 'Percentage %'
        FROM Appointments a
        WHERE a.appointment_date BETWEEN @startDate AND @endDate";

            var paramList = new System.Collections.Generic.List<MySqlParameter>
    {
        new MySqlParameter("@startDate", startDate.ToString("yyyy-MM-dd")),
        new MySqlParameter("@endDate", endDate.ToString("yyyy-MM-dd"))
    };

            if (!string.IsNullOrEmpty(status))
            {
                query += " AND a.status = @status";
                paramList.Add(new MySqlParameter("@status", status));
            }

            if (!string.IsNullOrEmpty(doctorId))
            {
                query += " AND a.doctor_id = @doctorId";
                paramList.Add(new MySqlParameter("@doctorId", doctorId));
            }

            query += " GROUP BY a.status ORDER BY COUNT(*) DESC";

            return GetData(query, paramList.ToArray());
        }

        public static DataTable GetAppointmentStatistics(DateTime startDate, DateTime endDate,
                                                          string status = "", string doctorId = "")
        {
            string query = @"
        SELECT 
            COUNT(*) AS Total,
            SUM(CASE WHEN status = 'Completed' THEN 1 ELSE 0 END) AS Completed,
            SUM(CASE WHEN status = 'Cancelled' THEN 1 ELSE 0 END) AS Cancelled,
            SUM(CASE WHEN status = 'No-Show' THEN 1 ELSE 0 END) AS NoShow
        FROM Appointments
        WHERE appointment_date BETWEEN @startDate AND @endDate";

            var paramList = new System.Collections.Generic.List<MySqlParameter>
    {
        new MySqlParameter("@startDate", startDate.ToString("yyyy-MM-dd")),
        new MySqlParameter("@endDate", endDate.ToString("yyyy-MM-dd"))
    };

            if (!string.IsNullOrEmpty(status))
            {
                query += " AND status = @status";
                paramList.Add(new MySqlParameter("@status", status));
            }

            if (!string.IsNullOrEmpty(doctorId))
            {
                query += " AND doctor_id = @doctorId";
                paramList.Add(new MySqlParameter("@doctorId", doctorId));
            }

            return GetData(query, paramList.ToArray());
        }
        public static string GeneratePrescriptionId()
        {
            try
            {
                string date = DateTime.Now.ToString("yyyyMMdd");
                string query = "SELECT prescription_id FROM Prescriptions WHERE prescription_id LIKE @pattern ORDER BY prescription_id DESC LIMIT 1";

                MySqlParameter[] parameters = {
            new MySqlParameter("@pattern", "PRE-" + date + "-%")
        };

                DataTable dt = GetData(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    string lastId = dt.Rows[0]["prescription_id"].ToString();
                    string[] parts = lastId.Split('-');
                    int counter = int.Parse(parts[2]) + 1;
                    return $"PRE-{date}-{counter:D3}";
                }
                else
                {
                    return $"PRE-{date}-001";
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error generating prescription ID: " + ex.Message);
            }
        }

        public static bool AddPrescription(string prescriptionId, string consultationId,
                                           DateTime prescriptionDate, DateTime validUntil,
                                           string doctorName, string licenseNumber,
                                           bool signatureRequired)
        {
            try
            {
                string query = @"INSERT INTO Prescriptions 
                        (prescription_id, consultation_id, prescription_date, 
                         valid_until, doctor_name, license_number, signature_required)
                        VALUES (@id, @consultationId, @prescriptionDate, 
                                @validUntil, @doctorName, @licenseNumber, @signatureRequired)";

                MySqlParameter[] parameters = {
            new MySqlParameter("@id", prescriptionId),
            new MySqlParameter("@consultationId", string.IsNullOrWhiteSpace(consultationId) ? (object)DBNull.Value : consultationId),
            new MySqlParameter("@prescriptionDate", prescriptionDate),
            new MySqlParameter("@validUntil", validUntil),
            new MySqlParameter("@doctorName", doctorName),
            new MySqlParameter("@licenseNumber", licenseNumber),
            new MySqlParameter("@signatureRequired", signatureRequired)
        };

                return ExecuteQuery(query, parameters);
            }
            catch (Exception ex)
            {
                throw new Exception("Error adding prescription: " + ex.Message);
            }
        }

        public static bool AddPrescriptionMedicine(string prescriptionId, string medicineName,
                                                  string dosage, int frequency, int duration,
                                                  int quantity, string instructions)
        {
            try
            {
                string query = @"INSERT INTO PrescriptionMedicines 
                        (prescription_id, medicine_name, dosage, frequency, 
                         duration, quantity, instructions)
                        VALUES (@prescriptionId, @medicineName, @dosage, 
                                @frequency, @duration, @quantity, @instructions)";

                MySqlParameter[] parameters = {
            new MySqlParameter("@prescriptionId", prescriptionId),
            new MySqlParameter("@medicineName", medicineName),
            new MySqlParameter("@dosage", dosage),
            new MySqlParameter("@frequency", frequency),
            new MySqlParameter("@duration", duration),
            new MySqlParameter("@quantity", quantity),
            new MySqlParameter("@instructions", instructions)
        };

                return ExecuteQuery(query, parameters);
            }
            catch (Exception ex)
            {
                throw new Exception("Error adding prescription medicine: " + ex.Message);
            }
        }
        // =================== PRESCRIPTION HELPER METHODS ===================


        public static bool MedicineExists(string medicineName)
        {
            try
            {
                string query = "SELECT COUNT(*) FROM Inventory WHERE MedicineName = @Name";
                MySqlParameter[] parameters = {
            new MySqlParameter("@Name", medicineName)
        };

                DataTable dt = GetData(query, parameters);
                return dt.Rows.Count > 0 && Convert.ToInt32(dt.Rows[0][0]) > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error checking medicine existence: " + ex.Message);
                return false;
            }
        }
        public static int GetMedicineStock(string medicineName)
        {
            try
            {
                string query = "SELECT StockQuantity FROM Inventory WHERE MedicineName = @Name";
                MySqlParameter[] parameters = {
            new MySqlParameter("@Name", medicineName)
        };

                DataTable dt = GetData(query, parameters);
                if (dt.Rows.Count > 0)
                {
                    return Convert.ToInt32(dt.Rows[0]["StockQuantity"]);
                }
                return 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error getting medicine stock: " + ex.Message);
                return 0;
            }
        }
        public static string GetMedicineDosageForm(string medicineName)
        {
            try
            {
                string query = "SELECT DosageForm FROM Inventory WHERE MedicineName = @Name";
                MySqlParameter[] parameters = {
            new MySqlParameter("@Name", medicineName)
        };

                DataTable dt = GetData(query, parameters);
                return dt.Rows.Count > 0 ? dt.Rows[0]["DosageForm"].ToString() : "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error getting dosage form: " + ex.Message);
                return "";
            }
        }

        public static DataRow GetMedicineByName(string medicineName)
        {
            try
            {
                string query = "SELECT * FROM Inventory WHERE MedicineName = @Name";
                MySqlParameter[] parameters = {
            new MySqlParameter("@Name", medicineName)
        };

                DataTable dt = GetData(query, parameters);
                return dt.Rows.Count > 0 ? dt.Rows[0] : null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error getting medicine by name: " + ex.Message);
                return null;
            }
        }

        // Save prescription header
        public static bool AddPrescriptionHeader(PrescriptionHeader header)
        {
            try
            {
                string query = @"INSERT INTO Prescriptions 
                (PrescriptionID, ConsultationID, Date, ValidUntil, DoctorName, LicenseNumber, SignatureRequired)
                 VALUES (@ID, @ConsultationID, @Date, @ValidUntil, @Doctor, @License, @Signature)";

                MySqlParameter[] parameters = {
            new MySqlParameter("@ID", header.PrescriptionID),
            new MySqlParameter("@ConsultationID", header.ConsultationID ?? (object)DBNull.Value),
            new MySqlParameter("@Date", header.Date),
            new MySqlParameter("@ValidUntil", header.ValidUntil),
            new MySqlParameter("@Doctor", header.DoctorName),
            new MySqlParameter("@License", header.LicenseNumber ?? (object)DBNull.Value),
            new MySqlParameter("@Signature", header.SignatureRequired)
        };

                return ExecuteQuery(query, parameters);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving prescription header: " + ex.Message);
                return false;
            }
        }

        // Save each prescribed medicine
        public static bool AddPrescriptionMedicine(PrescriptionMedicine med)
        {
            try
            {
                string query = @"INSERT INTO PrescriptionMedicines 
                (PrescriptionID, MedicineName, Dosage, Frequency, Duration, Quantity, Instructions)
                 VALUES (@PresID, @Name, @Dosage, @Freq, @Dur, @Qty, @Instr)";

                MySqlParameter[] parameters = {
            new MySqlParameter("@PresID", med.PrescriptionID),
            new MySqlParameter("@Name", med.MedicineName),
            new MySqlParameter("@Dosage", med.Dosage ?? (object)DBNull.Value),
            new MySqlParameter("@Freq", med.Frequency),
            new MySqlParameter("@Dur", med.Duration),
            new MySqlParameter("@Qty", med.Quantity),
            new MySqlParameter("@Instr", med.Instructions ?? (object)DBNull.Value)
        };

                return ExecuteQuery(query, parameters);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving prescription medicine: " + ex.Message);
                return false;
            }
        }

        // Deduct or add to stock
        public static bool AdjustMedicineStockByName(string medicineName, int adjustment)
        {
            try
            {
                string query = "UPDATE Inventory SET StockQuantity = StockQuantity + @Adjust WHERE MedicineName = @Name";

                MySqlParameter[] parameters = {
            new MySqlParameter("@Adjust", adjustment),
            new MySqlParameter("@Name", medicineName)
        };

                return ExecuteQuery(query, parameters);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adjusting stock: " + ex.Message);
                return false;
            }
        }

        // Get doctors for combo box
        public static DataTable GetDoctorsForComboBox()
        {
            try
            {
                // Remove the WHERE is_active = 1 condition
                string query = "SELECT doctor_id, name FROM Doctors ORDER BY name";
                return GetData(query);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading doctors: " + ex.Message);
                return new DataTable();
            }
        }

        // Check if prescription ID already exists
        public static bool PrescriptionIdExists(string prescriptionId)
        {
            try
            {
                string query = "SELECT COUNT(*) FROM Prescriptions WHERE PrescriptionID = @ID";
                MySqlParameter[] parameters = {
            new MySqlParameter("@ID", prescriptionId)
        };

                DataTable dt = GetData(query, parameters);
                return dt.Rows.Count > 0 && Convert.ToInt32(dt.Rows[0][0]) > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error checking prescription ID: " + ex.Message);
                return false;
            }
        }

        // Get prescription by ID
        public static DataTable GetPrescriptionById(string prescriptionId)
        {
            try
            {
                string query = @"SELECT p.*, pm.* 
                       FROM Prescriptions p
                       LEFT JOIN PrescriptionMedicines pm ON p.PrescriptionID = pm.PrescriptionID
                       WHERE p.PrescriptionID = @ID";

                MySqlParameter[] parameters = {
            new MySqlParameter("@ID", prescriptionId)
        };

                return GetData(query, parameters);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error getting prescription: " + ex.Message);
                return new DataTable();
            }
        }
        // ==================== INVENTORY METHODS ====================

        public static bool AddInventoryMedicine(InventoryMedicine medicine)
        {
            try
            {
                string query = @"INSERT INTO Inventory 
                (MedicineName, Category, DosageForm, UnitPrice, StockQuantity, ReorderLevel, ExpiryDate, Supplier, Description)
                VALUES (@Name, @Category, @DosageForm, @UnitPrice, @StockQty, @ReorderLevel, @ExpiryDate, @Supplier, @Description)";

                MySqlParameter[] parameters = {
            new MySqlParameter("@Name", medicine.MedicineName),
            new MySqlParameter("@Category", medicine.Category ?? (object)DBNull.Value),
            new MySqlParameter("@DosageForm", medicine.DosageForm),
            new MySqlParameter("@UnitPrice", medicine.UnitPrice),
            new MySqlParameter("@StockQty", medicine.StockQuantity),
            new MySqlParameter("@ReorderLevel", medicine.ReorderLevel),
            new MySqlParameter("@ExpiryDate", medicine.ExpiryDate),
            new MySqlParameter("@Supplier", medicine.Supplier ?? (object)DBNull.Value),
            new MySqlParameter("@Description", medicine.Description ?? (object)DBNull.Value)
        };

                return ExecuteQuery(query, parameters);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding inventory medicine: " + ex.Message);
                return false;
            }
        }

        public static DataTable GetInventoryDataTable()
        {
            try
            {
                string query = "SELECT * FROM Inventory ORDER BY MedicineName";
                return GetData(query);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading inventory: " + ex.Message);
                return new DataTable();
            }
        }

        public static DataTable SearchInventory(string searchTerm)
        {
            try
            {
                string query = @"SELECT * FROM Inventory 
                       WHERE MedicineName LIKE @Search 
                          OR Category LIKE @Search 
                          OR Supplier LIKE @Search
                       ORDER BY MedicineName";

                MySqlParameter[] parameters = {
            new MySqlParameter("@Search", $"%{searchTerm}%")
        };

                return GetData(query, parameters);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching inventory: " + ex.Message);
                return new DataTable();
            }
        }

        public static bool DeleteMedicineById(string medicineId)
        {
            try
            {
                string query = "DELETE FROM Inventory WHERE MedicineID = @ID";
                MySqlParameter[] parameters = {
            new MySqlParameter("@ID", medicineId)
        };

                return ExecuteQuery(query, parameters);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting medicine: " + ex.Message);
                return false;
            }
        }
        public static string GenerateConsultationId()
        {
            try
            {
                string date = DateTime.Now.ToString("yyyyMMdd");
                string query = "SELECT consultation_id FROM Consultations WHERE consultation_id LIKE @pattern ORDER BY consultation_id DESC LIMIT 1";

                MySqlParameter[] parameters = {
            new MySqlParameter("@pattern", "CON-" + date + "-%")
        };

                DataTable dt = GetData(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    string lastId = dt.Rows[0]["consultation_id"].ToString();
                    string[] parts = lastId.Split('-');
                    int counter = int.Parse(parts[2]) + 1;
                    return $"CON-{date}-{counter:D3}";
                }
                return $"CON-{date}-001";
            }
            catch
            {
                return $"CON-{DateTime.Now:yyyyMMdd}-001";
            }
        }

        public static bool AddConsultation(string consultationId, string patientId, string doctorId,
                                           DateTime consultationDate, string diagnosis, string treatment, string notes)
        {
            string query = @"INSERT INTO Consultations 
            (consultation_id, patient_id, doctor_id, consultation_date, diagnosis, treatment, notes)
            VALUES (@id, @patientId, @doctorId, @date, @diagnosis, @treatment, @notes)";

            MySqlParameter[] parameters = {
        new MySqlParameter("@id", consultationId),
        new MySqlParameter("@patientId", patientId),
        new MySqlParameter("@doctorId", doctorId),
        new MySqlParameter("@date", consultationDate),
        new MySqlParameter("@diagnosis", diagnosis),
        new MySqlParameter("@treatment", treatment),
        new MySqlParameter("@notes", notes ?? (object)DBNull.Value)
    };

            return ExecuteQuery(query, parameters);
        }

        public static bool UpdateConsultation(string consultationId, string patientId, string doctorId,
                                              DateTime consultationDate, string diagnosis, string treatment, string notes)
        {
            string query = @"UPDATE Consultations SET 
            patient_id=@patientId, doctor_id=@doctorId, consultation_date=@date,
            diagnosis=@diagnosis, treatment=@treatment, notes=@notes
            WHERE consultation_id=@id";

            MySqlParameter[] parameters = {
        new MySqlParameter("@id", consultationId),
        new MySqlParameter("@patientId", patientId),
        new MySqlParameter("@doctorId", doctorId),
        new MySqlParameter("@date", consultationDate),
        new MySqlParameter("@diagnosis", diagnosis),
        new MySqlParameter("@treatment", treatment),
        new MySqlParameter("@notes", notes ?? (object)DBNull.Value)
    };

            return ExecuteQuery(query, parameters);
        }

        public static bool DeleteConsultation(string consultationId)
        {
            string query = "DELETE FROM Consultations WHERE consultation_id=@id";
            return ExecuteQuery(query, new MySqlParameter[] { new MySqlParameter("@id", consultationId) });
        }

        public static DataTable SearchConsultations(string keyword)
        {
            string query = @"SELECT 
        c.consultation_id AS 'Consultation ID',
        p.name AS 'Patient Name',
        d.name AS 'Doctor Name',
        c.consultation_date AS 'Date',
        c.diagnosis AS 'Diagnosis',
        c.treatment AS 'Treatment'
        FROM Consultations c
        JOIN Patients p ON c.patient_id = p.patient_id
        JOIN Doctors d ON c.doctor_id = d.doctor_id
        WHERE c.consultation_id LIKE @keyword 
        OR p.name LIKE @keyword 
        OR d.name LIKE @keyword
        ORDER BY c.consultation_date DESC";

            MySqlParameter[] parameters = {
        new MySqlParameter("@keyword", "%" + keyword + "%")
    };

            return GetData(query, parameters);
        }

        public static DataTable GetAllConsultations()
        {
            string query = @"SELECT 
        c.consultation_id AS 'Consultation ID',
        c.patient_id AS 'Patient ID',
        p.name AS 'Patient Name',
        c.doctor_id AS 'Doctor ID',
        d.name AS 'Doctor Name',
        c.consultation_date AS 'Date',
        c.diagnosis AS 'Diagnosis',
        c.treatment AS 'Treatment'
        FROM Consultations c
        JOIN Patients p ON c.patient_id = p.patient_id
        JOIN Doctors d ON c.doctor_id = d.doctor_id
        ORDER BY c.consultation_date DESC";

            return GetData(query);
        }
        public static DataTable GetPrescriptionIdsForComboBox()
        {
            try
            {
                string query = @"SELECT DISTINCT prescription_id 
                        FROM Prescriptions 
                        ORDER BY date DESC 
                        LIMIT 200";

                return GetData(query);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading prescription IDs: " + ex.Message);
                return new DataTable();
            }
        }

        public static DataTable GetPrescriptionDetailsForPrint(string prescriptionId)
        {
            try
            {
                string query = @"
            SELECT 
                p.prescription_id,
                p.consultation_id,
                p.date,
                p.valid_until,
                p.doctor_name,
                p.doctor_id,
                p.license_number,
                p.signature_required,
                pm.medicine_name,
                pm.dosage,
                pm.frequency,
                pm.duration,
                pm.quantity,
                pm.instructions,
                COALESCE(
                    (SELECT name FROM Patients pat 
                     JOIN Visits v ON pat.patient_id = v.patient_id 
                     WHERE v.visit_id = p.consultation_id LIMIT 1), 
                    ''
                ) as patient_name,
                COALESCE(
                    (SELECT diagnosis FROM Visits 
                     WHERE visit_id = p.consultation_id LIMIT 1), 
                    ''
                ) as diagnosis,
                COALESCE(
                    (SELECT treatment FROM Visits 
                     WHERE visit_id = p.consultation_id LIMIT 1), 
                    ''
                ) as treatment
            FROM Prescriptions p
            LEFT JOIN PrescriptionMedicines pm ON p.prescription_id = pm.prescription_id
            WHERE p.prescription_id = @prescriptionId
            ORDER BY pm.medicine_name";

                MySqlParameter[] parameters = {
            new MySqlParameter("@prescriptionId", prescriptionId)
        };

                return GetData(query, parameters);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error getting prescription details: " + ex.Message);
                return new DataTable();
            }
        }

        public static DataTable GetConsultationById(string consultationId)
        {
            string query = @"SELECT 
        c.*,
        p.name AS patient_name,
        d.name AS doctor_name
        FROM Consultations c
        JOIN Patients p ON c.patient_id = p.patient_id
        JOIN Doctors d ON c.doctor_id = d.doctor_id
        WHERE c.consultation_id = @id";

            MySqlParameter[] parameters = {
        new MySqlParameter("@id", consultationId)
    };

            return GetData(query, parameters);
        }

        public static DataTable GetConsultationsForComboBox()
        {
            string query = @"SELECT 
        c.consultation_id,
        CONCAT(c.consultation_id, ' - ', p.name, ' (', DATE_FORMAT(c.consultation_date, '%Y-%m-%d'), ')') AS display_text
        FROM Consultations c
        JOIN Patients p ON c.patient_id = p.patient_id
        ORDER BY c.consultation_date DESC
        LIMIT 100";

            return GetData(query);
        }


        public class PrescriptionHeader
        {
            public string PrescriptionID { get; set; }
            public string ConsultationID { get; set; }
            public DateTime Date { get; set; }
            public DateTime ValidUntil { get; set; }
            public string DoctorName { get; set; }
            public string LicenseNumber { get; set; }
            public bool SignatureRequired { get; set; }
        }

        public class PrescriptionMedicine
        {
            public string PrescriptionID { get; set; }
            public string MedicineName { get; set; }
            public string Dosage { get; set; }
            public int Frequency { get; set; }
            public int Duration { get; set; }
            public int Quantity { get; set; }
            public string Instructions { get; set; }
        }

        public class InventoryMedicine
        {
            public string MedicineID { get; set; }
            public string MedicineName { get; set; }
            public string Category { get; set; }
            public string DosageForm { get; set; }
            public decimal UnitPrice { get; set; }
            public int StockQuantity { get; set; }
            public int ReorderLevel { get; set; }
            public DateTime ExpiryDate { get; set; }
            public string Supplier { get; set; }
            public string Description { get; set; }
        }
    }

}
