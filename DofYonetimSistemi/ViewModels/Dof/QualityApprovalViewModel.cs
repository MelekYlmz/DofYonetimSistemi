using DofYonetimSistemi.Models.Dof;
using System.ComponentModel.DataAnnotations;

namespace DofYonetimSistemi.ViewModels.Dof
{
    public class QualityApprovalViewModel
    {
        [Required]
        public int DofRecordId { get; set; }

        [Required(ErrorMessage = "Karar seçimi zorunludur.")]
        [Display(Name = "Kalite Kararı")]
        public QualityApprovalDecision? Decision { get; set; }

        [Required(ErrorMessage = "Karar açıklaması zorunludur.")]
        [StringLength(2000, MinimumLength = 5, ErrorMessage = "Açıklama en az 5, en fazla 2000 karakter olmalıdır.")]
        [Display(Name = "Karar Açıklaması")]
        public string Comment { get; set; } = string.Empty;
    }
}
