using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace DofYonetimSistemi.ViewModels.Dof
{
    public class DepartmentAssignmentViewModel
    {
        [Required]
        public int DofRecordId { get; set; }

        [Required(ErrorMessage = "Departman yöneticisi seçiniz.")]
        [Display(Name = "Departman Yöneticisi")]
        public string AssignedManagerId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Atama açıklaması zorunludur.")]
        [StringLength(1000)]
        [Display(Name = "Atama Açıklaması")]
        public string Note { get; set; } = string.Empty;

        public List<SelectListItem> Managers { get; set; } = new();
        public string? SolutionsTeamManagerId { get; internal set; }
    }
}
