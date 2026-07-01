using ClinicAPI.Models;
using ClinicAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClinicAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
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
        return Ok(doctors);
    }

    [HttpGet("{id}")]
    public IActionResult GetDoctorById(int id)
    {
        Doctor doctor = service.GetDoctorById(id);
        if (doctor == null)
        {
            return NotFound();
        }
        return Ok(doctor);   
    }
    
    [HttpPost]
    public IActionResult AddDoctor(Doctor doctor)
    {
        var result = service.AddDoctor(doctor);
        if (result == null)
        {
            return BadRequest();
        }
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteDoctor(int id)
    {
        service.DeleteDoctor(id);
        return Ok();
    }
}