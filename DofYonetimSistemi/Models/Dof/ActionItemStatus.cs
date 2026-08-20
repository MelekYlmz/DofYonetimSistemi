using System.ComponentModel.DataAnnotations;

namespace DofYonetimSistemi.Models.Dof
{
    public enum ActionItemStatus
    {
        [Display(Name = "Uygulanmayı Bekliyor")]
        Pending = 1,

        [Display(Name = "Tamamlandı")]
        Completed = 2,
    }
}
