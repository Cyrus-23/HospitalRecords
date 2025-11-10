using System;

namespace Voltes
{
    // Patient Entity Class
    public class Patient
    {
        public string PatientId { get; set; }
        public string Name { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string ContactNumber { get; set; }


        public Patient(string patientId, string name, DateTime dateOfBirth, string contactNumber)
        {
            PatientId = patientId;
            Name = name;
            DateOfBirth = dateOfBirth;
            ContactNumber = contactNumber;
        }

        public string DisplayInfo()
        {
            int age = CalculateAge(DateOfBirth);
            return $"Patient ID: {PatientId}\n" +
                   $"Name: {Name}\n" +
                   $"Date of Birth: {DateOfBirth:yyyy-MM-dd}\n" +
                   $"Age: {age} years old\n" +
                   $"Contact Number: {ContactNumber}";
        }

        private int CalculateAge(DateTime birthDate)
        {
            int age = DateTime.Today.Year - birthDate.Year;
            if (birthDate.Date > DateTime.Today.AddYears(-age)) age--;
            return age;
        }

        public override string ToString()
        {
            return $"{PatientId} - {Name}";
        }
    }
}