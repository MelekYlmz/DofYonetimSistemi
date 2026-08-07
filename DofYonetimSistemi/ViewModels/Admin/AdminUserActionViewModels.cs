using System.ComponentModel.DataAnnotations;

namespace DofYonetimSistemi.ViewModels.Admin
{
    public class EditUserViewModel
    {
        [Required]
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sicil numarası zorunludur.")]
        public string EmployeeNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ad alanı zorunludur.")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Soyad alanı zorunludur.")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta adresi zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        public string Email { get; set; } = string.Empty;

        [Required]
        public int? CompanyId { get; set; }

        [Required]
        public int? FactoryId { get; set; }

        [Required]
        public int? ProductionSiteId { get; set; }

        [Required]
        public int? DepartmentId { get; set; }

        [Required]
        public int? TitleId { get; set; }

        [Required(ErrorMessage = "Sistem rolü seçilmelidir.")]
        public string RoleName { get; set; } = string.Empty;

        public bool CanCreateDof { get; set; }
    }

    public class ResetUserPasswordViewModel
    {
        [Required]
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "Yeni parola zorunludur.")]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "Parola en az 6 karakter olmalıdır.")]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Parola tekrarı zorunludur.")]
        [DataType(DataType.Password)]
        [Compare(nameof(NewPassword), ErrorMessage = "Parolalar birbiriyle eşleşmiyor.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}