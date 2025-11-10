using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Voltes
{
    public class Visit
    {
        public string VisitId { get; set; }
        public string PatientId { get; set; }
        public string DoctorId { get; set; }
        public DateTime DateOfVisit { get; set; }
        public string Diagnosis { get; set; }
        public string Treatment { get; set; }

        // Optional: Store related objects
        public Patient Patient { get; set; }
        public Doctor Doctor { get; set; }

        public Visit() { }

        public Visit(string visitId, string patientId, string doctorId, DateTime dateOfVisit, string diagnosis, string treatment)
        {
            VisitId = visitId;
            PatientId = patientId;
            DoctorId = doctorId;
            DateOfVisit = dateOfVisit;
            Diagnosis = diagnosis;
            Treatment = treatment;
        }

        public string DisplayInfo()
        {
            string info = $"Visit ID: {VisitId}\n" +
                         $"Date of Visit: {DateOfVisit:yyyy-MM-dd}\n" +
                         $"Patient ID: {PatientId}";

            if (Patient != null)
            {
                info += $" ({Patient.Name})";
            }

            info += $"\nDoctor ID: {DoctorId}";

            if (Doctor != null)
            {
                info += $" (Dr. {Doctor.Name})";
            }

            info += $"\nDiagnosis: {Diagnosis}\n" +
                   $"Treatment: {Treatment}";

            return info;
        }

        public override string ToString()
        {
            return $"{VisitId} - {DateOfVisit:yyyy-MM-dd}";
        }
    }
}
