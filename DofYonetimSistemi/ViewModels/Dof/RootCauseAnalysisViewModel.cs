using System.ComponentModel.DataAnnotations;

namespace DofYonetimSistemi.ViewModels.Dof
{
    public class RootCauseAnalysisViewModel
    {
        public int DofRecordId { get; set; }

        [Required(ErrorMessage = "Problemin neden meydana geldiğini yazınız.")]
        [StringLength(
            1000,
            ErrorMessage = "Kök neden en fazla 1000 karakter olabilir.")]
        [Display(Name = "Problem neden meydana geldi?")]
        public string RootCause { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nedenin açıklamasını yazınız.")]
        [StringLength(
            4000,
            ErrorMessage = "Nedenin açıklaması en fazla 4000 karakter olabilir.")]
        [Display(Name = "Nedenin Açıklaması")]
        public string Explanation { get; set; } = string.Empty;
    }
}