using System.ComponentModel.DataAnnotations;

namespace DofYonetimSistemi.Models.Dof
{
    public enum QualityApprovalDecision
    {
        [Display(Name = "Onaylandı")]
        Approved = 1,

        [Display(Name = "Reddedildi")]
        Rejected = 2,

        [Display(Name = "Düzenlemeye Gönderildi")]
        RevisionRequested = 3
    }
}
