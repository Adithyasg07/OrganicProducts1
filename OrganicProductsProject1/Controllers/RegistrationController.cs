using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Organic_Products_Project.BussinessLayer;
using OrganicProductsProject1.Models;

namespace OrganicProductsProject1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistrationController : ControllerBase
    {
        
        
            BLRegistration registrationbl = new BLRegistration();
            [HttpPost]
            [Route("InsertRegisters")]
            public IActionResult Reg([FromBody] RegistrationClass registration)
            {

                if (registration == null)
                {
                    return BadRequest("Invalid Data");
                }

                bool result = registrationbl.RegisterValues(registration);

                if (result)
                {
                    return Ok("User Registered Successfully");
                }
                else
                {
                    return BadRequest("Registration Failed");
                }
            }
        }
    }
