using MongoDB.Driver;
using Core;

namespace Backend.Repositories
{
    public class UserRepository
    {
        private readonly IMongoCollection<User> _users;

        // Constructor
        public UserRepository(IMongoDatabase database)
        {
            _users = database.GetCollection<User>("Users");
        }

        // Finder bruger ud fra ID
        public User? GetUserByID(int userID)
        {
            User? userFound = _users.Find(
                user => user.Id == userID).FirstOrDefault();

            return userFound;
        }

        // Henter alle brugere
        public List<User> GetAllUsers()
        {
            return _users.Find(user => true).ToList();
        }

        // Opretter en ny bruger
        public User? CreateUser(User user)
        {
            try
            {
                // Finder brugeren med det højeste ID
                User? highestUser = _users.Find(u => true)
                    .SortByDescending(u => u.Id)
                    .FirstOrDefault();

                // Starter med ID 1
                int nextId = 1;

                // Beregner det næste ID
                if (highestUser != null)
                {
                    nextId = highestUser.Id + 1;
                }

                // Tildeler den nye bruger et ID
                user.Id = nextId;

                // Gemmer brugeren i databasen
                _users.InsertOne(user);

                return user;
            }
            catch (MongoException ex)
            {
                Console.WriteLine("MongoDB fejl: " + ex.Message);
                return null;
            }
        }
    }
}