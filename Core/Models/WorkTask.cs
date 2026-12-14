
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

        [Required(ErrorMessage = "Du skal indtaste estimeret arbejdstid.")]
        [Range(1, 100000, ErrorMessage = "Arbejdstiden skal være større end 0.")]
        public int? EstWorkTime { get; set; }
        public int? AssignedToUserID { get; set; } = new();
        public DateTime? PlannedStartTime { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public string Status { get; set; } = "Unassigned";
        [Required]
        [MinLength(1, ErrorMessage = "Tilføj mindst ét lokale.")]
        public List<Room> Rooms { get; set; } = new();

        // beregner estimeret sluttidspunkt ud fra start tid og estimeret arbejdstid. Returnerer DateTime?
        public DateTime? GetEstimatedEndTime()
        {
            if (PlannedStartTime == null || EstWorkTime == null)
            {
                return null;
            }

            return PlannedStartTime.Value.AddMinutes(EstWorkTime.Value);
        }
    }
}
