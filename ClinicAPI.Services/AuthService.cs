using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;
using ClinicAPI.Data.Interfaces;
using ClinicAPI.Models;
using ClinicAPI.Models.DTO;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;

namespace ClinicAPI.Services
{
    public class AuthService
    {
        private readonly IDoctorRepository doctorRepository;
        private readonly IPatientRepository patientRepository;
        private readonly IConfiguration configuration;
        public AuthService(IDoctorRepository doctorRepository,IPatientRepository patientRepository,IConfiguration configuration)
        {
            this.doctorRepository = doctorRepository;
            this.patientRepository = patientRepository;
            this.configuration = configuration;
        }
        public Doctor RegisterDoctor(RegisterDoctorDto doctor)
        {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
             if (string.IsNullOrWhiteSpace(doctor.Name))
            {
                Console.WriteLine("Name should not be empty.");
                return null;
            }
            else if (doctor.Password.Length < 8)
            {
                Console.WriteLine("Password must be 8 char long");
                return null;
            }
            else if (!Regex.IsMatch(doctor.Email, pattern))
            {
                 Console.WriteLine("Invalid email format.");
                 return null;
            }
            else if (string.IsNullOrWhiteSpace(doctor.Specialty))
            {
                Console.WriteLine("Specialty should not be empty.");
                return null;
            }
            Doctor doctor1 = new()
            {
                Name = doctor.Name,
                Email = doctor.Email,
                PhoneNumber = doctor.PhoneNumber,
                Specialty = doctor.Specialty,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(doctor.Password)
            };
            
            return doctorRepository.AddDoctor(doctor1);
        }

         public Patient RegisterPatient(RegisterPatientDto dto)
         {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
             if (string.IsNullOrWhiteSpace(dto.Name))
            {
                Console.WriteLine("Name should not be empty.");
                return null;
            }
            else if (dto.Password.Length < 8)
            {
                Console.WriteLine("Password must be 8 char long");
                return null;
            }
            else if (!Regex.IsMatch(dto.Email, pattern))
            {
                 Console.WriteLine("Invalid email format.");
                 return null;
            }
            Patient p1 = new()
            {
                Name = dto.Name,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
            };
            
            return patientRepository.AddPatient(p1);
        }

        public string Login(LoginDto dto)
        {
             Doctor d = doctorRepository.GetDoctors().FirstOrDefault(d=>d.Email == dto.Email);
             if(d != null && BCrypt.Net.BCrypt.Verify(dto.Password,d.PasswordHash))
             {
                return GenerateToken(d.Name,d.Email,"Doctor");
             }
            Patient p = patientRepository.GetPatients().FirstOrDefault(p=>p.Email == dto.Email);
            if(p != null && BCrypt.Net.BCrypt.Verify(dto.Password,p.PasswordHash))
            {
                return GenerateToken(p.Name,p.Email,"Patient");
            }
            return null;
        }

        private string GenerateToken(string name,string email,string role)
        {
            var jwtSettings = configuration.GetSection("JwtSettings");
            var secretKey = jwtSettings["SecretKey"];
            var issuer = jwtSettings["Issuer"];
            var audience = jwtSettings["Audience"];

            var claims = new[]
            {
                new Claim(ClaimTypes.Name,name),
                new Claim(ClaimTypes.Email,email),
                new Claim(ClaimTypes.Role,role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var credentials = new SigningCredentials(key,SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer:issuer,
                audience:audience,
                claims:claims,
                expires:DateTime.Now.AddMinutes(60),
                signingCredentials:credentials
            );
            return new JwtSecurityTokenHandler().WriteToken(token);

        }
    }
}