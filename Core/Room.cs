using System.ComponentModel.DataAnnotations;

namespace Core
{
    public class Room
    {
        public int Id { get; set; }
        public int WorkTaskID { get; set; }

        [Required(ErrorMessage = "Indtast lokalets navn.")]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "Indtast lokalets type.")]
        public string Type { get; set; } = "";

        public string? RoomNote { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "Vælg mindst én rengøringsopgave.")]
        public List<CleaningTask> CleaningTasks { get; set; } = new();
    }
}