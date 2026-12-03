using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace Core
{
    public class ServicePackage
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Du skal indtaste et navn på servicepakken.")]
        [StringLength(100, ErrorMessage = "Navnet må maks. være 100 tegn.")]
        public string Name { get; set; }
        public List<CleaningTask> CleaningTasks { get; set; } = new();
    }
}