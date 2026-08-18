using DofYonetimSistemi.Models.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DofYonetimSistemi.Models.Dof
{
    public class RootCauseAnalysis
    {
        public int Id { get; set; }

        public int DofRecordId { get; set; }

        public DofRecord DofRecord { get; set; } = null!;

        [Required]
        [StringLength(1000)]
        [Display(Name = "Problem neden meydana geldi?")]
        public string RootCause { get; set; } = string.Empty;

        [Required]
        [StringLength(4000)]
        [Display(Name = "Nedenin Açıklaması")]
        public string Explanation { get; set; } = string.Empty;

        [Required]
        public string CreatedByUserId { get; set; } = string.Empty;

        [ForeignKey(nameof(CreatedByUserId))]
        public ApplicationUser CreatedByUser { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }
    }
}