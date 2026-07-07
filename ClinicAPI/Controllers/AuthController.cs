using ClinicAPI.Models.DTO;
using ClinicAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClinicAPI.Controllers;
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController:ControllerBase
    {
        private readonly AuthService service;

        public AuthController(AuthService authService)
        {
            service = authService;
        }

        [HttpPost("register-doctor")]
        public IActionResult RegisterDoctor(RegisterDoctorDto doctor)
        {
            var result = service.RegisterDoctor(doctor);
            if(result == null)
            {
                return Unauthorized();
            }
                return Ok(new DoctorResponseDto
            {
                DoctorId = result.DoctorId,
                Name = result.Name,
                Email = result.Email,
                PhoneNumber = result.PhoneNumber,
                Specialty = result.Specialty
            });
            }

        [HttpPost("register-patient")]
        public IActionResult RegisterPatient(RegisterPatientDto dto)
        {
            var result = service.RegisterPatient(dto);
            if(result == null)
            {
                return Unauthorized();
            }
            return Ok(new PatientResponseDto
                {
                    PatientId = result.PatientId,
                    Name = result.Name,
                    Email = result.Email,
                    PhoneNumber = result.PhoneNumber
                });
        }

        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            var result = service.Login(dto);
            if(result == null)
            {
                return Unauthorized();
            }
            return Ok(result);
        }
    }