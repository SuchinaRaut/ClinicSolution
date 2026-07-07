using ClinicAPI.Models;
using ClinicAPI.Models.DTO;
using ClinicAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicAPI.Controllers;
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PatientController:ControllerBase
{ 
    private readonly PatientService patientService;

    public PatientController(PatientService patientService)
    {
        this.patientService = patientService;
    }

    [HttpGet]
    public IActionResult GetPatients()
    {
        List<Patient> patient = patientService.GetPatients();
        if (patient == null)
        {
             return NotFound();
        }  
        return Ok(patient.Select(a=> new PatientResponseDto
        {
            PatientId = a.PatientId,
            Name = a.Name,
            Email = a.Email,
            PhoneNumber = a.PhoneNumber
        }));      
    }

    [HttpGet("{id}")]
    public IActionResult GetPatientById(int id)
    {
        Patient patient = patientService.GetPatientById(id);
        if (patient == null)
        {
             return NotFound();
        }  
        return Ok(new PatientResponseDto
        {
            PatientId = patient.PatientId,
            Name = patient.Name,
            Email = patient.Email,
            PhoneNumber = patient.PhoneNumber
        });      
        
    }

    [HttpDelete("{id}")]
    public IActionResult DeletePatient(int id)
    { 
        patientService.DeletePatient(id);
        return Ok();   
    }
}