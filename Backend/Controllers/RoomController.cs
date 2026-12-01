using System.Collections.Generic;
using Core;
using Backend.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [ApiController]
    [Route("/api/room")]
    public class RoomController : ControllerBase
    {
        private readonly RoomRepository rr;
        private readonly WorkTaskRepository wtr;
        private readonly CleaningTaskRepository ctr;

        /* Constructor:
         * Modtager tre repositories gennem Dependency Injection.
         * Gemmer RoomRepository i feltet rr.
         * Gemmer WorkTaskRepository i feltet wtr.
         * Gemmer CleaningTaskRepository i feltet ctr.
         */
        public RoomController(
            RoomRepository roomRepository,
            WorkTaskRepository workTaskRepository,
            CleaningTaskRepository cleaningTaskRepository)
        {
            rr = roomRepository;
            wtr = workTaskRepository;
            ctr = cleaningTaskRepository;
        }
        
        /* HttpGet:
         * Kalder RoomRepository.GetAll().
         * Modtager en liste af alle lokaler.
         * Listen returneres som JSON i en HTTP-response.
         */
        [HttpGet]
        public IActionResult GetAll()
        {
            List<Room> rooms = rr.GetAll();
            return Ok(rooms);
        }
        
        /* HttpGet:
         * Modtager id på det ønskede lokale.
         * Kalder RoomRepository.GetById().
         * Hvis lokalet findes, returneres Ok() med objektet.
         * Ellers returneres NotFound().
         */
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            Room? room = rr.GetById(id);

            if (room != null)
            {
                return Ok(room);
            }
            else
            {
                return NotFound();
            }
        }
        
        /* HttpGet:
         * Modtager id på en arbejdsopgave.
         * Kalder RoomRepository.GetByWorkTaskId().
         * Henter alle lokaler, der tilhører arbejdsopgaven.
         * Listen returneres som JSON i en HTTP-response.
         */
        [HttpGet("worktask/{workTaskId}")]
        public IActionResult GetByWorkTaskId(int workTaskId)
        {
            List<Room> rooms = rr.GetByWorkTaskId(workTaskId);
            return Ok(rooms);
        }
        
        /* HttpPost:
         * Modtager et Room objekt fra HTTP-request.
         * Kontrollerer lokalets navn, areal og type.
         * Kalder Create() i RoomRepository.
         * Returnerer Ok() ved succes eller StatusCode(500) ved databasefejl.
         */
        [HttpPost]
        public IActionResult Create(Room room)
        {
            // Kontrollerer lokalets navn
            if (string.IsNullOrWhiteSpace(room.Name))
            {
                return BadRequest("Lokalet skal have et navn.");
            }

            // Kontrollerer lokalets areal
            if (room.Area <= 0)
            {
                return BadRequest("Arealet skal være større end 0.");
            }

            // Kontrollerer lokalets type
            if (string.IsNullOrWhiteSpace(room.Type))
            {
                return BadRequest("Lokalet skal have en type.");
            }
            
            // Kontrollerer, om arbejdsopgaven eksisterer
            List<WorkTask> workTasks = wtr.GetAllWorkTasks();

            WorkTask? workTask = workTasks.Find(w => w.Id == room.WorkTaskID);

            if (workTask == null)
            {
                return BadRequest("Arbejdsopgaven eksisterer ikke.");
            }
            
            // Kontrollerer, om listen er null
            if (room.CleaningTaskIDs == null)
            {
                return BadRequest("Listen over rengøringsopgaver er ugyldig.");
            }

            // Liste til allerede kontrollerede rengøringsopgaver
            List<int> checkedIDs = new List<int>();

            // Kontrollerer dubletter og eksisterende rengøringsopgaver
            foreach (int id in room.CleaningTaskIDs)
            {
                // Kontrollerer, om ID allerede findes i listen
                if (checkedIDs.Contains(id))
                {
                    return BadRequest("Rengøringsopgave med ID " + id + " er allerede tilknyttet.");
                }

                // Kontrollerer, om rengøringsopgaven eksisterer
                CleaningTask? cleaningTask = ctr.GetById(id);

                if (cleaningTask == null)
                {
                    return BadRequest("Rengøringsopgave med ID " + id + " eksisterer ikke.");
                }

                // Tilføjer det godkendte ID til listen
                checkedIDs.Add(id);
            }

            bool created = rr.Create(room);

            if (created == true)
            {
                return Ok(room);
            }
            else
            {
                return StatusCode(500);
            }
        }
    }
    
    
}