using ClinicAPI.Data.Interfaces;
using ClinicAPI.Models;

namespace ClinicAPI.Services
{
    public class DoctorService
    {
        private IDoctorRepository repository;
        public DoctorService(IDoctorRepository doctorRepository)
        {
            repository = doctorRepository;
        }
        public Doctor AddDoctor(Doctor doctor)
        {
            if (string.IsNullOrWhiteSpace(doctor.Name))
            {
                Console.WriteLine("Name should not be empty.");
                return null;
            }
            else if (doctor.PasswordHash.Length < 8)
            {
                Console.WriteLine("Password must be 8 char long");
                return null; 
            }
            else if (string.IsNullOrWhiteSpace(doctor.Specialty))
            {
                Console.WriteLine("Specialty should not be empty.");
                return null;
            }
            else if (doctor.PhoneNumber.Length < 10)
            {
                Console.WriteLine("Phone number must be 10 char long");
                return null; 
            }
           return repository.AddDoctor(doctor);
        }

       public List<Doctor> GetDoctors()
        {
           return repository.GetDoctors(); 
        }
       public Doctor GetDoctorById(int id)
        {
            return repository.GetDoctorById(id);
        }
        
        public void DeleteDoctor(int id)
        {
            repository.DeleteDoctor(id);
            
        }
    }
    
}