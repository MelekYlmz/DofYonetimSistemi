using DofYonetimSistemi.Models.Organization;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DofYonetimSistemi.Models.Organization
{
    public class Factory
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Fabrika adı zorunludur.")]
        [StringLength(150)]
        [Display(Name = "Fabrika Adı")]
        public string Name { get; set; } = string.Empty;

        [StringLength(50)]
        [Display(Name = "Fabrika Kodu")]
        public string? Code { get; set; }

        [StringLength(250)]
        [Display(Name = "Adres")]
        public string? Address { get; set; }

        [StringLength(100)]
        [Display(Name = "Şehir")]
        public string? City { get; set; }

        [Display(Name = "Aktif mi?")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Oluşturulma Tarihi")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Display(Name = "Güncellenme Tarihi")]
        public DateTime? UpdatedAt { get; set; }

        // Fabrikanın bağlı olduğu şirket
        [Required(ErrorMessage = "Şirket seçimi zorunludur.")]
        [Display(Name = "Şirket")]
        public int CompanyId { get; set; }

        [ForeignKey(nameof(CompanyId))]
        public Company Company { get; set; } = null!;

        // Fabrikaya bağlı üretim yerleri
        public ICollection<ProductionSite> ProductionSites { get; set; }
            = new List<ProductionSite>();
    }
}