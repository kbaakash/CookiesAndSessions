using CookiesAndSessions.Models;
using Microsoft.AspNetCore.Mvc;

namespace CookiesAndSessions.Controllers
{
    [Route("account")]
    public class AccountController : Controller
    {
        [HttpPost("login")]
        public IActionResult Login([FromBody] User user)
        {
            if (user.Username == "Aakash" && user.Password == "12345")
            {
                // Create session on server side
                HttpContext.Session.SetString("Username", user.Username);
                return Ok("Login Successfull");
            }
            return Unauthorized("Invalid Credential");
        }

        [HttpGet("dashboard")]
        public IActionResult Dashboard()
        {
            var username = HttpContext.Session.GetString("username");
            if (username == null)
            {
                return Unauthorized("No active session, please log in");
            }
            return Ok("Welcome back");
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return Ok("Logged out");
        }
    }
}