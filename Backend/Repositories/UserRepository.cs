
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

                int nextId = 1;

                if (highestUser != null)
                {
                    nextId = highestUser.Id + 1;
                }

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

        // Opdaterer en eksisterende medarbejder
        public bool UpdateUser(User user)
        {
            try
            {
                UpdateResult result = _users.UpdateOne(
                    u => u.Id == user.Id,
                    Builders<User>.Update
                        .Set(u => u.FirstName, user.FirstName)
                        .Set(u => u.LastName, user.LastName)
                        .Set(u => u.Email, user.Email)
                        .Set(u => u.Phone, user.Phone));

                if (result.MatchedCount > 0)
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

        // Sletter en medarbejder ud fra ID
        public bool DeleteUser(int userID)
        {
            try
            {
                DeleteResult result = _users.DeleteOne(
                    u => u.Id == userID);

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
