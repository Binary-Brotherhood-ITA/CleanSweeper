using System.ComponentModel.DataAnnotations;

namespace Core
{
    public class AssignWorkTaskRequest
    {
        // Når vi bruger dette objekt i en [ApiController] til at modtage data fra frontend,
        // vil ASP.NET Core automatisk returnere HTTP 400 Bad Request, hvis request-objektet ikke overholder valideringen.
        [Required]
        [MinLength(1, ErrorMessage = "Vælg mindst én assistent.")]
        public List<int> AssistantIds { get; set; } = new();

        [Required(ErrorMessage = "Vælg startdato og tidspunkt.")]
        public DateTime? PlannedStartTime { get; set; }
    }
}