using System; 
using System.Collections.Generic;
using MongoDB.Driver;
using Core;

namespace Backend.Repositories
{
    public class WorkTaskRepository
    {
        private readonly IMongoCollection<WorkTask> _worktasks;

        /*Constructor:
         * 1. Opretter en klient med conneectionString
         * 2. Vælger databasen
         * 3. Vælger collection og gemmer den i feltet _worktasks
         */
        public WorkTaskRepository(IMongoDatabase database)
        {
            _worktasks = database.GetCollection<WorkTask>("WorkTasks");
        }

        // Henter alle WorkTasks
        public List<WorkTask> GetAllWorkTasks()
        {
            return _worktasks.Find(_ => true).ToList();
        }



        // Henter en arbejdsopgave ud fra dens ID
        public WorkTask? GetWorkTaskByID(int id)
        {
            return _worktasks.Find(w => w.Id == id).FirstOrDefault();
        }



        // Opretter WorkTask
        public bool CreateWorkTask(WorkTask workTask)
        {
            // Try betyder, at programmet forsøger at udføre koden. Hvis koden lykkes, fortsætter programmet normalt. Ellers fortsættes ved catch.
            try
            {
                // Finder alle alle dokumenterne i collection, sorterer dem efter ID fra højest til lavest, Returnerer kun det første dokument
                WorkTask? highestWorkTask = _worktasks.Find(_ => true).SortByDescending(w => w.Id).FirstOrDefault();
                // Starter med Id 1
                int nextId = 1;
                // Hvis der er fundet et dokument(ikke null), sættes det nye Id til én højere
                if (highestWorkTask != null)
                {
                    nextId = highestWorkTask.Id + 1;
                }
                // Giver den nye workTask det nye Id
                workTask.Id = nextId;
                // Gemmer den nye WorkTask i MongoDB
                _worktasks.InsertOne(workTask);

                return true;
            }
            catch (MongoException ex)
            {
                // Viser databasefejlen
                Console.WriteLine("MongoDB fejl: " + ex.Message);
                return false;
            }
        }

        

        // TODO: CreateWorkTask(WorkTask workTask)
        // TODO: UpdateWorkTask(WorkTask workTask)
        // TODO: DeleteWorkTask(int id)

    }
}