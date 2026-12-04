
using Microsoft.AspNetCore.Mvc;
using Backend.Repositories;
using Core;
using MongoDB.Driver;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/user")]
    public class UserController : ControllerBase
    {
        private readonly UserRepository ur;
        private readonly UserAccountRepository uar;
        private readonly WorkTaskRepository wtr;

        // Constructor
        public UserController(
            UserRepository userRepository,
            UserAccountRepository userAccountRepository,
            WorkTaskRepository workTaskRepository)
        {
            ur = userRepository;
            uar = userAccountRepository;
            wtr = workTaskRepository;
        }

        // Henter alle medarbejdere
        [HttpGet]
        public IActionResult GetAllUsers()
        {
            List<User> users = ur.GetAllUsers();
            return Ok(users);
        }

        // Henter medarbejderens fulde navn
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
        
        // Henter alle brugerkonti uden adgangskoder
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

        // Opretter en medarbejder og brugerkonto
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
                return StatusCode(500, "Brugerkontoen kunne ikke oprettes.");
            }

            return Ok("Brugeren er oprettet.");
        }

        // Opdaterer medarbejder og brugerkonto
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
                return BadRequest("En Admin kan ikke redigeres her.");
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

            // Opdaterer også kontostatus gennem repository
            bool accountUpdated = uar.UpdateUserAccount(account);

            if (accountUpdated == false)
            {
                return StatusCode(500, "Brugerkontoen kunne ikke opdateres.");
            }

            return Ok("Brugeren er opdateret.");
        }

        // Sletter medarbejder og brugerkonto
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            try
            {
                User? user = ur.GetUserByID(id);

                if (user == null)
                {
                    return NotFound("Medarbejderen findes ikke.");
                }

                UserAccount? account = uar.GetUserAccountByUserID(id);

                if (account == null)
                {
                    return NotFound("Brugerkontoen findes ikke.");
                }

                // Admin må ikke slettes
                if (account.Role == "Admin")
                {
                    return BadRequest("En Admin kan ikke slettes.");
                }

                // Kontrollerer relationer til arbejdsopgaver
                if (wtr.HasWorkTasks(id))
                {
                    return Conflict("Brugeren har tilknyttede arbejdsopgaver og kan ikke slettes.");
                }

                // Sletter brugerkontoen
                if (uar.DeleteUserAccount(id) == false)
                {
                    return StatusCode(500, "Brugerkontoen kunne ikke slettes.");
                }

                // Sletter medarbejderen
                if (ur.DeleteUser(id) == false)
                {
                    return StatusCode(500, "Brugerkontoen er slettet, men medarbejderen kunne ikke slettes.");
                }

                return Ok("Brugeren er slettet.");
            }
            catch (MongoException ex)
            {
                Console.WriteLine("MongoDB fejl: " + ex.Message);
                return StatusCode(500, "Der opstod en databasefejl.");
            }
        }
    }

    // Samler medarbejder og brugerkonto
    public class CreateUserRequest
    {
        public User User { get; set; } = new User();
        public UserAccount Account { get; set; } = new UserAccount();
    }
}
