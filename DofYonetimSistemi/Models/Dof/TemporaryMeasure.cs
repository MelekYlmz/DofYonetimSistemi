using DofYonetimSistemi.Models.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DofYonetimSistemi.Models.Dof
{
    public class TemporaryMeasure
    {
        public int Id { get; set; }

        public int DofRecordId { get; set; }

        [ForeignKey(nameof(DofRecordId))]
        public DofRecord DofRecord { get; set; } = null!;

        [Required(ErrorMessage ="Geçici önlem alması zorunludur.")]
        [StringLength(2000)]
        [Display(Name = "Geçici Önlem Açıklaması")]

        public string Description { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Sorumlu Kullanıcı")]
        public string ResponsibleUserId { get; set; } = string.Empty;

        [ForeignKey(nameof(ResponsibleUserId))]
        public ApplicationUser ResponsibleUser { get; set; } = null!;

        [DataType(DataType.Date)]
        [Display(Name = "Planlanan Bitiş Tarihi")]
        public DateTime PlannedCompletionDate { get; set; }

        [Display(Name ="Durum")]
        public TemporaryMeasureStatus Status { get; set; } = TemporaryMeasureStatus.Pending;

        [StringLength(2000)]
        [Display(Name = "Yapılan İşlem Açıklaması")]
        public string? CompletionDescription { get; set; }

        [Display(Name = "Gerçekleşen Tamamlanma Tarihi")]
        public DateTime? ActualCompletionDate { get; set; }

        [Display(Name = "Tamamlayan Kullanıcı")]
        public string? CompletedByUserId { get; set; }

        [ForeignKey(nameof(CompletedByUserId))]
        public ApplicationUser? CompletedByUser { get; set; }

        [Required]
        [Display(Name = "Oluşturan Kullanıcı")]
        public string CreatedByUserId { get; set; } = string.Empty;

        [ForeignKey(nameof(CreatedByUserId))]
        public ApplicationUser CreatedByUser { get; set; } = null!;

        [Display(Name = "Oluşturulma Tarihi")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;


    }
}
