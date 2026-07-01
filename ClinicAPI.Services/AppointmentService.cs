using ClinicAPI.Data.Interfaces;
using ClinicAPI.Models;

namespace ClinicAPI.Services
{
    public class AppointmentService
    {
       private IAppointmentRepository  repository;
       private IDoctorRepository dRepository;
       private IPatientRepository pRepository;
       public AppointmentService(IAppointmentRepository appointmentRepository,IDoctorRepository doctorRepository, IPatientRepository patientRepository)
        {
            repository = appointmentRepository;
            dRepository = doctorRepository;
            pRepository = patientRepository;
        }

        public Appointment AddAppointment(Appointment appointment)
        {
            if (string.IsNullOrWhiteSpace(appointment.Note))
            {
                Console.WriteLine("Note should not be empty.");
                return null;
            }
            if(appointment.AppointmentDate<DateTime.Now)
            {
                Console.WriteLine("Donot use past dates.");
                return null;  
            }
            Doctor d = dRepository.GetDoctorById(appointment.DoctorId);
            if (d == null)
            {
                Console.WriteLine("Assigned Doctor should not be empty.");
                return null;   
            }
            Patient p = pRepository.GetPatientById(appointment.PatientId);
            if(p == null)
            {
                Console.WriteLine("Assigned Patient should not be empty.");
                return null;  
            }
           
           return repository.AddAppointment(appointment);
        }
        public void DeleteAppointment(int id)
        {
          repository.DeleteAppointment(id);
        }
        public Appointment UpdateAppointment(Appointment appointment)
        {
           return repository.UpdateAppointment(appointment);
        }
       public List<Appointment> GetAppointments()
        {
            return repository.GetAppointments();
        }
        public List<Appointment> GetAppointmentOfDoctor(int doctorId)
        {
            return repository.GetAppointmentOfDoctor(doctorId);
        }
        public List<Appointment> GetAppointmentOfPatient(int patientId)
        {
            return repository.GetAppointmentOfPatient(patientId);
        }
   
    }
    
}