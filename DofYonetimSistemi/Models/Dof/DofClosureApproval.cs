using DofYonetimSistemi.Models.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DofYonetimSistemi.Models.Dof
{
    public class DofClosureApproval
    {
        public int Id { get; set; }

        public int DofRecordId { get; set; }

        public DofRecord DofRecord { get; set; } = null!;

        [Required]
        [StringLength(2000)]
        [Display(Name = "Kapatma Açıklaması")]
        public string ClosureNote { get; set; } = string.Empty;

        [Required]
        public string ApprovedByUserId { get; set; } = string.Empty;

        [ForeignKey(nameof(ApprovedByUserId))]
        public ApplicationUser ApprovedByUser { get; set; } = null!;

        [Display(Name = "Kapatılma Tarihi")]
        public DateTime ApprovedAt { get; set; } = DateTime.UtcNow;
    }
}