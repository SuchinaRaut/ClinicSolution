using ClinicAPI.Models;

namespace ClinicAPI.Data.Interfaces
{
    public interface IAppointmentRepository
    {
        Appointment AddAppointment(Appointment appointment);
        void DeleteAppointment(int id);
        Appointment UpdateAppointment(Appointment appointment);
        List<Appointment> GetAppointments();
        List<Appointment> GetAppointmentOfDoctor(int doctorId);
        List<Appointment> GetAppointmentOfPatient(int patientId);
    }
}