using DofYonetimSistemi.Models.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DofYonetimSistemi.Models.Dof
{
    public class DofQualityApproval
    {
        public int Id { get; set; }

        public int DofRecordId { get; set; }
        public DofRecord DofRecord { get; set; } = null!;

        public QualityApprovalDecision Decision { get; set; }

        [Required, StringLength(2000)]
        [Display(Name = "Karar Açıklaması")]
        public string Comment { get; set; } = string.Empty;

        [Required]
        public string DecidedByUserId { get; set; } = string.Empty;

        [ForeignKey(nameof(DecidedByUserId))]
        public ApplicationUser DecidedByUser { get; set; } = null!;

        public DateTime DecidedAt { get; set; } = DateTime.UtcNow;
    }
}
