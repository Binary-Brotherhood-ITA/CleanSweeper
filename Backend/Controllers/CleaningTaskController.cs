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
        private readonly RoomRepository rr;
        
        
        /* Constructor:
         * Modtager begge repositories gennem Dependency Injection.
         * Gemmer CleaningTaskRepository i feltet ctr.
         * Gemmer RoomRepository i feltet rr.
         */
        public CleaningTaskController(CleaningTaskRepository cleaningTaskRepository, RoomRepository roomRepository)
        {
            ctr = cleaningTaskRepository;
            rr = roomRepository;
        }
        
        /* HttpGet:
         * Kalder CleaningTaskRepository.GetAll().
         * Modtager en liste af alle rengøringsopgaver.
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
         * Hvis opgaven findes, returneres Ok() med objektet.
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
         * Kalder Create() i repositoryet.
         * Returnerer Ok() ved succes eller StatusCode(500) ved databasefejl.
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
         * Kontrollerer, om rengøringsopgaven eksisterer.
         * Kontrollerer, om opgaven er tilknyttet et lokale.
         * Hvis opgaven ikke anvendes, slettes den fra databasen.
         */
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            CleaningTask? cleaningTask = ctr.GetById(id);

            if (cleaningTask == null)
            {
                return NotFound();
            }

            bool inUse = rr.IsCleaningTaskInUse(id);

            if (inUse == true)
            {
                return Conflict("Rengøringsopgaven er tilknyttet et lokale.");
            }

            ctr.Delete(id);

            return Ok();
        }
        
    }
    
    
}