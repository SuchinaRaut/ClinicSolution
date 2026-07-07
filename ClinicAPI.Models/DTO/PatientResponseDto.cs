namespace ClinicAPI.Models.DTO;

public class PatientResponseDto
{
    public int PatientId { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
}