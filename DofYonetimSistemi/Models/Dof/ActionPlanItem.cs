using DofYonetimSistemi.Models.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DofYonetimSistemi.Models.Dof
{
    public class ActionPlanItem
    {
        public int Id { get; set; }
        public int DofRecordId { get; set; }
        public DofRecord DofRecord { get; set; } = null!;

        [Required]
        [StringLength(2000)]
        [Display(Name = "Yapılacak Aksiyon")]
        public string ActionDescription { get; set; } = string.Empty;


        [Required]
        [Display(Name = "Sorumlu Kullanıcı")]
        public string ResponsibleUserId { get; set; } = string.Empty;

        [ForeignKey(nameof(ResponsibleUserId))]
        public ApplicationUser ResponsibleUser { get; set; } = null!;

        [DataType(DataType.Date)]
        [Display(Name = "Planlanan Tamamlanma Tarihi")]
        public DateTime PlannedCompletionDate { get; set; }

        [Display(Name = "Aksiyon Önceliği")]
        public ActionPriority Priority { get; set; } = ActionPriority.Medium;

        [Display(Name = "Aksiyon Durumu")]
        public ActionItemStatus Status { get; set; } = ActionItemStatus.Pending;

        [Required]
        public string CreatedByUserId { get; set; } = string.Empty;

        [ForeignKey(nameof(CreatedByUserId))]
        public ApplicationUser CreatedByUser { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        [StringLength(2000)]
        [Display(Name = "Aksiyon Tamamlanma Açıklaması")]
        public string? CompletionDescription { get; set; }

        public string? CompletedByUserId { get; set; }

        [ForeignKey(nameof(CompletedByUserId))]
        public ApplicationUser? CompletedByUser { get; set; }

        public DateTime? CompletedAt { get; set; }
    }
}
