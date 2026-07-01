using ClinicAPI.Data.Interfaces;
using ClinicAPI.Models;

namespace ClinicAPI.Data.Repositories
{
    public class DoctorRepository : IDoctorRepository
    {
        private List<Doctor> Doctors = [];
        private int id = 0;
        public Doctor AddDoctor(Doctor doctor)
        {
            Doctor d = new(){
                DoctorId = id++,
                Name = doctor.Name,
                Email = doctor.Email,
                PasswordHash = doctor.PasswordHash,
                PhoneNumber = doctor.PhoneNumber,
                Specialty = doctor.Specialty
            };
            Doctors.Add(d);
            return d;
        }

        public void DeleteDoctor(int id)
        {
            Doctor d = Doctors.Find(a => a.DoctorId == id);
            if (d==null)
            {
                Console.WriteLine("No Doctors Found.");
                return;
            }
            Doctors.Remove(d);
        }

        public Doctor GetDoctorById(int id)
        {
           Doctor d1 = Doctors.Find(a => a.DoctorId == id);
            if (d1==null)
            {
                Console.WriteLine("No Doctors Found.");
                return null;
            }
            return d1;
        }

        public List<Doctor> GetDoctors()
        {
            return Doctors;
        }
    }
}