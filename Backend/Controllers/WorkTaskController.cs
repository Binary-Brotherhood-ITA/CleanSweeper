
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
        
        // Starter assistentens arbejdsopgave
        [HttpPut("{id}/start")]
        public IActionResult StartWorkTask(int id, WorkTaskActionRequest request)
        {
            IActionResult? error = ValidateWorkTask(
                id, request.AssistantId, "Assigned");

            if (error != null)
            {
                return error;
            }

            bool started = wtr.StartWorkTask(id, request.AssistantId);

            if (started)
            {
                return Ok("Arbejdsopgaven er startet.");
            }
            else
            {
                return StatusCode(500, "Arbejdsopgaven kunne ikke startes.");
            }
        }
        
        // Afslutter assistentens arbejdsopgave
        [HttpPut("{id}/complete")]
        public IActionResult CompleteWorkTask(int id, WorkTaskActionRequest request)
        {
            IActionResult? error = ValidateWorkTask(
                id, request.AssistantId, "InProgress");

            if (error != null)
            {
                return error;
            }

            bool completed = wtr.CompleteWorkTask(id, request.AssistantId);

            if (completed)
            {
                return Ok("Arbejdsopgaven er afsluttet.");
            }
            else
            {
                return StatusCode(500, "Arbejdsopgaven kunne ikke afsluttes.");
            }
        }
        
        // Kontrollerer arbejdsopgaven og assistentens konto
        private IActionResult? ValidateWorkTask(
            int id, int assistantId, string requiredStatus)
        {
            WorkTask? workTask = wtr.GetWorkTaskByID(id);

            if (workTask == null)
            {
                return NotFound("Arbejdsopgaven findes ikke.");
            }

            UserAccount? assistant =
                uar.GetUserAccountByUserID(assistantId);

            if (assistant == null)
            {
                return NotFound("Assistenten findes ikke.");
            }

            if (assistant.Role != "Assistant")
            {
                return StatusCode(403, "Brugeren er ikke en assistent.");
            }

            if (assistant.IsActive == false)
            {
                return StatusCode(403, "Assistentens konto er deaktiveret.");
            }

            if (workTask.AssignedToUserID != assistantId)
            {
                return StatusCode(403, "Arbejdsopgaven er ikke tildelt assistenten.");
            }

            if (workTask.Status != requiredStatus)
            {
                return BadRequest("Arbejdsopgaven har en ugyldig status.");
            }

            return null;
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
    
    // Modtager assistentens ID fra frontend
    public class WorkTaskActionRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = "Ugyldigt assistent-ID.")]
        public int AssistantId { get; set; }
    }
}
