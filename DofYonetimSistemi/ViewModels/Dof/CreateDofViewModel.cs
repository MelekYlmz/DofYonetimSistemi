using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace DofYonetimSistemi.ViewModels.Dof
{
    public class CreateDofViewModel
    {
        [Required(ErrorMessage = "Şirket seçimi zorunludur.")]
        [Display(Name = "Şirket")]
        public int? CompanyId { get; set; }

        [Required(ErrorMessage = "Fabrika seçimi zorunludur.")]
        [Display(Name = "Fabrika")]
        public int? FactoryId { get; set; }

        [Required(ErrorMessage = "Üretim yeri seçimi zorunludur.")]
        [Display(Name = "Üretim Yeri")]
        public int? ProductionSiteId { get; set; }

        [Required(ErrorMessage = "İlgili departman seçimi zorunludur.")]
        [Display(Name = "İlgili Departman")]
        public int? DepartmentId { get; set; }

        [Required(ErrorMessage = "İşlem kaynağı zorunludur."), StringLength(100)]
        [Display(Name = "İşlem Kaynağı")]
        public string ProcessSource { get; set; } = string.Empty;

        [Required(ErrorMessage = "DÖF türü zorunludur."), StringLength(100)]
        [Display(Name = "DÖF Türü")]
        public string DofType { get; set; } = string.Empty;

        [Required(ErrorMessage = "DÖF kategorisi zorunludur."), StringLength(100)]
        [Display(Name = "DÖF Kategorisi")]
        public string Category { get; set; } = string.Empty;

        [Required(ErrorMessage = "Bildirim şekli zorunludur."), StringLength(100)]
        [Display(Name = "Bildirim Şekli")]
        public string NotificationMethod { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tespit tarihi zorunludur."), DataType(DataType.Date)]
        [Display(Name = "Tespit Tarihi")]
        public DateTime? DetectionDate { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Başlık zorunludur."), StringLength(200)]
        [Display(Name = "Başlık")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sorunun detaylı açıklaması zorunludur."), StringLength(4000)]
        [Display(Name = "Sorunun Detaylı Açıklaması")]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Ek Dosyalar")]


        //birden fazla dosya yüklenebilmesi için List<IFormFile> kullanıyoruz
        public List<IFormFile> Attachments { get; set; } = new();

        public List<SelectListItem> Companies { get; set; } = new();
        public List<SelectListItem> Factories { get; set; } = new();
        public List<SelectListItem> ProductionSites { get; set; } = new();
        public List<SelectListItem> Departments { get; set; } = new();
    }
}
