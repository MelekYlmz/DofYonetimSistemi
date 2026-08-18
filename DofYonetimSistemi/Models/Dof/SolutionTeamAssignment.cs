using DofYonetimSistemi.Models.Identity;
using System.ComponentModel.DataAnnotations;

namespace DofYonetimSistemi.Models.Dof
{
    public class SolutionTeamAssignment
    {
        public int Id { get; set; }
        public int DofRecordId { get; set; }
        public DofRecord DofRecord { get; set; } = null!;

        [Required]
        public string SolutionTeamManagerId { get; set; } = string.Empty;
        public ApplicationUser SolutionManager { get; set; } = null!;

        [Required]
        public string SolutionTeamByUserId { get; set; } = string.Empty;
        public ApplicationUser SolutionByUser { get; set; } = null!;

        [Required, StringLength(1000)]
        public string Note { get; set; } = string.Empty;

        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    }
}
