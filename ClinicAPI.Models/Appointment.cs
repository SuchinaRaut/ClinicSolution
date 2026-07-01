namespace ClinicAPI.Models
{
    public class Appointment
    {
        public int Id {get;set;}
        public DateTime AppointmentDate {get;set;}
        public AppointmentStatus AppointmentStatus {get;set;} = AppointmentStatus.Pending;
        public string Note {get;set;}

        public int DoctorId {get;set;}
        public Doctor Doctor {get;set;}

        public int PatientId {get;set;}
        public Patient Patient {get;set;}
    }
}