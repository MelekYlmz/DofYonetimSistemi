using DofYonetimSistemi.Models.Organization;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DofYonetimSistemi.Models.Identity
{
    public class ApplicationUser : IdentityUser
    {
        [Required(ErrorMessage = "Ad zorunludur.")]
        [StringLength(75)]
        [Display(Name = "Ad")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Soyad zorunludur.")]
        [StringLength(75)]
        [Display(Name = "Soyad")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sicil numarası zorunludur.")]
        [StringLength(50)]
        [Display(Name = "Sicil Numarası")]
        public string EmployeeNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şirket seçimi zorunludur.")]
        [Display(Name = "Şirket")]
        public int CompanyId { get; set; }

        [ForeignKey(nameof(CompanyId))]
        public Company Company { get; set; } = null!;

        [Required(ErrorMessage = "Fabrika seçimi zorunludur.")]
        [Display(Name = "Fabrika")]
        public int FactoryId { get; set; }

        [ForeignKey(nameof(FactoryId))]
        public Factory Factory { get; set; } = null!;

        [Required(ErrorMessage = "Üretim yeri seçimi zorunludur.")]
        [Display(Name = "Üretim Yeri")]
        public int ProductionSiteId { get; set; }

        [ForeignKey(nameof(ProductionSiteId))]
        public ProductionSite ProductionSite { get; set; } = null!;

        [Required(ErrorMessage = "Departman seçimi zorunludur.")]
        [Display(Name = "Departman")]
        public int DepartmentId { get; set; }

        [ForeignKey(nameof(DepartmentId))]
        public Department Department { get; set; } = null!;

        [Required(ErrorMessage = "Ünvan seçimi zorunludur.")]
        [Display(Name = "Ünvan")]
        public int TitleId { get; set; }

        [ForeignKey(nameof(TitleId))]
        public Title Title { get; set; } = null!;

        [Display(Name = "Yönetici")]
        public string? ManagerId { get; set; }

        [ForeignKey(nameof(ManagerId))]
        public ApplicationUser? Manager { get; set; }

        public ICollection<ApplicationUser> Subordinates { get; set; }
            = new List<ApplicationUser>();

        [Display(Name = "DÖF Açabilir mi?")]
        public bool CanCreateDof { get; set; } = false;

        [Display(Name = "Aktif mi?")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Oluşturulma Tarihi")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Display(Name = "Güncellenme Tarihi")]
        public DateTime? UpdatedAt { get; set; }

        [Display(Name = "Son Giriş Tarihi")]
        public DateTime? LastLoginAt { get; set; }

        [NotMapped]
        [Display(Name = "Ad Soyad")]
        public string FullName => $"{FirstName} {LastName}";
    }
}