
using System;
using System.Collections.Generic;
using MongoDB.Driver;
using Core;

namespace Backend.Repositories
{
    public class WorkTaskRepository
    {
        private readonly IMongoCollection<WorkTask> _worktasks;

        // Constructor
        public WorkTaskRepository(IMongoDatabase database)
        {
            _worktasks = database.GetCollection<WorkTask>("WorkTasks");
        }

        // Henter alle arbejdsopgaver
        public List<WorkTask> GetAllWorkTasks()
        {
            return _worktasks.Find(w => true).ToList();
        }

        // Henter alle afsluttede arbejdsopgaver
        public List<WorkTask> GetCompletedWorkTasks()
        {
            return _worktasks
                .Find(w => w.Status == "Completed")
                .ToList();
        }

        // Henter en arbejdsopgave ud fra dens ID
        public WorkTask? GetWorkTaskByID(int id)
        {
            return _worktasks
                .Find(w => w.Id == id)
                .FirstOrDefault();
        }

        // Opretter arbejdsopgaven med lokaler og rengøringsopgaver
        public WorkTask? CreateWorkTask(WorkTask workTask)
        {
            try
            {
                WorkTask? highestWorkTask = _worktasks.Find(w => true).SortByDescending(w => w.Id).FirstOrDefault();

                int nextId = 1;

                if (highestWorkTask != null)
                {
                    nextId = highestWorkTask.Id + 1;
                }

                workTask.Id = nextId;

                _worktasks.InsertOne(workTask);

                return workTask;
            }
            catch (MongoException ex)
            {
                Console.WriteLine("MongoDB fejl: " + ex.Message);
                return null;
            }
        }
        
        /* UpdateWorkTask():
         * 1. Finder arbejdsopgaven ud fra dens ID.
         * 2. Kontrollerer, om arbejdsopgaven må redigeres.
         * 3. Opdaterer arbejdsopgavens oplysninger.
         * 4. Returnerer true eller false.
         */
        public bool UpdateWorkTask(WorkTask workTask)
        {
            try
            {
                UpdateResult result = _worktasks.UpdateOne(
                    w => w.Id == workTask.Id &&
                         (w.Status == "Unassigned" ||
                          w.Status == "Assigned"),
                    Builders<WorkTask>.Update
                        .Set(w => w.Address, workTask.Address)
                        .Set(w => w.ContactName, workTask.ContactName)
                        .Set(w => w.ContactPhone, workTask.ContactPhone)
                        .Set(w => w.WorkTaskNote, workTask.WorkTaskNote)
                        .Set(w => w.EstWorkTime, workTask.EstWorkTime)
                        .Set(w => w.Rooms, workTask.Rooms));

                return result.MatchedCount > 0;
            }
            catch (MongoException ex)
            {
                Console.WriteLine("MongoDB fejl: " + ex.Message);
                return false;
            }
        }
        
        /* DeleteWorkTask():
         * 1. Finder arbejdsopgaven ud fra dens ID.
         * 2. Kontrollerer, om arbejdsopgaven er en kladde.
         * 3. Sletter arbejdsopgaven fra databasen.
         * 4. Returnerer true eller false.
         */
        public bool DeleteWorkTask(int workTaskId)
        {
            try
            {
                DeleteResult result = _worktasks.DeleteOne(
                    w => w.Id == workTaskId &&
                         (w.Status == "Unassigned" || w.Status == "Assigned"));

                return result.DeletedCount > 0;
            }
            catch (MongoException ex)
            {
                Console.WriteLine("MongoDB fejl: " + ex.Message);
                return false;
            }
        }
        
        // Kontrollerer om brugeren har tilknyttede arbejdsopgaver
        public bool HasWorkTasks(int userID)
        {
            // Undersøger om brugeren har oprettet en arbejdsopgave
            WorkTask? createdTask = _worktasks.Find(w => w.CreatedByUserID == userID).FirstOrDefault();

            if (createdTask != null)
            {
                return true;
            }

            // Undersøger om brugeren er tildelt en arbejdsopgave
            WorkTask? assignedTask = _worktasks.Find(w => w.AssignedToUserIDs.Contains(userID)).FirstOrDefault();

            if (assignedTask != null)
            {
                return true;
            }

            return false;
        }
        // Tildeler en arbejdsopgave til en eller flere assistenter
        public bool AssignWorkTask(int workTaskId,
            List<int> assistantIds, DateTime plannedStartTime)
        {
            try
            {
                UpdateResult result = _worktasks.UpdateOne(
                    w => w.Id == workTaskId && w.Status == "Unassigned",
                    Builders<WorkTask>.Update
                        .Set(w => w.AssignedToUserIDs, assistantIds)
                        .Set(w => w.PlannedStartTime, plannedStartTime)
                        .Set(w => w.Status, "Assigned"));

                if (result.ModifiedCount > 0)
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
        // Starter assistentens arbejdsopgave
        public bool StartWorkTask(int workTaskId, int assistantId)
        {
            try
            {
                UpdateResult result = _worktasks.UpdateOne(w => w.Id == workTaskId && w.AssignedToUserIDs.Contains(assistantId) && w.Status == "Assigned",
                    Builders<WorkTask>.Update.Set(w => w.StartedAt, DateTime.UtcNow).Set(w => w.Status, "InProgress"));

                if (result.ModifiedCount > 0)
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
        // Afslutter assistentens arbejdsopgave
        public bool CompleteWorkTask(int workTaskId, int assistantId)
        {
            try
            {
                UpdateResult result = _worktasks.UpdateOne(
                    w => w.Id == workTaskId
                         && w.AssignedToUserIDs.Contains(assistantId)
                         && w.Status == "InProgress"
                         && w.StartedAt != null,
                    Builders<WorkTask>.Update
                        .Set(w => w.CompletedAt, DateTime.UtcNow)
                        .Set(w => w.Status, "Completed"));

                if (result.ModifiedCount > 0)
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

