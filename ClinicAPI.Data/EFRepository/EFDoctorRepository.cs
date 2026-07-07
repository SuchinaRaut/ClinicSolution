using ClinicAPI.Data.Interfaces;
using ClinicAPI.Models;

namespace ClinicAPI.Data.EFRepository
{
    public class EFDoctorRepository : IDoctorRepository
    {
        private readonly AppDbContext dbContext;
        public EFDoctorRepository(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public Doctor AddDoctor(Doctor doctor)
        {
           dbContext.Doctors.Add(doctor);
           dbContext.SaveChanges();
           return doctor;
        }

        public void DeleteDoctor(int id)
        {
           Doctor d = dbContext.Doctors.Find(id);
           if(d == null)
            {
                Console.WriteLine("Doctor not found");
                return;
            }
            dbContext.Doctors.Remove(d);
             dbContext.SaveChanges();
        }

        public Doctor GetDoctorById(int id)
        {
            return dbContext.Doctors.Find(id);
        }

        public List<Doctor> GetDoctors()
        {
           return dbContext.Doctors.ToList();
        }
    }
}