using System;

namespace Voltes
{
    public class Doctor
    {
        public string DoctorId { get; set; }
        public string Name { get; set; }
        public string Specialty { get; set; }

        public Doctor() { }

        public Doctor(string doctorId, string name, string specialty)
        {
            DoctorId = doctorId;
            Name = name;
            Specialty = specialty;
        }

        public string DisplayInfo()
        {
            return $"Doctor ID: {DoctorId}\n" +
                   $"Name: Dr. {Name}\n" +
                   $"Specialty: {Specialty}";
        }

        public override string ToString()
        {
            return $"{DoctorId} - Dr. {Name} ({Specialty})";
        }
    }

}
