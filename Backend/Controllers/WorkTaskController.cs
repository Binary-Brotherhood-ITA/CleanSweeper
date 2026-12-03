
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using Backend.Repositories;
using Core;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/worktask")]
    public class WorkTaskController : ControllerBase
    {
        private readonly WorkTaskRepository wtr;
        private readonly CleaningTaskRepository ctr;


        // Constructor
        public WorkTaskController(
            WorkTaskRepository workTaskRepository,
            CleaningTaskRepository cleaningTaskRepository)
        {
            wtr = workTaskRepository;
            ctr = cleaningTaskRepository;
        }
        
        /* GetAllWorkTasks():
         * 1. Kalder repository for at hente alle arbejdsopgaver.
         * 2. Gemmer arbejdsopgaverne i en liste.
         * 3. Returnerer listen med HTTP 200 OK.
         */
        [HttpGet]
        public IActionResult GetAllWorkTasks()
        {
            List<WorkTask> workTasks = wtr.GetAllWorkTasks();

            return Ok(workTasks);
        }
        
        // Henter afsluttede arbejdsopgaver (US-31)
        [HttpGet("completed")]
        public IActionResult GetCompletedWorkTasks()
        {
            List<WorkTask> workTasks =
                wtr.GetCompletedWorkTasks();

            return Ok(workTasks);
        }


        // Opretter arbejdsopgaven og dens lokaler
        [HttpPost]
        public IActionResult CreateWorkTask(
            CreateWorkTaskRequest request)
        {
            // Kontrollerer rengøringsopgaverne i hvert lokale
            foreach (Room room in request.Rooms)
            {
                if (room == null)
                {
                    return BadRequest("Ugyldigt lokale.");
                }

                List<CleaningTask> checkedTasks = new();

                foreach (CleaningTask task in room.CleaningTasks)
                {
                    if (task == null)
                    {
                        return BadRequest("Ugyldig rengøringsopgave.");
                    }

                    // Finder rengøringsopgaven i kataloget
                    CleaningTask? cleaningTask =
                        ctr.GetById(task.Id);

                    if (cleaningTask == null)
                    {
                        return BadRequest(
                            "Rengøringsopgaven findes ikke.");
                    }

                    if (cleaningTask.Name != task.Name)
                    {
                        return BadRequest(
                            "Rengøringsopgaven er ændret.");
                    }

                    // Kontrollerer om opgaven allerede er tilføjet
                    foreach (CleaningTask checkedTask in checkedTasks)
                    {
                        if (checkedTask.Id == task.Id)
                        {
                            return BadRequest(
                                "Rengøringsopgaven er allerede tilføjet.");
                        }
                    }

                    checkedTasks.Add(cleaningTask);
                }

                // Bevarer embedding af rengøringsopgaver
                room.CleaningTasks = checkedTasks;
            }

            // Gemmer arbejdsopgaven og alle lokaler samlet
            WorkTask? created = wtr.CreateWorkTask(
                request.WorkTask,
                request.Rooms);

            if (created != null)
            {
                return Ok(created);
            }
            else
            {
                return StatusCode(500);
            }
        }
    }


    // Samler oplysningerne fra frontend i én request
    public class CreateWorkTaskRequest
    {
        [Required]
        public WorkTask WorkTask { get; set; } = null!;

        [Required]
        [MinLength(1, ErrorMessage = "Tilføj mindst ét lokale.")]
        public List<Room> Rooms { get; set; } = new();
    }
}
