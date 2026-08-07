using DofYonetimSistemi.Models.Organization;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DofYonetimSistemi.Models.Organization
{
    public class Department
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Departman adı zorunludur.")]
        [StringLength(150)]
        [Display(Name = "Departman Adı")]
        public string Name { get; set; } = string.Empty;

        [StringLength(50)]
        [Display(Name = "Departman Kodu")]
        public string? Code { get; set; }

        [StringLength(250)]
        [Display(Name = "Açıklama")]
        public string? Description { get; set; }

        [Display(Name = "Kalite Departmanı mı?")]
        public bool IsQualityDepartment { get; set; } = false;

        [Display(Name = "Aktif mi?")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Oluşturulma Tarihi")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Display(Name = "Güncellenme Tarihi")]
        public DateTime? UpdatedAt { get; set; }

        // Departmanın bağlı olduğu üretim yeri
        [Required(ErrorMessage = "Üretim yeri seçimi zorunludur.")]
        [Display(Name = "Üretim Yeri")]
        public int ProductionSiteId { get; set; }

        [ForeignKey(nameof(ProductionSiteId))]
        public ProductionSite ProductionSite { get; set; } = null!;

        // Departmanda kullanılabilecek ünvanlar
        public ICollection<DepartmentTitle> DepartmentTitles { get; set; }
            = new List<DepartmentTitle>();
    }
}