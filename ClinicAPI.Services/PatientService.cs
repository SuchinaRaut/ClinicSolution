
using ClinicAPI.Data.Interfaces;
using ClinicAPI.Models;

namespace ClinicAPI.Services
{
    public class PatientService
    {
        private IPatientRepository repository;
        public PatientService(IPatientRepository patientRepository)
        {
            repository = patientRepository;
        }
        public Patient AddPatient(Patient patient)
        {
            if (string.IsNullOrWhiteSpace(patient.Name))
            {
                Console.WriteLine("Name should not be empty.");
                return null;
            }
            else if (patient.PasswordHash.Length < 8)
            {
                Console.WriteLine("Password must be 8 char long");
                return null; 
            }
            else if (string.IsNullOrWhiteSpace(patient.Email))
            {
                Console.WriteLine("=Email should not be empty.");
                return null;
            }
            else if (patient.PhoneNumber.Length < 10)
            {
                Console.WriteLine("Phone number must be 10 char long");
                return null; 
            }
           return repository.AddPatient(patient);
        }

       public List<Patient> GetPatients()
        {
           return repository.GetPatients(); 
        }
       public Patient GetPatientById(int id)
        {
            return repository.GetPatientById(id);
        }
        
        public void DeletePatient(int id)
        {
            repository.DeletePatient(id);
            
        }
    }
    
}