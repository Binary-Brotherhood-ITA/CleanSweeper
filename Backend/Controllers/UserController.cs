using Microsoft.AspNetCore.Mvc;
using Backend.Repositories;
using Core;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/user")]
    public class UserController : ControllerBase
    {
        private readonly UserRepository ur;

        /* Constructor:
         * 1. Modtager UserRepository gennem Dependency Injection.
         * 2. Gemmer repository i feltet ur.
         */
        public UserController(UserRepository userRepository)
        {
            ur = userRepository;
        }

        /* GetUserNameByID() (US-32):
         * 1. Finder brugeren ud fra brugerens ID.
         * 2. Kontrollerer, om brugeren eksisterer.
         * 3. Returnerer brugerens fulde navn.
         */
        [HttpGet("{id}/name")]
        public IActionResult GetUserNameByID(int id)
        {
            // Finder brugeren gennem UserRepository
            User? user = ur.GetUserByID(id);

            // Returnerer HTTP 404, hvis brugeren ikke eksisterer
            if (user == null)
            {
                return NotFound("Brugeren blev ikke fundet.");
            }

            // Returnerer brugerens fulde navn som JSON
            return new JsonResult(user.FirstName + " " + user.LastName);
        }
    }
}