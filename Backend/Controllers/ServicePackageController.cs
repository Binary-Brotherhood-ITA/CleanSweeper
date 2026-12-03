using System.Collections.Generic;
using Core;
using Backend.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/servicepackage")]
    public class ServicePackageController : ControllerBase
    {
        private readonly ServicePackageRepository spr;

        /* Constructor:
         * Modtager repository gennem Dependency Injection.
         * Gemmer ServicePackageRepository i feltet spr.
         */
        public ServicePackageController(ServicePackageRepository servicePackageRepository)
        {
            spr = servicePackageRepository;
        }

        /* HttpGet:
         * Kalder ServicePackageRepository.GetAll().
         * Modtager en liste af alle servicepakker.
         * Listen returneres som JSON i en HTTP-response.
         */
        [HttpGet]
        public IActionResult GetAll()
        {
            List<ServicePackage> servicePackages = spr.GetAll();
            return Ok(servicePackages);
        }

        /* HttpGet:
         * Modtager id på den ønskede servicepakke.
         * Kalder ServicePackageRepository.GetById().
         * Hvis servicepakken findes, returneres Ok() med ServicePackage-objektet.
         * Ellers returneres NotFound().
         */
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            ServicePackage? package = spr.GetById(id);

            if (package != null)
            {
                return Ok(package);
            }
            else
            {
                return NotFound();
            }
        }

        /* HttpPost:
         * Modtager et ServicePackage-objekt fra HTTP-requesten.
         * Kontrollerer Servicepakkens navn.
         * Returnerer BadRequest() ved ugyldige oplysninger.
         * Returnerer Ok() med servicepakken ved succes eller StatusCode(500) ved databasefejl.
         */
        [HttpPost]
        public IActionResult Create(ServicePackage servicePackage)
        {
            // Kontrollerer servicepakkens navn
            if (string.IsNullOrWhiteSpace(servicePackage.Name))
            {
                return BadRequest("Servicepakken skal have et navn.");
            }
            if (servicePackage.CleaningTasks == null)
            {
                return BadRequest("Listen med rengøringsopgaver til servicepakken mangler.");
            }

            // Gemmer servicepakken med rengøringsopgaverne som embedded documents
            bool createdPackage = spr.CreatePackage(servicePackage);

            if (createdPackage)
            {
                return Ok(servicePackage);
            }
            else
            {
                return StatusCode(500);
            }
        }
    }
}