using System.ComponentModel.DataAnnotations;

namespace DofYonetimSistemi.ViewModels.Dof
{
    public class ApproveDofClosureViewModel
    {
        public int DofRecordId { get; set; }

        [Required(ErrorMessage = "Kapatma açıklaması zorunludur.")]
        [StringLength(
            2000,
            ErrorMessage = "Kapatma açıklaması en fazla 2000 karakter olabilir.")]
        [Display(Name = "Kapatma Açıklaması")]
        public string ClosureNote { get; set; } = string.Empty;
    }
}