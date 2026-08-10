using System.ComponentModel.DataAnnotations;

namespace DofYonetimSistemi.Models.Dof
{
    public enum TemporaryMeasureStatus
    {
      [Display(Name = "Beklemede")]
      Pending = 1,

      [Display(Name = "Tamamlandı")]
      Completed = 2
        
    }
}
