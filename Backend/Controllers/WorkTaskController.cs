using Microsoft.AspNetCore.Mvc;
using Backend.Repositories;
using Core;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/worktask")]
    public class WorkTaskController : ControllerBase
    {
        private readonly WorkTaskRepository wtr;

        // Modtager repository gennem Dependency Injection
        public WorkTaskController(WorkTaskRepository workTaskRepository)
        {
            wtr = workTaskRepository;
        }
        
        /* GetCompletedWorkTasks() (US-31):
         * 1. Kalder repository for at hente afsluttede arbejdsopgaver.
         * 2. Gemmer arbejdsopgaverne i en liste.
         * 3. Returnerer listen med HTTP 200 OK.
         */
        [HttpGet("completed")]
        public IActionResult GetCompletedWorkTasks()
        {
            List<WorkTask> workTasks = wtr.GetCompletedWorkTasks();

            return Ok(workTasks);
        }

        // Opretter en arbejdsopgave (US-18, US-19, US-24)
        [HttpPost]
        public IActionResult CreateWorkTask(WorkTask workTask)
        {
            // Kontrollerer, at adressen er udfyldt
            if (string.IsNullOrWhiteSpace(workTask.Address))
            {
                return BadRequest("Arbejdsopgaven skal have en adresse.");
            }

            // Kontrollerer den estimerede arbejdstid
            if (workTask.EstWorkTime == null)
            {
                return BadRequest("Du skal indtaste estimeret arbejdstid.");
            }

            if (workTask.EstWorkTime <= 0)
            {
                return BadRequest("Arbejdstiden skal være større end 0.");
            }

            // Gemmer arbejdsopgaven i databasen
            WorkTask? created = wtr.CreateWorkTask(workTask);

            if (created != null)
            {
                // Returnerer arbejdsopgaven med det genererede ID
                return Ok(created);
            }
            else
            {
                return StatusCode(500);
            }
        }
    }
}