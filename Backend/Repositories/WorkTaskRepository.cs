using System; 
using System.Collections.Generic;
using MongoDB.Driver;
using Core;

namespace Backend.Repositories
{
    public class WorkTaskRepository
    {
        private readonly IMongoCollection<WorkTask> _worktasks;

        /* Constructor:
        * 1. Modtager databasen gennem Dependency Injection.
        * 2. Vælger WorkTasks collection i databasen.
        * 3. Gemmer collection i feltet _worktasks.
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
        
        /* GetCompletedWorkTasks():
         * Henter alle afsluttede arbejdsopgaver.
         * Filtrerer efter status "Completed".
         * Returnerer en liste med afsluttede arbejdsopgaver.
         */
        public List<WorkTask> GetCompletedWorkTasks()
        {
            return _worktasks.Find(w => w.Status == "Completed").ToList();
        }

        
        // Henter en arbejdsopgave ud fra dens ID
        public WorkTask? GetWorkTaskByID(int id)
        {
            return _worktasks.Find(w => w.Id == id).FirstOrDefault();
        }



        // Opretter WorkTask
        public WorkTask? CreateWorkTask(WorkTask workTask)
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

                return workTask;
            }
            catch (MongoException ex)
            {
                // Viser databasefejlen
                Console.WriteLine("MongoDB fejl: " + ex.Message);
                return null;
            }
        }

        

        // TODO: UpdateWorkTask(WorkTask workTask)
        // TODO: DeleteWorkTask(int id)

    }
}