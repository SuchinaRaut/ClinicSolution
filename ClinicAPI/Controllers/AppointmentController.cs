using ClinicAPI.Models;
using ClinicAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClinicAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AppointmentController:ControllerBase
{
   private readonly AppointmentService service;

   public AppointmentController(AppointmentService service)
    {
        this.service = service;
    }

    [HttpPost]
    public IActionResult AddAppointment(Appointment appointment)
    {
        var result = service.AddAppointment(appointment);
        if(result == null)
        {
            return BadRequest();
        }
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteAppointment(int id)
    {
        service.DeleteAppointment(id);
        return Ok();
    }

    [HttpPut]
    public IActionResult UpdateAppointment(Appointment appointment)
    {
        var result = service.UpdateAppointment(appointment);
         if (result == null)
            {
                return BadRequest();
            }
        return Ok(result);
    }

    [HttpGet]
    public IActionResult GetAppointment()
    {
        List<Appointment> appointments = service.GetAppointments();
        if(appointments == null)
        {
            return NotFound();
        }
        return Ok(appointments);
    }

    [HttpGet("doctor/{doctorId}")]
    public IActionResult GetAppointmentOfDoctor(int doctorId)
    {
        List<Appointment> appointments = service.GetAppointmentOfDoctor(doctorId);
        if(appointments == null)
        {
            return NotFound();
        }
        return Ok(appointments);
    }

    [HttpGet("patient/{patientId}")]
    public IActionResult GetAppointmentOfPatient(int patientId)
    {
          List<Appointment> appointments = service.GetAppointmentOfPatient(patientId);
        if(appointments == null)
        {
            return NotFound();
        }
        return Ok(appointments);
    }
    
}