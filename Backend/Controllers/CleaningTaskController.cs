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
         * Modtager CleaningTaskRepository gennem Dependency Injection.
         * Gemmer repositoryet i feltet ctr.
         */
        public CleaningTaskController(CleaningTaskRepository cleaningTaskRepository)
        {
            ctr = cleaningTaskRepository;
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
         * Modtager et CleaningTask objekt fra HTTP-request.
         * Kalder CleaningTaskRepository.Create().
         * Gemmer rengøringsopgaven i databasen gennem repositoryet.
         * Returnerer Ok() med den oprettede rengøringsopgave.
         */
        [HttpPost]
        public IActionResult Create(CleaningTask cleaningTask)
        {
            ctr.Create(cleaningTask);
            return Ok(cleaningTask);
        }
        
        /* HttpDelete:
         * Modtager id på den rengøringsopgave, der skal slettes.
         * Kalder GetById() for at kontrollere, om opgaven findes.
         * Hvis opgaven findes, kaldes Delete(), og der returneres Ok().
         * Ellers returneres NotFound().
         */
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            CleaningTask? cleaningTask = ctr.GetById(id);

            if (cleaningTask != null)
            {
                ctr.Delete(id);
                return Ok();
            }
            else
            {
                return NotFound();
            }
        }
    }
    
    
}