using ClinicAPI.Data.Interfaces;
using ClinicAPI.Models;

namespace ClinicAPI.Data.EFRepository
{
    public class EFPatientRepository : IPatientRepository
    {
         private readonly AppDbContext dbContext;
         public EFPatientRepository(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public Patient AddPatient(Patient patient)
        {
           dbContext.Patients.Add(patient);
           dbContext.SaveChanges();
           return patient;
        }

        public void DeletePatient(int id)
        {
           Patient p = dbContext.Patients.Find(id);
            if (p == null)
            {
                Console.WriteLine("Patient not found");
                return;
            }
            dbContext.Patients.Remove(p);
            dbContext.SaveChanges();
        }

        public Patient GetPatientById(int id)
        {
            return dbContext.Patients.Find(id);
        }

        public List<Patient> GetPatients()
        {
            return dbContext.Patients.ToList();
        }
    }
}