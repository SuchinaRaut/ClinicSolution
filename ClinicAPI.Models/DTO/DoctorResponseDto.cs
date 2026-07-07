namespace ClinicAPI.Models.DTO;

public class DoctorResponseDto
{
    public int DoctorId { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public string Specialty { get; set; }
}