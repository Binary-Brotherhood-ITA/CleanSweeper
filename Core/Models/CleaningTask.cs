using System.ComponentModel.DataAnnotations;

namespace Core
{
    public class CleaningTask
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Du skal indtaste et opgavenavn.")]
        [StringLength(100, ErrorMessage = "Navnet må maks. være 100 tegn.")]
        public string Name { get; set; } = "";
    }
}