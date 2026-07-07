using ClinicAPI.Data.Interfaces;
using ClinicAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicAPI.Data.EFRepository
{
     public class EFAppointmentRepository:IAppointmentRepository
    {
         private readonly AppDbContext dbContext;
         public EFAppointmentRepository(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public Appointment AddAppointment(Appointment appointment)
        {
           dbContext.Appointments.Add(appointment);
           dbContext.SaveChanges();
           return dbContext.Appointments.Include(a=>a.Doctor).Include(a=>a.Patient).FirstOrDefault(a=>a.Id==appointment.Id);
        }

        public void DeleteAppointment(int id)
        {
            Appointment appointment = dbContext.Appointments.Find(id);
            if(appointment == null)
            {
                Console.WriteLine("Appointment not found");
                return;   
            }
             dbContext.Appointments.Remove(appointment);
             dbContext.SaveChanges();
        }

        public List<Appointment> GetAppointmentOfDoctor(int doctorId)
        {
            return dbContext.Appointments.Include(a=>a.Doctor).Include(a=>a.Patient).Where(a=>a.DoctorId == doctorId).ToList();
        }

        public List<Appointment> GetAppointmentOfPatient(int patientId)
        {
            return dbContext.Appointments.Include(a=>a.Doctor).Include(a=>a.Patient).Where(a=>a.PatientId == patientId).ToList();
        }

        public List<Appointment> GetAppointments()
        {
           return dbContext.Appointments.Include(a=>a.Doctor).Include(a=>a.Patient).ToList();
        }

        public Appointment UpdateAppointment(Appointment appointment)
        {
            dbContext.Appointments.Update(appointment);
            dbContext.SaveChanges();
            return dbContext.Appointments.Include(a=>a.Doctor).Include(a=>a.Patient).FirstOrDefault(a=>a.Id == appointment.Id);
        }
    }
}