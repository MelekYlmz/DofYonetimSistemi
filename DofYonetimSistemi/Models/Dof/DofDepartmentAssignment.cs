using DofYonetimSistemi.Models.Identity;
using System.ComponentModel.DataAnnotations;

namespace DofYonetimSistemi.Models.Dof
{
    public class DofDepartmentAssignment
    {
        public int Id { get; set; }
        public int DofRecordId { get; set; }
        public DofRecord DofRecord { get; set; } = null!;

        [Required]
        public string AssignedManagerId { get; set; } = string.Empty;
        public ApplicationUser AssignedManager { get; set; } = null!;

        [Required]
        public string AssignedByUserId { get; set; } = string.Empty;
        public ApplicationUser AssignedByUser { get; set; } = null!;

        [Required, StringLength(1000)]
        public string Note { get; set; } = string.Empty;

        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    }
}
