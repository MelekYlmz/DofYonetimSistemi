using DofYonetimSistemi.Models.Identity;
using DofYonetimSistemi.Models.Organization;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DofYonetimSistemi.Models.Dof
{
    public class DofRecord
    {
        public int Id { get; set; }

        [Required, StringLength(30)]
        [Display(Name = "DÖF Numarası")]
        public string DofNumber { get; set; } = string.Empty;

        [Required, StringLength(200)]
        [Display(Name = "Başlık")]
        public string Title { get; set; } = string.Empty;

        [Required, StringLength(4000)]
        [Display(Name = "Sorunun Detaylı Açıklaması")]
        public string Description { get; set; } = string.Empty;

        [Required, StringLength(100)]
        [Display(Name = "İşlem Kaynağı")]
        public string ProcessSource { get; set; } = string.Empty;

        [Required, StringLength(100)]
        [Display(Name = "DÖF Türü")]
        public string DofType { get; set; } = string.Empty;

        [Required, StringLength(100)]
        [Display(Name = "DÖF Kategorisi")]
        public string Category { get; set; } = string.Empty;

        [Required, StringLength(100)]
        [Display(Name = "Bildirim Şekli")]
        public string NotificationMethod { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        [Display(Name = "Tespit Tarihi")]
        public DateTime DetectionDate { get; set; }

        [Display(Name = "Mevcut Süreç")]
        public DofStatus Status { get; set; } = DofStatus.QualityApprovalPending;

        public int CompanyId { get; set; }
        public Company Company { get; set; } = null!;

        public int FactoryId { get; set; }
        public Factory Factory { get; set; } = null!;

        public int ProductionSiteId { get; set; }
        public ProductionSite ProductionSite { get; set; } = null!;

        public int DepartmentId { get; set; }
        public Department Department { get; set; } = null!;

        [Required]
        public string CreatedByUserId { get; set; } = string.Empty;

        [ForeignKey(nameof(CreatedByUserId))]
        public ApplicationUser CreatedByUser { get; set; } = null!;

        [Display(Name = "Oluşturulma Tarihi")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        public ICollection<DofQualityApproval> QualityApprovals { get; set; } = new List<DofQualityApproval>();
        public ICollection<DofDepartmentAssignment> DepartmentAssignments { get; set; } = new List<DofDepartmentAssignment>();

        public ICollection<SolutionTeamAssignment> SolutionTeamAssignments { get; set; } = new List<SolutionTeamAssignment>();

        //her DÖF kaydının tek bir kök neden analizine sahip olabileceğini belirtir.
        public RootCauseAnalysis? RootCauseAnalysis { get; set; }


        //Burada koleksiyon kullanmamızın nedeni, bir DÖF’e birden fazla aksiyon eklenebilmesidir
        public ICollection<ActionPlanItem> ActionPlanItems { get; set; } = new List<ActionPlanItem>();

        // Bir DÖF kaydının bir kapatma onayı olabilir.
        public DofClosureApproval? ClosureApproval { get; set; }


        [Display(Name = "Geçici Önlem Gerekli mi?")]
        public bool? TemporaryMeasureRequired { get; set; }

        [StringLength(2000)]
        [Display(Name = "Geçici Önlem Gerekli Değil Gerekçesi")]
        public string? TemporaryMeasureNotRequiredReason { get; set; }

        [Display(Name = "Geçici Önlem Kararını Veren Kullanıcı")]
        public string? TemporaryMeasureDecisionByUserId { get; set; }

        [ForeignKey(nameof(TemporaryMeasureDecisionByUserId))] 
        public ApplicationUser? TemporaryMeasureDecisionByUser { get; set; }

        [Display(Name = "Geçici Önlem Karar Tarihi")]
        public DateTime? TemporaryMeasureDecisionDate { get; set; }

        public ICollection<TemporaryMeasure> TemporaryMeasures { get; set; } = new List<TemporaryMeasure>();

        public ICollection<DofAttachment> Attachments { get; set; } = new List<DofAttachment>();

    }
}
