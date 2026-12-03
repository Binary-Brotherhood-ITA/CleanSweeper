
using System;
using System.Collections.Generic;
using MongoDB.Driver;
using Core;

namespace Backend.Repositories
{
    public class RoomRepository
    {
        private readonly IMongoCollection<Room> _rooms;


        // Constructor
        public RoomRepository(IMongoDatabase database)
        {
            _rooms = database.GetCollection<Room>("Rooms");
        }


        // Henter alle lokaler
        public List<Room> GetAll()
        {
            return _rooms.Find(room => true).ToList();
        }


        // Henter et lokale ud fra dets ID
        public Room? GetById(int id)
        {
            return _rooms
                .Find(r => r.Id == id)
                .FirstOrDefault();
        }


        // Henter lokaler til en bestemt arbejdsopgave
        public List<Room> GetByWorkTaskId(int workTaskId)
        {
            return _rooms
                .Find(r => r.WorkTaskID == workTaskId)
                .ToList();
        }


        // Opretter et enkelt lokale
        public bool Create(Room room)
        {
            try
            {
                Room? highestRoom = _rooms
                    .Find(r => true)
                    .SortByDescending(r => r.Id)
                    .FirstOrDefault();

                int nextId = 1;

                if (highestRoom != null)
                {
                    nextId = highestRoom.Id + 1;
                }

                room.Id = nextId;

                _rooms.InsertOne(room);

                return true;
            }
            catch (MongoException ex)
            {
                Console.WriteLine("MongoDB fejl: " + ex.Message);

                return false;
            }
        }


        // Opretter alle lokaler i samme transaktion
        public void CreateRooms(
            IClientSessionHandle session,
            List<Room> rooms,
            int workTaskId)
        {
            // Finder lokalet med det højeste ID
            Room? highestRoom = _rooms
                .Find(session, r => true)
                .SortByDescending(r => r.Id)
                .FirstOrDefault();

            int nextId = 1;

            if (highestRoom != null)
            {
                nextId = highestRoom.Id + 1;
            }

            // Tildeler ID og tilknytter arbejdsopgaven
            foreach (Room room in rooms)
            {
                room.Id = nextId;
                room.WorkTaskID = workTaskId;

                nextId++;
            }

            // Gemmer alle lokaler samlet
            _rooms.InsertMany(session, rooms);
        }
    }
}
