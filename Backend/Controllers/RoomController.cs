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
        public RoomController(RoomRepository roomRepository, WorkTaskRepository workTaskRepository, CleaningTaskRepository cleaningTaskRepository)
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
         * Modtager et Room-objekt fra HTTP-requesten.
         * Kontrollerer lokalets navn, areal, type og arbejdsopgave.
         * Kontrollerer de valgte rengøringsopgaver mod kataloget.
         * Gemmer kopier af de godkendte rengøringsopgaver i lokalet (embedding).
         * Returnerer BadRequest() ved ugyldige oplysninger.
         * Returnerer Ok() med lokalet ved succes eller StatusCode(500) ved databasefejl.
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

            // Kontrollerer, at lokalet har mindst én rengøringsopgave
            if (room.CleaningTasks == null || room.CleaningTasks.Count == 0)
            {
                return BadRequest("Lokalet skal have rengøringsopgaver.");
            }

            // Liste til godkendte rengøringsopgaver fra kataloget
            List<CleaningTask> checkedTasks = new();

            foreach (CleaningTask task in room.CleaningTasks)
            {
                // Kontrollerer, at listen ikke indeholder et ugyldigt objekt
                if (task == null)
                {
                    return BadRequest("Rengøringsopgaven er ugyldig.");
                }

                // Kontrollerer, om opgaven allerede er tilknyttet lokalet
                if (checkedTasks.Exists(t => t.Id == task.Id))
                {
                    return BadRequest("Rengøringsopgaven er allerede tilknyttet.");
                }

                // Henter rengøringsopgaven fra kataloget ved hjælp af ID
                CleaningTask? cleaningTask = ctr.GetById(task.Id);

                // Kontrollerer, om opgaven stadig findes med det valgte navn
                if (cleaningTask == null || cleaningTask.Name != task.Name)
                {
                    return BadRequest("Rengøringsopgaven findes ikke længere eller er ændret.");
                }

                // Tilføjer det godkendte objekt fra kataloget
                checkedTasks.Add(cleaningTask);
            }

            // Erstatter de modtagne objekter med de godkendte objekter fra kataloget
            room.CleaningTasks = checkedTasks;

            // Gemmer lokalet med rengøringsopgaverne som embedded documents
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