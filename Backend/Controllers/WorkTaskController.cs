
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
        private readonly UserAccountRepository uar;

        
        // Constructor
        public WorkTaskController(
            WorkTaskRepository workTaskRepository,
            CleaningTaskRepository cleaningTaskRepository,
            UserAccountRepository userAccountRepository)
        {
            wtr = workTaskRepository;
            ctr = cleaningTaskRepository;
            uar = userAccountRepository;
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
        // Tildeler en arbejdsopgave til en assistent
        [HttpPut("{id}/assign")]
        public IActionResult AssignWorkTask(int id, AssignWorkTaskRequest request)
        {
            WorkTask? workTask = wtr.GetWorkTaskByID(id);

            if (workTask == null)
            {
                return NotFound("Arbejdsopgaven findes ikke.");
            }

            if (workTask.Status != "Unassigned")
            {
                return BadRequest("Arbejdsopgaven er allerede tildelt eller afsluttet.");
            }

            UserAccount? assistant =
                uar.GetUserAccountByUserID(request.AssistantId);

            if (assistant == null)
            {
                return BadRequest("Assistenten findes ikke.");
            }

            if (assistant.Role != "Assistant")
            {
                return BadRequest("Brugeren er ikke en assistent.");
            }

            if (assistant.IsActive == false)
            {
                return BadRequest("Assistentens konto er deaktiveret.");
            }

            DateTime plannedStartTime = request.PlannedStartTime!.Value;

            if (plannedStartTime.ToUniversalTime() < DateTime.UtcNow)
            {
                return BadRequest("Starttidspunktet må ikke ligge i fortiden.");
            }

            bool assigned = wtr.AssignWorkTask(
                id,
                request.AssistantId,
                plannedStartTime.ToUniversalTime());

            if (assigned)
            {
                return Ok("Arbejdsopgaven er tildelt.");
            }
            else
            {
                return StatusCode(500, "Arbejdsopgaven kunne ikke tildeles.");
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
   
    // Modtager oplysninger om tildelingen fra frontend
    public class AssignWorkTaskRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = "Vælg en assistent.")]
        public int AssistantId { get; set; }

        [Required(ErrorMessage = "Vælg startdato og tidspunkt.")]
        public DateTime? PlannedStartTime { get; set; }
    }
}
