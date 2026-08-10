using System.ComponentModel.DataAnnotations;

namespace DofYonetimSistemi.ViewModels.Dof
{
    public class CreateTemporaryMeasureViewModel
    {
        [Required]
        public int DofRecordId { get; set; }

        [Required(ErrorMessage = "Geçici önlem açıklaması zorunludur.")]
        [StringLength(
            2000,
            ErrorMessage = "Geçici önlem açıklaması en fazla 2000 karakter olabilir")]

        [Display(Name ="Geçici Önlem Açıklaması")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sorumlu kullanıcı seçilmelidir.")]
        [Display(Name = "Sorumlu Kullanıcı")]
        public string ResponsibleUserId { get; set; } = string.Empty;

        [Required(ErrorMessage ="Planlanan bitiş tarihi seçilmelidir.")]
        [DataType(DataType.Date)]
        [Display(Name ="Planlanan Bitiş Tarihi")]
        public DateTime? PlannedCompletionDate { get; set; }
    }
}
