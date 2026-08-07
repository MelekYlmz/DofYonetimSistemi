using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace DofYonetimSistemi.ViewModels.Admin
{
    public class CreateUserViewModel
    {

        [Required(ErrorMessage = "Ad alanı zorunludur.")]
        [Display(Name = "Ad")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Soyad alanı zorunludur.")]
        [Display(Name = "Soyad")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta adresi zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Geçici parola zorunludur.")]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "Parola en az 6 karakter olmalıdır.")]
        [Display(Name = "Geçici Parola")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şirket seçimi zorunludur.")]
        [Display(Name = "Şirket")]
        public int? CompanyId { get; set; }

        [Required(ErrorMessage = "Fabrika seçimi zorunludur.")]
        [Display(Name = "Fabrika")]
        public int? FactoryId { get; set; }

        [Required(ErrorMessage = "Üretim yeri seçimi zorunludur.")]
        [Display(Name = "Üretim Yeri")]
        public int? ProductionSiteId { get; set; }

        [Required(ErrorMessage = "Departman seçimi zorunludur.")]
        [Display(Name = "Departman")]
        public int? DepartmentId { get; set; }

        [Required(ErrorMessage = "Ünvan seçimi zorunludur.")]
        [Display(Name = "Ünvan")]
        public int? TitleId { get; set; }

        [Required(ErrorMessage = "Kullanıcı rolü seçilmelidir.")]
        [Display(Name = "Sistem Rolü")]
        public string RoleName { get; set; } = string.Empty;

        [Display(Name = "DÖF Açabilir")]
        public bool CanCreateDof { get; set; }

        [Display(Name = "Kullanıcı Aktif")]
        public bool IsActive { get; set; } = true;

        public IEnumerable<SelectListItem> Companies { get; set; }
            = Enumerable.Empty<SelectListItem>();

        public IEnumerable<SelectListItem> Factories { get; set; }
            = Enumerable.Empty<SelectListItem>();

        public IEnumerable<SelectListItem> ProductionSites { get; set; }
            = Enumerable.Empty<SelectListItem>();

        public IEnumerable<SelectListItem> Departments { get; set; }
            = Enumerable.Empty<SelectListItem>();

        public IEnumerable<SelectListItem> Titles { get; set; }
            = Enumerable.Empty<SelectListItem>();

        public IEnumerable<SelectListItem> Roles { get; set; }
            = Enumerable.Empty<SelectListItem>();
        public string EmployeeNumber { get; internal set; }
    }
}