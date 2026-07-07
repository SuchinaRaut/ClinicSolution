using ClinicAPI.Models;
using ClinicAPI.Models.DTO;
using ClinicAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DoctorController:ControllerBase
{
    private readonly DoctorService service;

    public DoctorController(DoctorService service)
    {
        this.service = service;
    }
    
    [HttpGet]
    public IActionResult GetDoctor()
    {
        List<Doctor> doctors =  service.GetDoctors();
        if (doctors == null)
        {
            return NotFound();
        }
        return Ok(doctors.Select(a=>new DoctorResponseDto
        {
            DoctorId = a.DoctorId,
            Name = a.Name,
            Email = a.Email,
            PhoneNumber = a.PhoneNumber,
            Specialty = a.Specialty
        }));
    }

    [HttpGet("{id}")]
    public IActionResult GetDoctorById(int id)
    {
        Doctor doctor = service.GetDoctorById(id);
        if (doctor == null)
        {
            return NotFound();
        }
        return Ok(new DoctorResponseDto
        {
            DoctorId = doctor.DoctorId,
            Name = doctor.Name,
            Email = doctor.Email,
            PhoneNumber = doctor.PhoneNumber,
            Specialty = doctor.Specialty
        });   
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteDoctor(int id)
    {
        service.DeleteDoctor(id);
        return Ok();
    }
}