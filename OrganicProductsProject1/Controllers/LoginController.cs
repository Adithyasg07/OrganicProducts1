using Microsoft.AspNetCore.Mvc;
using Organic_Products_Project.BussinessLayer;
using OrganicProductsProject1.Models;

namespace OrganicProductsProject1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly BLRegistration _loginBL;

        public LoginController()
        {
            _loginBL = new BLRegistration();
        }

        // POST: api/Login/UserLogin
        [HttpPost]
        [Route("UserLogin")]
        public IActionResult Login([FromBody] LoginClass login)
        {
            if (login == null || string.IsNullOrWhiteSpace(login.Email) || string.IsNullOrWhiteSpace(login.Password))
            {
                return BadRequest(new { message = "Email and Password are required." });
            }

            // Use the correct method in BLRegistration
            bool isValidUser = _loginBL.Login(login);

            if (isValidUser)
            {
                return Ok(new { message = "Login Successful" });
            }
            else
            {
                return Unauthorized(new { message = "Invalid Email or Password" });
            }
        }
    }
}