using DofYonetimSistemi.Models.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DofYonetimSistemi.Models.Dof
{
    public class DofAttachment
    {
        public int Id { get; set; }

        public int DofRecordId { get; set; }

        [ForeignKey(nameof(DofRecordId))]
        public DofRecord DofRecord { get; set; } = null!;

        [Required, StringLength(255)]
        [Display(Name = "Dosya Adı")]
        public string OriginalFileName { get; set; } = string.Empty;

        [Required, StringLength(255)]
        public string StoredFileName { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string ContentType { get; set; } = string.Empty;

        public long FileSize { get; set; }

        [Required]
        public string UploadedByUserId { get; set; } = string.Empty;

        [ForeignKey(nameof(UploadedByUserId))]
        public ApplicationUser UploadedByUser { get; set; } = null!;

        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    }
}