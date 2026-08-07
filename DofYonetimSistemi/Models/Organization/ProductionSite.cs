using DofYonetimSistemi.Models.Organization;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DofYonetimSistemi.Models.Organization
{
    public class ProductionSite
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Üretim yeri adı zorunludur.")]
        [StringLength(150)]
        [Display(Name = "Üretim Yeri Adı")]
        public string Name { get; set; } = string.Empty;

        [StringLength(50)]
        [Display(Name = "Üretim Yeri Kodu")]
        public string? Code { get; set; }

        [StringLength(250)]
        [Display(Name = "Açıklama")]
        public string? Description { get; set; }

        [Display(Name = "Aktif mi?")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Oluşturulma Tarihi")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Display(Name = "Güncellenme Tarihi")]
        public DateTime? UpdatedAt { get; set; }

        // Üretim yerinin bağlı olduğu fabrika
        [Required(ErrorMessage = "Fabrika seçimi zorunludur.")]
        [Display(Name = "Fabrika")]
        public int FactoryId { get; set; }

        [ForeignKey(nameof(FactoryId))]
        public Factory Factory { get; set; } = null!;

        // Üretim yerine bağlı departmanlar
        public ICollection<Department> Departments { get; set; }
            = new List<Department>();
    }
}