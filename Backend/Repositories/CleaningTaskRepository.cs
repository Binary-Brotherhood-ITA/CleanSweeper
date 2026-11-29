using MongoDB.Driver;
using Core;

namespace Backend.Repositories
{
    public class CleaningTaskRepository
    {
        private readonly IMongoCollection<CleaningTask> _cleaningtasks;

        /* Constructor:
         * 1. Modtager databasen gennem Dependency Injection.
         * 2. Vælger CleaningTasks collection i databasen.
         * 3. Gemmer collection i feltet _cleaningtasks.
         */
        public CleaningTaskRepository(IMongoDatabase database)
        {
            _cleaningtasks = database.GetCollection<CleaningTask>("CleaningTasks");
        }
        
        /* Henter alle rengøringsopgaver fra databasen.
         * Resultatet gemmes i en liste og returneres.
         */
        public List<CleaningTask> GetAll()
        {
            List<CleaningTask> cleaningTasks = _cleaningtasks.Find(task => true).ToList();
            return cleaningTasks;
        }
        
        /* Søger efter en rengøringsopgave med det angivne id.
         * Hvis opgaven findes, returneres et CleaningTask objekt.
         * Ellers returneres null.
         */
        public CleaningTask? GetById(int id)
        {
            CleaningTask? cleaningTask = _cleaningtasks.Find(task => task.Id == id).FirstOrDefault();
            return cleaningTask;
        }
        
        /* Modtager et CleaningTask objekt.
         * InsertOne() indsætter objektet som et dokument
         * i CleaningTasks collection i MongoDB.
         */
        public void Create(CleaningTask cleaningTask)
        {
            _cleaningtasks.InsertOne(cleaningTask);
        }
        
        /* Modtager id på den rengøringsopgave, der skal slettes.
         * DeleteOne() søger efter et dokument med det angivne id.
         * Hvis dokumentet findes, slettes det fra databasen.
         */
        public void Delete(int id)
        {
            _cleaningtasks.DeleteOne(task => task.Id == id);
        }
    }
    
    
}