using System;
using System.Collections.Generic;
using MongoDB.Driver;
using Core;

namespace Backend.Repositories
{
    public class RoomRepository
    {
        private readonly IMongoCollection<Room> _rooms;

        /* Constructor:
         * 1. Modtager databasen gennem Dependency Injection.
         * 2. Vælger Rooms collection i databasen.
         * 3. Gemmer collection i feltet _rooms.
         */
        public RoomRepository(IMongoDatabase database)
        {
            _rooms = database.GetCollection<Room>("Rooms");
        }

        /* Undersøger, om en rengøringsopgave er tilknyttet et lokale.
         * Søger efter id i lokalets CleaningTaskIDs liste.
         * Returnerer true, hvis opgaven anvendes.
         * Ellers returneres false.
         */
        public bool IsCleaningTaskInUse(int id)
        {
            Room? room = _rooms.Find(r => r.CleaningTaskIDs.Contains(id)).FirstOrDefault();

            if (room != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /* Henter alle lokaler fra databasen.
         * Resultatet gemmes i en liste og returneres.
         */
        public List<Room> GetAll()
        {
            List<Room> rooms = _rooms.Find(room => true).ToList();
            return rooms;
        }
        
        /* Søger efter et lokale med det angivne id.
         * Hvis lokalet findes, returneres et Room objekt.
         * Ellers returneres null.
         */
        public Room? GetById(int id)
        {
            Room? room = _rooms.Find(r => r.Id == id).FirstOrDefault();
            return room;
        }
        
        /* Henter alle lokaler, der tilhører en bestemt WorkTask.
         * Søger efter lokaler med det angivne WorkTaskID.
         * Resultatet gemmes i en liste og returneres.
         */
        public List<Room> GetByWorkTaskId(int workTaskId)
        {
            List<Room> rooms = _rooms.Find(r => r.WorkTaskID == workTaskId).ToList();
            return rooms;
        }
        
        /* Opretter et nyt lokale med et automatisk ID.
         * Finder det højeste eksisterende ID og lægger 1 til.
         * Returnerer true ved succes og false ved databasefejl.
         */
        public bool Create(Room room)
        {
            try
            {
                // Finder lokalet med det højeste ID
                Room? highestRoom = _rooms.Find(r => true)
                    .SortByDescending(r => r.Id).FirstOrDefault();

                // Starter med ID 1
                int nextId = 1;

                // Lægger 1 til det højeste eksisterende ID
                if (highestRoom != null)
                {
                    nextId = highestRoom.Id + 1;
                }

                // Tildeler lokalet det nye ID
                room.Id = nextId;

                // Gemmer lokalet i MongoDB
                _rooms.InsertOne(room);

                return true;
            }
            catch (MongoException ex)
            {
                // Viser databasefejlen i konsollen
                Console.WriteLine("MongoDB fejl: " + ex.Message);
                return false;
            }
        }
    }
}