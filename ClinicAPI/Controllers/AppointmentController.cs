using ClinicAPI.Models;
using ClinicAPI.Models.DTO;
using ClinicAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AppointmentController:ControllerBase
{
   private readonly AppointmentService service;

   public AppointmentController(AppointmentService service)
    {
        this.service = service;
    }

    [HttpPost]
    public IActionResult AddAppointment(CreateAppointmentDto appointment)
    {
        Appointment appointment1 = new()
        {
            AppointmentDate = appointment.AppointmentDate,
            Note = appointment.Note,
            DoctorId = appointment.DoctorId,
            PatientId = appointment.PatientId
        };
        var result = service.AddAppointment(appointment1);
        if(result == null)
        {
            return BadRequest();
        }
        return Ok(new AppointmentResponseDto
        {
            Id = result.Id,
            AppointmentDate = result.AppointmentDate,
            Status =  result.AppointmentStatus.ToString(),
            Note =  result.Note,
            DoctorId =  result.DoctorId,
            DoctorName =  result.Doctor.Name,
            PatientId =  result.PatientId,
            PatientName =  result.Patient.Name
        });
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
        return Ok(new AppointmentResponseDto
        {
            Id = result.Id,
            AppointmentDate = result.AppointmentDate,
            Status =  result.AppointmentStatus.ToString(),
            Note =  result.Note,
            DoctorId =  result.DoctorId,
            DoctorName =  result.Doctor.Name,
            PatientId =  result.PatientId,
            PatientName =  result.Patient.Name
        });
    }

    [HttpGet]
    public IActionResult GetAppointment()
    {
        List<Appointment> appointments = service.GetAppointments();
        if(appointments == null)
        {
            return NotFound();
        }
        return Ok(appointments.Select(a=>new AppointmentResponseDto
        {
            Id = a.Id,
            AppointmentDate = a.AppointmentDate,
            Status =  a.AppointmentStatus.ToString(),
            Note =  a.Note,
            DoctorId =  a.DoctorId,
            DoctorName =  a.Doctor.Name,
            PatientId =  a.PatientId,
            PatientName =  a.Patient.Name
        }));
    }

    [HttpGet("doctor/{doctorId}")]
    public IActionResult GetAppointmentOfDoctor(int doctorId)
    {
        List<Appointment> appointments = service.GetAppointmentOfDoctor(doctorId);
        if(appointments == null)
        {
            return NotFound();
        }
        return Ok(appointments.Select(a=>new AppointmentResponseDto
        {
            Id = a.Id,
            AppointmentDate = a.AppointmentDate,
            Status =  a.AppointmentStatus.ToString(),
            Note =  a.Note,
            DoctorId =  a.DoctorId,
            DoctorName =  a.Doctor.Name,
            PatientId =  a.PatientId,
            PatientName =  a.Patient.Name
        }));
    }

    [HttpGet("patient/{patientId}")]
    public IActionResult GetAppointmentOfPatient(int patientId)
    {
          List<Appointment> appointments = service.GetAppointmentOfPatient(patientId);
        if(appointments == null)
        {
            return NotFound();
        }
        return Ok(appointments.Select(a=>new AppointmentResponseDto
        {
            Id = a.Id,
            AppointmentDate = a.AppointmentDate,
            Status =  a.AppointmentStatus.ToString(),
            Note =  a.Note,
            DoctorId =  a.DoctorId,
            DoctorName =  a.Doctor.Name,
            PatientId =  a.PatientId,
            PatientName =  a.Patient.Name
        }));
    }
    
}