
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

        // Constructor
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
                    response.IsActive = account.IsActive;
                    responses.Add(response);
                }
            }

            return Ok(responses);
        }

        // Opretter en medarbejder og tilhørende brugerkonto
        [HttpPost]
        public IActionResult CreateUser(CreateUserRequest request)
        {
            User user = request.User;
            UserAccount account = request.Account;

            if (string.IsNullOrWhiteSpace(account.Username))
            {
                return BadRequest("Brugernavn skal udfyldes.");
            }

            if (string.IsNullOrWhiteSpace(account.Password))
            {
                return BadRequest("Adgangskode skal udfyldes.");
            }

            if (account.Role != "Manager")
            {
                if (account.Role != "Assistant")
                {
                    return BadRequest("Ugyldig rolle.");
                }
            }

            UserAccount? existingAccount =
                uar.GetUserAccountByUsername(account.Username);

            if (existingAccount != null)
            {
                return Conflict("Brugernavnet er allerede optaget.");
            }

            User? createdUser = ur.CreateUser(user);

            if (createdUser == null)
            {
                return StatusCode(500, "Medarbejderen kunne ikke oprettes.");
            }

            account.UserID = createdUser.Id;

            UserAccount? createdAccount =
                uar.CreateUserAccount(account);

            if (createdAccount == null)
            {
                return StatusCode(500, "Medarbejderen blev oprettet, men brugerkontoen fejlede.");
            }

            return Ok("Brugeren er oprettet.");
        }

        // Opdaterer en medarbejder og tilhørende brugerkonto
        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, CreateUserRequest request)
        {
            User user = request.User;
            UserAccount account = request.Account;

            user.Id = id;
            account.UserID = id;

            User? existingUser = ur.GetUserByID(id);

            if (existingUser == null)
            {
                return NotFound("Medarbejderen findes ikke.");
            }

            UserAccount? existingAccount =
                uar.GetUserAccountByUserID(id);

            if (existingAccount == null)
            {
                return NotFound("Brugerkontoen findes ikke.");
            }

            if (existingAccount.Role == "Admin")
            {
                return BadRequest("En Admin-konto kan ikke redigeres her.");
            }

            if (string.IsNullOrWhiteSpace(user.FirstName))
            {
                return BadRequest("Fornavn skal udfyldes.");
            }

            if (string.IsNullOrWhiteSpace(user.LastName))
            {
                return BadRequest("Efternavn skal udfyldes.");
            }

            if (string.IsNullOrWhiteSpace(account.Username))
            {
                return BadRequest("Brugernavn skal udfyldes.");
            }

            if (account.Role != "Manager")
            {
                if (account.Role != "Assistant")
                {
                    return BadRequest("Ugyldig rolle.");
                }
            }

            UserAccount? existingUsername =
                uar.GetUserAccountByUsername(account.Username);

            if (existingUsername != null)
            {
                if (existingUsername.UserID != id)
                {
                    return Conflict("Brugernavnet er allerede optaget.");
                }
            }

            bool userUpdated = ur.UpdateUser(user);

            if (userUpdated == false)
            {
                return StatusCode(500, "Medarbejderen kunne ikke opdateres.");
            }

            bool accountUpdated = uar.UpdateUserAccount(account);

            if (accountUpdated == false)
            {
                return StatusCode(500, "Medarbejderen blev opdateret, men brugerkontoen fejlede.");
            }

            return Ok("Brugeren er opdateret.");
        }

        // Henter medarbejderens fulde navn (US-32)
        [HttpGet("{id}/name")]
        public IActionResult GetUserNameByID(int id)
        {
            User? user = ur.GetUserByID(id);

            if (user == null)
            {
                return NotFound("Brugeren blev ikke fundet.");
            }

            return new JsonResult(user.FirstName + " " + user.LastName);
        }

        // Samler oplysningerne fra frontend
        public class CreateUserRequest
        {
            public User User { get; set; } = new User();
            public UserAccount Account { get; set; } = new UserAccount();
        }
    }
}