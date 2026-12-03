using MongoDB.Driver;
using Core;

namespace Backend.Repositories
{
    public class UserAccountRepository
    {
        private readonly IMongoCollection<UserAccount> _useraccounts;

        // Constructor modtager databasen gennem dependency injection
        // og henter collectionen UserAccounts.
        public UserAccountRepository(IMongoDatabase database)
        {
            _useraccounts = database.GetCollection<UserAccount>("UserAccounts");
        }

        /* Søger efter en bruger med det angivne username && password.
         * Hvis der findes en bruger er resultatet af .Find().FirstOrDefault ikke null og der returneres et UserAccount objekt
         * Ellers returneres null
         */
        public UserAccount? UserLogin(string username, string password)
        {
            UserAccount? userFound = _useraccounts
                .Find(useraccount => useraccount.Username == username && useraccount.Password == password)
                .FirstOrDefault();
            return userFound;
        }

        // Henter alle brugerkonti fra databasen
        public List<UserAccount> GetAllUserAccounts()
        {
            return _useraccounts.Find(useraccount => true).ToList();
        }

        // Finder en brugerkonto ud fra medarbejderens ID
        public UserAccount? GetUserAccountByUserID(int userID)
        {
            return _useraccounts.Find(useraccount => useraccount.UserID == userID).FirstOrDefault();
        }
        // Finder en brugerkonto ud fra brugernavn
        public UserAccount? GetUserAccountByUsername(string username)
        {
            return _useraccounts.Find(
                useraccount => useraccount.Username == username).FirstOrDefault();
        }
        // Opretter en ny brugerkonto
        public UserAccount? CreateUserAccount(UserAccount account)
        {
            try
            {
                // Kontrollerer om brugernavnet allerede findes
                UserAccount? existingAccount =
                    GetUserAccountByUsername(account.Username);

                if (existingAccount != null)
                {
                    return null;
                }

                // Finder brugerkontoen med det højeste ID
                UserAccount? highestAccount = _useraccounts.Find(a => true)
                    .SortByDescending(a => a.Id).FirstOrDefault();

                // Starter med ID 1
                int nextId = 1;

                if (highestAccount != null)
                {
                    nextId = highestAccount.Id + 1;
                }

                // Tildeler brugerkontoen et ID
                account.Id = nextId;

                // Gemmer brugerkontoen i databasen
                _useraccounts.InsertOne(account);

                return account;
            }
            catch (MongoException ex)
            {
                Console.WriteLine("MongoDB fejl: " + ex.Message);
                return null;
            }
        }
    }
}