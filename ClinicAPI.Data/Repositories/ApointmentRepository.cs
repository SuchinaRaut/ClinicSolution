using ClinicAPI.Data.Interfaces;
using ClinicAPI.Models;

namespace ClinicAPI.Data.Repositories
{
    public class AppointmentRepository : IAppointmentRepository
    {
        private List<Appointment> appointments = [];
        private int id = 0;
        public Appointment AddAppointment(Appointment appointment)
        {
            Appointment a = new()
            {
              Id = id++,
              AppointmentStatus = appointment.AppointmentStatus,
              AppointmentDate = appointment.AppointmentDate,
              Note = appointment.Note,
              DoctorId = appointment.DoctorId,
              Doctor = appointment.Doctor,
              PatientId = appointment.PatientId,
              Patient = appointment.Patient
            };
            appointments.Add(a);
            return a;
        }

        public void DeleteAppointment(int id)
        {
            Appointment appointment = appointments.Find(a => a.Id == id);
            if (appointment == null)
            {
                Console.WriteLine("Appointment Not Found");
                return ;
            }
            appointments.Remove(appointment);
        }

        public List<Appointment> GetAppointmentOfDoctor(int doctorId)
        {
            List<Appointment> appointment = appointments.FindAll(a => a.DoctorId == doctorId);
            return appointment;
        }

        public List<Appointment> GetAppointmentOfPatient(int patientId)
        {
            List<Appointment> appointment = appointments.FindAll(a => a.PatientId == patientId);
            return appointment;
        }

        public List<Appointment> GetAppointments()
        {
            return appointments;
        }

        public Appointment UpdateAppointment(Appointment appointment)
        {
           Appointment a = appointments.Find(a => a.Id == appointment.Id);
           
           if(a == null)
            {
                Console.WriteLine("Appointment Not Found");
                return null;;
            }
            a.AppointmentDate = appointment.AppointmentDate;
            a.AppointmentStatus = appointment.AppointmentStatus;
            a.Note = appointment.Note;
            return a;
    }
}
}