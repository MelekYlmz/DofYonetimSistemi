using System.ComponentModel.DataAnnotations;

namespace DofYonetimSistemi.Models.Dof
{
    public enum DofStatus
    {
        [Display(Name = "Taslak")]
        Draft = 1,

        [Display(Name = "Kalite Onayı Bekliyor")]
        QualityApprovalPending = 2,

        [Display(Name = "Düzenleme Bekliyor")]
        RevisionRequested = 3,

        [Display(Name = "Reddedildi")]
        Rejected = 4,

        [Display(Name = "Departman Ataması Bekliyor")]
        DepartmentAssignmentPending = 12,

        [Display(Name = "Geçici Önlem Bekliyor")]
        TemporaryActionPending = 5,

        [Display(Name = "Çözüm Ekibi Ataması Bekliyor")]
        SolutionTeamAssignmentPending = 13,

        [Display(Name = "Kök Neden Analizi Bekliyor")]
        RootCauseAnalysisPending = 14,

        [Display(Name = "Aksiyon Planı Bekliyor")]
        ActionPlanPending = 6,

        [Display(Name = "Uygulama Devam Ediyor")]
        ImplementationInProgress = 7,

        [Display(Name = "Etkinlik Kontrolü Bekliyor")]
        EffectivenessCheckPending = 8,

        [Display(Name = "Kapatma Talebi Bekliyor")]
        ClosureRequestPending = 9,

        [Display(Name = "Kapatma Onayı Bekliyor")]
        ClosureApprovalPending = 10,

        [Display(Name = "Kapatıldı")]
        Closed = 11
    }
}
