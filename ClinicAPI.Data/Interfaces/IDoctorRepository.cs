using ClinicAPI.Models;

namespace ClinicAPI.Data.Interfaces
{
    public interface IDoctorRepository
    {
        List<Doctor> GetDoctors();
        Doctor GetDoctorById(int id);
        Doctor AddDoctor(Doctor doctor);
        void DeleteDoctor(int id);

    }
}