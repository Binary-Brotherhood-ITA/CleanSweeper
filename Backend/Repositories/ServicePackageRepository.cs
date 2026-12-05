using System;
using System.Collections.Generic;
using MongoDB.Driver;
using Core;

namespace Backend.Repositories
{
    public class ServicePackageRepository
    {
        private readonly IMongoCollection<ServicePackage> _servicepackages;

        /* Constructor:
         * 1. Modtager databasen gennem Dependency Injection.
         * 2. Vælger ServicePackages collection i databasen.
         * 3. Gemmer collection i feltet _servicepackages.
         */
        public ServicePackageRepository(IMongoDatabase database)
        {
            _servicepackages = database.GetCollection<ServicePackage>("ServicePackages");
        }

        /* Henter alle servicepakker fra databasen.
         * Resultatet gemmes i en liste og returneres.
         */
        public List<ServicePackage> GetAll()
        {
            List<ServicePackage> servicePackages = _servicepackages.Find(package => true).ToList();
            return servicePackages;
        }
        
        /* Søger efter en servicepakke med det angivne id.
         * Hvis servicepakken findes, returneres et ServicePackage-objekt.
         * Ellers returneres null.
         */
        public ServicePackage? GetById(int id)
        {
            ServicePackage? servicePackage = _servicepackages.Find(package => package.Id == id).FirstOrDefault();
            return servicePackage;
        }
        
        /* Opretter en ny servicepakke med et beregnet ID.
         * Finder det højeste eksisterende ID og lægger 1 til.
         * Returnerer true ved succes og false ved databasefejl.
         */
        public bool CreatePackage(ServicePackage servicePackage)
        {
            try
            {
                // Finder servicepakken med det højeste ID i DB
                ServicePackage? highestPackage = _servicepackages.Find(package => true).SortByDescending(package => package.Id).FirstOrDefault();

                // Starter med ID 1
                int nextId = 1;

                // Lægger 1 til det højeste eksisterende ID
                if (highestPackage != null)
                {
                    nextId = highestPackage.Id + 1;
                }

                // Tildeler servicepakken det nye ID
                servicePackage.Id = nextId;

                // Gemmer servicepakken i MongoDB
                _servicepackages.InsertOne(servicePackage);

                return true;
            }
            catch (MongoException ex)
            {
                // Viser databasefejlen i konsollen
                Console.WriteLine("MongoDB fejl: " + ex.Message);
                return false;
            }
        }

        /* Sletter en servicepakke i DB */
        public void Delete(int id)
        {
            _servicepackages.DeleteOne(package => package.Id == id);
        }

        /* Erstatter en servicepakke i DB via id og ny pakke */
        public bool UpdateById(int id, ServicePackage servicePackage)
        {
            try
            {
                ReplaceOneResult result = _servicepackages.ReplaceOne(package => package.Id == id, servicePackage);
                // undersøger om MongoDB fandt et dokument der matchede Id
                return result.MatchedCount > 0;
            }
            catch (MongoException ex)
            {
                Console.WriteLine("MongoDB fejl: " + ex.Message);
                return false;
            }
        }
    }
}