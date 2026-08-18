using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace DofYonetimSistemi.ViewModels.Dof
{
    public class SolutionsTeamViewModel
    {
        [Required]
        public int DofRecordId { get; set; }

        [Required(ErrorMessage = "Çözüm Ekibi yöneticisi seçiniz.")]
        [Display(Name = "Çözüm Ekibi Yöneticisi")]
        public string SolutionsTeamManagerId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Atama açıklaması zorunludur.")]
        [StringLength(1000)]
        [Display(Name = "Atama Açıklaması")]
        public string Note { get; set; } = string.Empty;

        public List<SelectListItem> Managers { get; set; } = new();
    }
}
