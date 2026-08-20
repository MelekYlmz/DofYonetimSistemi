using System.ComponentModel.DataAnnotations;

namespace DofYonetimSistemi.Models.Dof
{
    public enum ActionPriority
    {
        [Display(Name = "Düşük")]
        Low = 1,

        [Display(Name = "Orta")]
        Medium = 2,

        [Display(Name = "Yüksek")]
        High = 3
    }
}
    