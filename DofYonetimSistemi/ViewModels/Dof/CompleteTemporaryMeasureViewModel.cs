using System.ComponentModel.DataAnnotations;

namespace DofYonetimSistemi.ViewModels.Dof
{
    public class CompleteTemporaryMeasureViewModel
    {
        [Required]
        public int TemporaryMeasureId { get; set; }

        [Required(ErrorMessage ="Yapılan işlem açıklaması zorunludur.")]
        [StringLength(
            2000,
            ErrorMessage ="Yapılan işlem açıklaması en fazla 2000 karakter olabilir.")]

        [Display(Name ="Yapılan İşlem Açıklaması")]
        public string CompletionDescription { get; set; } = string.Empty;
    }
}
