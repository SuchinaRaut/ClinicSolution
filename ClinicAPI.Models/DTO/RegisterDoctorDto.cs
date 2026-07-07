namespace ClinicAPI.Models.DTO;
public class RegisterDoctorDto
{
    public string Name { get; set; }
    public string Email { get; set; }
    public string Password { get; set; } 
    public string PhoneNumber { get; set; }
    public string Specialty { get; set; }
}