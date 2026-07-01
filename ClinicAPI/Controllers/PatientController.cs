using ClinicAPI.Models;
using ClinicAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClinicAPI.Controllers;
[ApiController]
[Route("api/[controller]")]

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
        return Ok(patient);      
    }

    [HttpGet("{id}")]
    public IActionResult GetPatientById(int id)
    {
        Patient patient = patientService.GetPatientById(id);
        if (patient == null)
        {
             return NotFound();
        }  
        return Ok(patient);      
        
    }

    [HttpPost]
    public IActionResult AddPatient(Patient patient)
    {
        var result = patientService.AddPatient(patient);
         if (result == null)
            {
                return BadRequest();
            }
        return Ok(result);
        
    }

    [HttpDelete("{id}")]
    public IActionResult DeletePatient(int id)
    { 
        patientService.DeletePatient(id);
        return Ok();   
    }
}