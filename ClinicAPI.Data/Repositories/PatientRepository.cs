using ClinicAPI.Data.Interfaces;
using ClinicAPI.Models;

namespace ClinicAPI.Data.Repositories
{
    public class PatientRepository : IPatientRepository
    {
        private List<Patient> patients = [];
        private int id = 0;
        public Patient AddPatient(Patient patient)
        {
            Patient p = new()
            {
                PatientId = id++,
                Name = patient.Name,
                Email = patient.Email,
                PhoneNumber = patient.PhoneNumber,
                PasswordHash = patient.PasswordHash,
                Appointments =  patient.Appointments
            };
            patients.Add(p);
            return p;
        }

        public void DeletePatient(int id)
        {
           Patient patient = patients.Find(p=>p.PatientId==id);
            if (patient == null)
            {
                Console.WriteLine("Patient Not Found");
                return;
            }
            patients.Remove(patient);
        }

        public Patient GetPatientById(int id)
        {
            Patient patient = patients.Find(p=>p.PatientId==id);
            if (patient == null)
            {
                Console.WriteLine("Patient Not Found");
                return null;
             }
             return patient;
        }

        public List<Patient> GetPatients()
        {
            return patients;
        }
    }
}