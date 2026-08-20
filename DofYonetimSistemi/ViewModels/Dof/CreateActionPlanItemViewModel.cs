using DofYonetimSistemi.Models.Dof;
using System.ComponentModel.DataAnnotations;

namespace DofYonetimSistemi.ViewModels.Dof
{
    public class CreateActionPlanItemViewModel
    {
        public int DofRecordId { get; set; }

        [Required(ErrorMessage = "Aksiyon açıklaması gereklidir.")]
        [StringLength(2000, 
            ErrorMessage = "Aksiyon açıklaması en fazla 2000 karakter olabilir.")]
        [Display(Name = "Yapılacak Aksiyon Açıklaması")]
        public string ActionDescription { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sorumlu kullanıcı seçiniz.")]
        [Display(Name = "Sorumlu Kullanıcı")]
        public string ResponsibleUserId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Planlanan tamamlanma tarihi gereklidir.")]
        [DataType(DataType.Date)]
        [Display(Name = "Planlanan Tamamlanma Tarihi")]
        public DateTime? PlannedCompletionDate { get; set; }

        [Required(ErrorMessage = "Aksiyon önceliği seçiniz.")]
        [Display(Name = "Aksiyon Önceliği")]
        public ActionPriority? Priority { get; set; }
    }
}
