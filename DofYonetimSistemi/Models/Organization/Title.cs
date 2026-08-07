using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DofYonetimSistemi.Models.Organization
{
    public class Title
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ünvan adı zorunludur.")]
        [StringLength(150)]
        [Display(Name = "Ünvan Adı")]
        public string Name { get; set; } = string.Empty;

        [StringLength(50)]
        [Display(Name = "Ünvan Kodu")]
        public string? Code { get; set; }

        [StringLength(250)]
        [Display(Name = "Açıklama")]
        public string? Description { get; set; }

        [Display(Name = "Yönetici Ünvanı mı?")]
        public bool IsManagerial { get; set; } = false;

        [Display(Name = "Aktif mi?")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Oluşturulma Tarihi")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Display(Name = "Güncellenme Tarihi")]
        public DateTime? UpdatedAt { get; set; }

        // Ünvanın tanımlandığı şirket
        [Required(ErrorMessage = "Şirket seçimi zorunludur.")]
        [Display(Name = "Şirket")]
        public int CompanyId { get; set; }

        [ForeignKey(nameof(CompanyId))]
        public Company Company { get; set; } = null!;

        // Bu ünvanın kullanılabileceği departmanlar
        public ICollection<DepartmentTitle> DepartmentTitles { get; set; }
            = new List<DepartmentTitle>();
    }
}