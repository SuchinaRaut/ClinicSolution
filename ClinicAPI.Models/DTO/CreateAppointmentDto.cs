namespace ClinicAPI.Models.DTO;

public class CreateAppointmentDto
{
    public DateTime AppointmentDate { get; set; }
    public string Note { get; set; }
    public int DoctorId { get; set; }
    public int PatientId { get; set; }
}