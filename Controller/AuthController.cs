using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HospitalManagementSytem.Models;
using HospitalMangementSytem.Models;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSytem.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        public IActionResult Login(Login login)
        {
            var user = _context.Logins
                .FirstOrDefault(x => x.Username == login.Username
                                  && x.Password == login.Password);

            if (user == null)
            {
                return Unauthorized("Invalid username or password");
            }

            return Ok("Login successful");
        }
    }
}
