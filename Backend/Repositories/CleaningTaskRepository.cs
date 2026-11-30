using System;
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
        
        /* Opretter en rengøringsopgave med et automatisk ID.
         * Finder det højeste eksisterende ID og lægger 1 til.
         * Returnerer true ved succes og false ved databasefejl.
         */
        public bool Create(CleaningTask cleaningTask)
        {
            try
            {
                // Finder rengøringsopgaven med det højeste ID
                CleaningTask? highestCleaningTask = _cleaningtasks.Find(task => true)
                    .SortByDescending(task => task.Id).FirstOrDefault();

                // Starter med ID 1
                int nextId = 1;

                // Lægger 1 til det højeste eksisterende ID
                if (highestCleaningTask != null)
                {
                    nextId = highestCleaningTask.Id + 1;
                }

                // Tildeler rengøringsopgaven det nye ID
                cleaningTask.Id = nextId;

                // Gemmer rengøringsopgaven i MongoDB
                _cleaningtasks.InsertOne(cleaningTask);

                return true;
            }
            catch (MongoException ex)
            {
                // Viser databasefejlen i konsollen
                Console.WriteLine("MongoDB fejl: " + ex.Message);
                return false;
            }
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