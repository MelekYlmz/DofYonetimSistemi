using System.ComponentModel.DataAnnotations;

namespace DofYonetimSistemi.ViewModels.Dof
{
    public class TemporaryMeasureDecisionViewModel
    {
        [Required]
        public int DofRecordId { get; set; }

        [Required(ErrorMessage = "Geçici önlem kararı seçilmedilir.")]
        [Display(Name ="Geçici Önlem Gerekli mi?")]
        public bool? TemporaryMeasureRequired { get; set; }

        [StringLength(2000,
            ErrorMessage ="Gerekçe en fazla 2000 karakter olabilir.")]
        [Display(Name ="Geçici Önlem Gerekli Değil Gerekçesi")]
        public string? NotRequiredReason { get; set; }
    }
}