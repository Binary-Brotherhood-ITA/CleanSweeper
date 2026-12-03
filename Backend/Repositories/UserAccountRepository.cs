
using MongoDB.Driver;
using Core;

namespace Backend.Repositories
{
    public class UserAccountRepository
    {
        private readonly IMongoCollection<UserAccount> _useraccounts;

        // Constructor
        public UserAccountRepository(IMongoDatabase database)
        {
            _useraccounts = database.GetCollection<UserAccount>("UserAccounts");
        }

        // Kontrollerer loginoplysninger og kontostatus
        public UserAccount? UserLogin(string username, string password)
        {
            UserAccount? userFound = _useraccounts
                .Find(useraccount => useraccount.Username == username &&
                    useraccount.Password == password)
                .FirstOrDefault();

            if (userFound == null)
            {
                return null;
            }

            // Afviser deaktiverede brugerkonti
            if (userFound.IsActive == false)
            {
                return null;
            }

            return userFound;
        }

        // Henter alle brugerkonti
        public List<UserAccount> GetAllUserAccounts()
        {
            return _useraccounts.Find(useraccount => true).ToList();
        }

        // Finder brugerkonto ud fra medarbejderens ID
        public UserAccount? GetUserAccountByUserID(int userID)
        {
            return _useraccounts.Find(
                useraccount => useraccount.UserID == userID).FirstOrDefault();
        }

        // Finder brugerkonto ud fra brugernavn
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
                UserAccount? existingAccount =
                    GetUserAccountByUsername(account.Username);

                if (existingAccount != null)
                {
                    return null;
                }

                // Finder brugerkontoen med det højeste ID
                UserAccount? highestAccount = _useraccounts.Find(a => true)
                    .SortByDescending(a => a.Id).FirstOrDefault();

                int nextId = 1;

                if (highestAccount != null)
                {
                    nextId = highestAccount.Id + 1;
                }

                account.Id = nextId;
                account.IsActive = true;

                _useraccounts.InsertOne(account);

                return account;
            }
            catch (MongoException ex)
            {
                Console.WriteLine("MongoDB fejl: " + ex.Message);
                return null;
            }
        }

        // Opdaterer en eksisterende brugerkonto
        // Opdaterer en eksisterende brugerkonto
        public bool UpdateUserAccount(UserAccount account)
        {
            try
            {
                UpdateResult result = _useraccounts.UpdateOne(
                    a => a.UserID == account.UserID,
                    Builders<UserAccount>.Update
                        .Set(a => a.Username, account.Username)
                        .Set(a => a.Role, account.Role)
                        .Set(a => a.IsActive, account.IsActive));

                if (result.MatchedCount == 0)
                {
                    return false;
                }

                // Ændrer adgangskoden, hvis en ny er indtastet
                if (!string.IsNullOrWhiteSpace(account.Password))
                {
                    _useraccounts.UpdateOne(
                        a => a.UserID == account.UserID,
                        Builders<UserAccount>.Update
                            .Set(a => a.Password, account.Password));
                }

                return true;
            }
            catch (MongoException ex)
            {
                Console.WriteLine("MongoDB fejl: " + ex.Message);
                return false;
            }
        }
        
        // Sletter en brugerkonto ud fra medarbejderens ID
        public bool DeleteUserAccount(int userID)
        {
            try
            {
                DeleteResult result = _useraccounts.DeleteOne(
                    a => a.UserID == userID);

                if (result.DeletedCount > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (MongoException ex)
            {
                Console.WriteLine("MongoDB fejl: " + ex.Message);
                return false;
            }
        }
    }
}
