using ClinicAPI.Models;

namespace ClinicAPI.Data.Interfaces
{
    public interface IPatientRepository
    {
        List<Patient> GetPatients();
        Patient GetPatientById(int id);
        Patient AddPatient(Patient patient);
        void DeletePatient(int id);
    }
}