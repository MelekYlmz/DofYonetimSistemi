using System.ComponentModel.DataAnnotations;

namespace DofYonetimSistemi.Models.Organization
{
    public class Company
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Şirket adı zorunludur.")]
        [StringLength(150, ErrorMessage = "Şirket adı en fazla 150 karakter olabilir.")]
        [Display(Name = "Şirket Adı")]
        public string Name { get; set; } = string.Empty;

        [StringLength(50)]
        [Display(Name = "Şirket Kodu")]
        public string? Code { get; set; }

        [StringLength(20)]
        [Display(Name = "Vergi Numarası")]
        public string? TaxNumber { get; set; }

        [StringLength(250)]
        [Display(Name = "Adres")]
        public string? Address { get; set; }

        [StringLength(100)]
        [Display(Name = "Şehir")]
        public string? City { get; set; }

        [StringLength(20)]
        [Display(Name = "Telefon")]
        public string? PhoneNumber { get; set; }

        [StringLength(150)]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        [Display(Name = "E-posta")]
        public string? Email { get; set; }

        [Display(Name = "Aktif mi?")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Oluşturulma Tarihi")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Display(Name = "Güncellenme Tarihi")]
        public DateTime? UpdatedAt { get; set; }

        public ICollection<Factory> Factories { get; set; } = new List<Factory>();
        // Bir şirketin birden fazla fabrikası var.

        public ICollection<Title> Titles { get; set; } = new List<Title>();
        // Bir şirketin birden fazla ünvanı var.
    }
}