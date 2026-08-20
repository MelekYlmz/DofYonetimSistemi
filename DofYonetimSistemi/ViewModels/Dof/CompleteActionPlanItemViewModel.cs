using System.ComponentModel.DataAnnotations;

namespace DofYonetimSistemi.ViewModels.Dof
{
    public class CompleteActionPlanItemViewModel
    {
        public int ActionPlanItemId { get; set; }

        [Required(ErrorMessage = "Tamamlanma açıklamasını yazınız.")]
        [StringLength(
            2000,
            ErrorMessage = "Tamamlanma açıklaması en fazla 2000 karakter olabilir.")]
        [Display(Name = "Tamamlanma Açıklaması")]
        public string CompletionDescription { get; set; }
            = string.Empty;
    }
}