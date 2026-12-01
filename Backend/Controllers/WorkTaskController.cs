using Microsoft.AspNetCore.Mvc;
using Backend.Repositories;
using Core;

namespace Backend.Controllers
{
    [ApiController] // fortæller ASP.NET, at det er en API-controller
    [Route("api/worktask")] // definerer grundadressen for controllerens endpoints
    public class WorkTaskController : ControllerBase
    {
        private readonly WorkTaskRepository wtr; // en reference til repository

        // Constructor: modtager repository gennem Dependency Injection
        public WorkTaskController(WorkTaskRepository workTaskRepository)
        {
            wtr = workTaskRepository;
        }

        /* HttpPost:
         * Kalder WorkTaskRepository.CreateWorkTask
         * Modtager en bool created, som returneres til frontend.
         */
        [HttpPost]
        public IActionResult CreateWorkTask(WorkTask workTask)
        {
            bool created = wtr.CreateWorkTask(workTask);

            if (created)
            {
                return Ok(workTask);
            }
            else
            {
                return BadRequest();
            }
        }
    }
}