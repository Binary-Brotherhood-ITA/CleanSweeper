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
        private readonly UserAccountRepository uar;

        
        // Constructor
        public WorkTaskController(
            WorkTaskRepository workTaskRepository,
            UserAccountRepository userAccountRepository)
        {
            wtr = workTaskRepository;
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
            List<WorkTask> workTasks = wtr.GetCompletedWorkTasks();
            return Ok(workTasks);
        }

        // Henter arbejdsopgave via Id
        [HttpGet("{id:int}")]
        public IActionResult GetWorkTaskById(int id)
        {
            WorkTask? workTask = wtr.GetWorkTaskByID(id);
            if (workTask == null)
            {
                return NotFound("Arbejdsopgaven findes ikke.");
            }
            return Ok(workTask);
        }
        
        // Opretter arbejdsopgave
        [HttpPost]
        public IActionResult CreateWorkTask(WorkTask workTask)
        {
            // Validerer lokaler og rengøringsopgaver
            IActionResult? error = ValidateRooms(workTask);

            if (error != null)
            {
                return error;
            }

            WorkTask? created = wtr.CreateWorkTask(workTask);

            if (created != null)
            {
                return Ok(created);
            }
            else
            {
                return StatusCode(500);
            }
        }
        
        /* UpdateWorkTask():
         * 1. Kontrollerer, om arbejdsopgaven eksisterer via id fra URL query.
         * 2. Kontrollerer, om arbejdsopgaven må redigeres ud fra status.
         * 3. Kontrollerer, om arbejdsopgavens url query ID stemmer overens med ID fra DB.
         * 4. Opdaterer arbejdsopgaven gennem repositoryet.
         * 5. Returnerer en HTTP-response.
         */
        [HttpPut("{id}")]
        public IActionResult UpdateWorkTask(int id, WorkTask workTask)
        {
            WorkTask? existingTask = wtr.GetWorkTaskByID(id);

            if (existingTask == null)
            {
                return NotFound("Arbejdsopgaven findes ikke.");
            }

            if (existingTask.Status != "Unassigned" && existingTask.Status != "Assigned")
            {
                return BadRequest("Arbejdsopgaven kan ikke redigeres.");
            }

            if (workTask.Id != id)
            {
                return BadRequest("Arbejdsopgavens ID stemmer ikke overens.");
            }

            // Validerer lokaler og rengøringsopgaver
            IActionResult? error = ValidateRooms(workTask);

            if (error != null)
            {
                return error;
            }

            bool updated = wtr.UpdateWorkTask(workTask);
            
            if (updated)
            {
                return Ok("Arbejdsopgaven er opdateret.");
            }
            else
            {
                return StatusCode(500, "Arbejdsopgaven kunne ikke opdateres.");
            }
        }
        
        /* DeleteWorkTask():
         * 1. Kontrollerer, om arbejdsopgaven eksisterer.
         * 2. Kontrollerer, om arbejdsopgaven må slettes.
         * 3. Sletter arbejdsopgaven gennem repositoryet.
         * 4. Returnerer en HTTP-response.
         */
        [HttpDelete("{id}")]
        public IActionResult DeleteWorkTask(int id)
        {
            WorkTask? workTask = wtr.GetWorkTaskByID(id);

            if (workTask == null)
            {
                return NotFound("Arbejdsopgaven findes ikke.");
            }

            if (workTask.Status != "Unassigned" && workTask.Status != "Assigned")
            {
                return BadRequest("Kun kladder og planlagte arbejdsopgaver kan slettes.");
            }

            bool deleted = wtr.DeleteWorkTask(id);

            if (deleted)
            {
                return Ok("Arbejdsopgaven er slettet.");
            }
            else
            {
                return StatusCode(500, "Arbejdsopgaven kunne ikke slettes.");
            }
        }

        /* HttpPut:
         * Tildeler arbejdsopgaven til en eller flere assistenter
         * id = route parameter
         * Funktionen sakl bruge: WorkTask id, id'er på assistenter som skal have opgaven, og planlagt starttid
         * får id via route og de to andre via et Request-objekt. 
         * 
         * Vi kunne også få planlagt starttid via route, men det ser tosset ud PUT /api/worktask/10/assign?plannedStartTime=2026-12-15T07:00:00Z
        */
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
                return BadRequest("Arbejdsopgaven er allerede tildelt.");
            }

            List<int> selectedIds = new();

            // Kontrollerer hver valgt assistent
            foreach (int assistantId in request.AssistantIds)
            {
                UserAccount? assistant = uar.GetUserAccountByUserID(assistantId);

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

                if (selectedIds.Contains(assistantId))
                {
                    return BadRequest("Assistenten er allerede valgt.");
                }

                selectedIds.Add(assistantId);
            }

            DateTime plannedStartTime = request.PlannedStartTime!.Value.ToUniversalTime();

            if (plannedStartTime < DateTime.UtcNow)
            {
                return BadRequest("Starttidspunktet må ikke ligge i fortiden.");
            }

            bool assigned = wtr.AssignWorkTask(id, selectedIds, plannedStartTime);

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
        [HttpPut("{id:int}/start/{assistantId:int}")]
        public IActionResult StartWorkTask(int id, int assistantId)
        {
            IActionResult? error = ValidateWorkTask(id, assistantId, "Assigned");

            if (error != null)
            {
                return error;
            }

            bool started = wtr.StartWorkTask(id, assistantId);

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
        [HttpPut("{id:int}/complete/{assistantId:int}")]
        public IActionResult CompleteWorkTask(int id, int assistantId)
        {
            IActionResult? error = ValidateWorkTask(id, assistantId, "InProgress");

            if (error != null)
            {
                return error;
            }

            bool completed = wtr.CompleteWorkTask(id, assistantId);

            if (completed)
            {
                return Ok("Arbejdsopgaven er afsluttet.");
            }
            else
            {
                return StatusCode(500, "Arbejdsopgaven kunne ikke afsluttes.");
            }
        }
        
        /* Kontrollerer arbejdsopgaven og assistentens konto
         * 1. Finder WorkTask via Id
         *    Undersøger om den findes
         * 2. Finder bruger via Id
         *    Undersøger om bruger findes
         *    Undersøger om bruger har gyldig rolle
         *    Undersøger om workTask.AssignedToUserID matcher brugers Id
         */
        private IActionResult? ValidateWorkTask(int id, int assistantId, string requiredStatus)
        {
            WorkTask? workTask = wtr.GetWorkTaskByID(id);

            if (workTask == null)
            {
                return NotFound("Arbejdsopgaven findes ikke.");
            }

            UserAccount? assistant = uar.GetUserAccountByUserID(assistantId);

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

        /* ValidateRooms():
         * 1. Gennemgår arbejdsopgavens lokaler.
         * 2. Kontrollerer lokalernes rengøringsopgaver.
         * 3. Kontrollerer, om der er dubletter.
         * 4. Returnerer null, hvis valideringen lykkes.
         */
        private IActionResult? ValidateRooms(WorkTask workTask)
        {
            foreach (Room room in workTask.Rooms)
            {
                if (room == null)
                {
                    return BadRequest("Ugyldigt lokale.");
                }

                List<int> taskIds = new();

                foreach (CleaningTask task in room.CleaningTasks)
                {
                    if (task == null)
                    {
                        return BadRequest("Ugyldig rengøringsopgave.");
                    }

                    if (taskIds.Contains(task.Id))
                    {
                        return BadRequest("Rengøringsopgaven er allerede tilføjet.");
                    }

                    taskIds.Add(task.Id);
                }
            }

            return null;
        }
    }
}