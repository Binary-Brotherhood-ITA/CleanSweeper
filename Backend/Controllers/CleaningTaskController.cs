using Core;
using Backend.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [ApiController]
    [Route("/api/cleaningtask")]
    public class CleaningTaskController : ControllerBase
    {
        private readonly CleaningTaskRepository ctr;

        /* Constructor:
         * Modtager repository gennem Dependency Injection.
         * Gemmer CleaningTaskRepository i feltet ctr.
         */
        public CleaningTaskController(CleaningTaskRepository cleaningTaskRepository)
        {
            ctr = cleaningTaskRepository;
        }

        /* HttpGet:
         * Kalder CleaningTaskRepository.GetAll().
         * Modtager en liste af alle rengøringsopgaver i kataloget.
         * Listen returneres som JSON i en HTTP-response.
         */
        [HttpGet]
        public IActionResult GetAll()
        {
            List<CleaningTask> cleaningTasks = ctr.GetAll();
            return Ok(cleaningTasks);
        }

        /* HttpGet:
         * Modtager id på den ønskede rengøringsopgave.
         * Kalder CleaningTaskRepository.GetById().
         * Hvis opgaven findes i kataloget, returneres Ok() med objektet.
         * Ellers returneres NotFound().
         */
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            CleaningTask? cleaningTask = ctr.GetById(id);

            if (cleaningTask != null)
            {
                return Ok(cleaningTask);
            }
            else
            {
                return NotFound();
            }
        }

        /* HttpPost:
         * Kontrollerer, om rengøringsopgaven har et gyldigt navn.
         * Returnerer BadRequest(), hvis navnet er tomt.
         * Kalder Create() i repositoryet.
         * Returnerer Ok() med objektet ved succes eller StatusCode(500) ved databasefejl.
         */
        [HttpPost]
        public IActionResult Create(CleaningTask cleaningTask)
        {
            // Kontrollerer, om navnet er tomt
            if (string.IsNullOrWhiteSpace(cleaningTask.Name))
            {
                return BadRequest("Rengøringsopgaven skal have et navn.");
            }

            bool created = ctr.Create(cleaningTask);

            if (created == true)
            {
                return Ok(cleaningTask);
            }
            else
            {
                return StatusCode(500);
            }
        }

        /* HttpDelete:
         * Kontrollerer, om rengøringsopgaven eksisterer i kataloget.
         * Returnerer NotFound(), hvis opgaven ikke findes.
         * Sletter opgaven fra kataloget og returnerer Ok().
         * Eksisterende lokaler beholder deres embedded kopier af opgaven.
         */
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            CleaningTask? cleaningTask = ctr.GetById(id);

            if (cleaningTask == null)
            {
                return NotFound();
            }

            ctr.Delete(id);

            return Ok();
        }
    }
}