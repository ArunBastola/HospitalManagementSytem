using HospitalMangementSytem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientController : ControllerBase
    {
        //static List<Patient> patients = new List<Patient>() { new Patient { Id = 1, Age = 20, Name = "arun" } };

        private readonly AppDbContext _context;
        public PatientController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var patients = _context.Patients.ToList();
            return Ok(patients);
        }

        [HttpPost]
        public IActionResult Post(Patient p)
        {
            _context.Add(p);
            _context.SaveChanges();
            return Ok(p);
        }
    }
}
