using HospitalMangementSytem.Models;
using Microsoft.AspNetCore.Mvc;

namespace HospitalApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientController : ControllerBase
    {
        static List<Patient> patients = new List<Patient>();

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(patients);
        }

        [HttpPost]
        public IActionResult Post(Patient p)
        {
            patients.Add(p);
            return Ok(p);
        }
    }
}
