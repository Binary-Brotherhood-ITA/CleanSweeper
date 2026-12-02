
using System.ComponentModel.DataAnnotations;

namespace Core
{
    public class WorkTask
    {
        public int Id { get; set; }
        public int CreatedByUserID { get; set; }

        [Required(ErrorMessage = "Du skal indtaste en adresse.")]
        public string Address { get; set; } = "";

        [Required(ErrorMessage = "Du skal indtaste en kontaktperson.")]
        public string? ContactName { get; set; }

        public string? ContactPhone { get; set; }
        public string? WorkTaskNote { get; set; }

        [Range(1, 100000, ErrorMessage = "Arbejdstiden skal være større end 0.")]
        public int? EstWorkTime { get; set; }

        public int? AssignedToUserID { get; set; }

        // Planlagt starttidspunkt
        public DateTime? PlannedStartTime { get; set; }

        // Faktisk start- og sluttidspunkt
        public DateTime? TaskStartedAt { get; set; }
        public DateTime? TaskEndedAt { get; set; }

        // Arbejdsopgavens status
        public string Status { get; set; } = "Unassigned";
    }
}
