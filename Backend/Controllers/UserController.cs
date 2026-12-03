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
        private readonly UserAccountRepository uar;

        /* Constructor:
         * 1. Modtager repositories gennem Dependency Injection.
         * 2. Gemmer UserRepository i ur.
         * 3. Gemmer UserAccountRepository i uar.
         */
        public UserController(UserRepository userRepository,
            UserAccountRepository userAccountRepository)
        {
            ur = userRepository;
            uar = userAccountRepository;
        }

        // Henter alle medarbejdere
        [HttpGet]
        public IActionResult GetAllUsers()
        {
            List<User> users = ur.GetAllUsers();
            return Ok(users);
        }

        // Henter brugerkonti uden adgangskoder
        [HttpGet("accounts")]
        public IActionResult GetAllUserAccounts()
        {
            List<UserAccount> accounts = uar.GetAllUserAccounts();
            List<LoginResponse> responses = new List<LoginResponse>();

            foreach (UserAccount account in accounts)
            {
                User? user = ur.GetUserByID(account.UserID);

                if (user != null)
                {
                    LoginResponse response = new LoginResponse();

                    response.UserID = account.UserID;
                    response.Username = account.Username;
                    response.FirstName = user.FirstName;
                    response.Role = account.Role;

                    responses.Add(response);
                }
            }

            return Ok(responses);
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

        // Opretter en medarbejder og tilhørende brugerkonto
        [HttpPost]
        public IActionResult CreateUser(CreateUserRequest request)
        {
            User user = request.User;
            UserAccount account = request.Account;

            // Kontrollerer brugernavn
            if (string.IsNullOrWhiteSpace(account.Username))
            {
                return BadRequest("Brugernavn skal udfyldes.");
            }

            // Kontrollerer adgangskode
            if (string.IsNullOrWhiteSpace(account.Password))
            {
                return BadRequest("Adgangskode skal udfyldes.");
            }

            // Kontrollerer om rollen er gyldig
            if (account.Role != "Manager")
            {
                if (account.Role != "Assistant")
                {
                    return BadRequest("Ugyldig rolle.");
                }
            }

            // Kontrollerer om brugernavnet er optaget
            UserAccount? existingAccount =
                uar.GetUserAccountByUsername(account.Username);

            if (existingAccount != null)
            {
                return Conflict("Brugernavnet er allerede optaget.");
            }

            // Opretter medarbejderen
            User? createdUser = ur.CreateUser(user);

            if (createdUser == null)
            {
                return StatusCode(500, "Medarbejderen kunne ikke oprettes.");
            }

            // Forbinder brugerkontoen med medarbejderen
            account.UserID = createdUser.Id;

            // Opretter brugerkontoen
            UserAccount? createdAccount =
                uar.CreateUserAccount(account);

            if (createdAccount == null)
            {
                return StatusCode(500, "Medarbejderen blev oprettet, men brugerkontoen fejlede.");
            }

            return Ok("Brugeren er oprettet.");
        }
    }

    // Samler oplysningerne fra frontend
    public class CreateUserRequest
    {
        public User User { get; set; } = new User();
        public UserAccount Account { get; set; } = new UserAccount();
    }
}