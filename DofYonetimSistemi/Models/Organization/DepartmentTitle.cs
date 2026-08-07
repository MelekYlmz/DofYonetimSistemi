using System.ComponentModel.DataAnnotations.Schema;

namespace DofYonetimSistemi.Models.Organization
{
    public class DepartmentTitle
    {
        public int DepartmentId { get; set; }

        [ForeignKey(nameof(DepartmentId))]
        public Department Department { get; set; } = null!;

        public int TitleId { get; set; }

        [ForeignKey(nameof(TitleId))]
        public Title Title { get; set; } = null!;
    }
}