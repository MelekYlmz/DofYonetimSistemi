using DofYonetimSistemi.Models.Identity;
using DofYonetimSistemi.Models.Organization;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using DofYonetimSistemi.Models.Dof;

namespace DofYonetimSistemi.Data
{
    public class ApplicationDbContext
        : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Company> Companies { get; set; }
            = null!;
        //Company kayıtlarının EF Core üzerinden yönetilebilmesini sağlar.
        //Company modeline ait kayıtların EF Core üzerinden
        //sorgulanmasını, eklenmesini, güncellenmesini ve silinmesini sağlar.

        public DbSet<Factory> Factories { get; set; }
            = null!;

        public DbSet<ProductionSite> ProductionSites { get; set; }
            = null!;

        public DbSet<Department> Departments { get; set; }
            = null!;

        public DbSet<Title> Titles { get; set; }
            = null!;

        public DbSet<DepartmentTitle> DepartmentTitles { get; set; }
            = null!;

        public DbSet<DofRecord> DofRecords { get; set; } = null!;
        public DbSet<DofQualityApproval> DofQualityApprovals { get; set; } = null!;
        public DbSet<DofDepartmentAssignment> DofDepartmentAssignments { get; set; } = null!;
        public DbSet<SolutionTeamAssignment> SolutionsTeams { get; set; } = null!;
        public DbSet<RootCauseAnalysis> RootCauseAnalyses { get; set; } = null!;
        public DbSet<ActionPlanItem> ActionPlanItems { get; set; } = null!;
        public DbSet<DofClosureApproval> DofClosureApprovals { get; set; } = null!;
        public DbSet<DofAttachment> DofAttachments { get; set; } = null!;
        public DbSet<TemporaryMeasure> TemporaryMeasures { get; set; } = null!;
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //ModelBuilder kodları, veritabanındaki tabloların birbirleriyle nasıl bağlanacağını,
            //hangi alanların benzersiz olacağını ve bağlantılı kayıtlar silinirken sistemin nasıl davranacağını
            //EF Core’a bildirir.

            // Department–Title ara tablosunun bileşik anahtarı
            modelBuilder.Entity<DepartmentTitle>()
                .HasKey(x => new
                {
                    x.DepartmentId,
                    x.TitleId
                });

            modelBuilder.Entity<DepartmentTitle>()
                .HasOne(x => x.Department)
                .WithMany(x => x.DepartmentTitles)
                .HasForeignKey(x => x.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DepartmentTitle>()
                .HasOne(x => x.Title)
                .WithMany(x => x.DepartmentTitles)
                .HasForeignKey(x => x.TitleId)
                .OnDelete(DeleteBehavior.Restrict);

            // Kullanıcının yönetici–çalışan ilişkisi
            modelBuilder.Entity<ApplicationUser>()
                .HasOne(x => x.Manager)
                .WithMany(x => x.Subordinates)
                .HasForeignKey(x => x.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Sicil numarası tekrarlanamaz
            modelBuilder.Entity<ApplicationUser>()
                .HasIndex(x => x.EmployeeNumber)
                .IsUnique();

            // Aynı şirkette aynı şirket kodu tekrarlanamaz
            modelBuilder.Entity<Company>()
                .HasIndex(x => x.Code)
                .IsUnique();

            // Bir şirkette aynı fabrika kodu tekrarlanamaz
            modelBuilder.Entity<Factory>()
                .HasIndex(x => new { x.CompanyId, x.Code })
                .IsUnique();

            // Bir fabrikada aynı üretim yeri kodu tekrarlanamaz
            modelBuilder.Entity<ProductionSite>()
                .HasIndex(x => new { x.FactoryId, x.Code })
                .IsUnique();

            // Bir üretim yerinde aynı departman kodu tekrarlanamaz
            modelBuilder.Entity<Department>()
                .HasIndex(x => new { x.ProductionSiteId, x.Code })
                .IsUnique();

            // Bir şirkette aynı ünvan kodu tekrarlanamaz
            modelBuilder.Entity<Title>()
                .HasIndex(x => new { x.CompanyId, x.Code })
                .IsUnique();

            // Kullanıcı ilişkilerinde çoklu silme yolu oluşmasını engeller
            modelBuilder.Entity<ApplicationUser>()
                .HasOne(x => x.Company)
                .WithMany()
                .HasForeignKey(x => x.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ApplicationUser>()
                .HasOne(x => x.Factory)
                .WithMany()
                .HasForeignKey(x => x.FactoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ApplicationUser>()
                .HasOne(x => x.ProductionSite)
                .WithMany()
                .HasForeignKey(x => x.ProductionSiteId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ApplicationUser>()
                .HasOne(x => x.Department)
                .WithMany()
                .HasForeignKey(x => x.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ApplicationUser>()
                .HasOne(x => x.Title)
                .WithMany()
                .HasForeignKey(x => x.TitleId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DofRecord>()
           .HasIndex(x => x.DofNumber)
           .IsUnique();

            modelBuilder.Entity<DofRecord>()
                .HasOne(x => x.Company)
                .WithMany()
                .HasForeignKey(x => x.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DofRecord>()
                .HasOne(x => x.Factory)
                .WithMany()
                .HasForeignKey(x => x.FactoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DofRecord>()
                .HasOne(x => x.ProductionSite)
                .WithMany()
                .HasForeignKey(x => x.ProductionSiteId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DofRecord>()
                .HasOne(x => x.Department)
                .WithMany()
                .HasForeignKey(x => x.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DofRecord>()
                .HasOne(x => x.CreatedByUser)
                .WithMany()
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DofQualityApproval>()
                .HasOne(x => x.DofRecord)
                .WithMany(x => x.QualityApprovals)
                .HasForeignKey(x => x.DofRecordId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<DofQualityApproval>()
                .HasOne(x => x.DecidedByUser)
                .WithMany()
                .HasForeignKey(x => x.DecidedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DofDepartmentAssignment>()
                .HasOne(x => x.DofRecord)
                .WithMany(x => x.DepartmentAssignments)
                .HasForeignKey(x => x.DofRecordId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<DofDepartmentAssignment>()
                .HasOne(x => x.AssignedManager)
                .WithMany()
                .HasForeignKey(x => x.AssignedManagerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DofDepartmentAssignment>()
                .HasOne(x => x.AssignedByUser)
                .WithMany()
                .HasForeignKey(x => x.AssignedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            //------
            modelBuilder.Entity<SolutionTeamAssignment>()
            .HasOne(x => x.DofRecord)
            .WithMany(x => x.SolutionTeamAssignments)
            .HasForeignKey(x => x.DofRecordId)
            .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<SolutionTeamAssignment>()
                .HasOne(x => x.SolutionManager)
                .WithMany()
                .HasForeignKey(x => x.SolutionTeamManagerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SolutionTeamAssignment>()
                .HasOne(x => x.SolutionByUser)
                .WithMany()
                .HasForeignKey(x => x.SolutionTeamByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Bir DÖF kaydının yalnızca bir kök neden analizi olabilir.
            modelBuilder.Entity<RootCauseAnalysis>()
                .HasOne(x => x.DofRecord)
                .WithOne(x => x.RootCauseAnalysis)
                .HasForeignKey<RootCauseAnalysis>(x => x.DofRecordId)
                .OnDelete(DeleteBehavior.Cascade);

            // Kök neden analizini kaydeden kullanıcı bağlantısı.
            modelBuilder.Entity<RootCauseAnalysis>()
                .HasOne(x => x.CreatedByUser)
                .WithMany()
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Bir DÖF kaydına birden fazla aksiyon bağlanabilir.
            modelBuilder.Entity<ActionPlanItem>()
                .HasOne(x => x.DofRecord)
                .WithMany(x => x.ActionPlanItems)
                .HasForeignKey(x => x.DofRecordId)
                .OnDelete(DeleteBehavior.Cascade);

            // Aksiyondan sorumlu kullanıcı bağlantısı.
            modelBuilder.Entity<ActionPlanItem>()
                .HasOne(x => x.ResponsibleUser)
                .WithMany()
                .HasForeignKey(x => x.ResponsibleUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Aksiyonu sisteme ekleyen kullanıcı bağlantısı.
            modelBuilder.Entity<ActionPlanItem>()
                .HasOne(x => x.CreatedByUser)
                .WithMany()
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Aksiyonu tamamlayan kullanıcı bağlantısı.
            modelBuilder.Entity<ActionPlanItem>()
                .HasOne(x => x.CompletedByUser)
                .WithMany()
                .HasForeignKey(x => x.CompletedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Bir DÖF kaydının yalnızca bir kapatma onayı olabilir.
            modelBuilder.Entity<DofClosureApproval>()
                .HasOne(x => x.DofRecord)
                .WithOne(x => x.ClosureApproval)
                .HasForeignKey<DofClosureApproval>(x => x.DofRecordId)
                .OnDelete(DeleteBehavior.Cascade);

            // Kapatma onayını veren kullanıcı bağlantısı.
            modelBuilder.Entity<DofClosureApproval>()
                .HasOne(x => x.ApprovedByUser)
                .WithMany()
                .HasForeignKey(x => x.ApprovedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            //İlk ilişki, eklentiyi DÖF’e bağlar. İkinci ilişki ise dosyayı yükleyen kullanıcıyı bağlar.
            modelBuilder.Entity<DofAttachment>()
                .HasOne(x => x.DofRecord)
                .WithMany(x => x.Attachments)
                .HasForeignKey(x => x.DofRecordId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<DofAttachment>()
                .HasOne(x => x.UploadedByUser)
                .WithMany()
                .HasForeignKey(x => x.UploadedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            //Bu ilişki, geçici önlemin gerekli olup olmadığı
            //kararını veren kullanıcıyı bağlar.
            modelBuilder.Entity<DofRecord>()
                .HasOne(x => x.TemporaryMeasureDecisionByUser)
                .WithMany()
                .HasForeignKey(x => x.TemporaryMeasureDecisionByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            //Bir DÖF → Birden fazla geçici önlem
            modelBuilder.Entity<TemporaryMeasure>()
                .HasOne(x => x.DofRecord)
                .WithMany(x => x.TemporaryMeasures)
                .HasForeignKey(x => x.DofRecordId)
                .OnDelete(DeleteBehavior.Cascade);

            //Bu ilişki, geçici önlemi uygulamakla
            //sorumlu kullanıcıyı belirtir.
            modelBuilder.Entity<TemporaryMeasure>()
                .HasOne(x => x.ResponsibleUser)
                .WithMany()
                .HasForeignKey(x => x.ResponsibleUserId)
                .OnDelete(DeleteBehavior.Restrict);

            //Bu bağlantı, önlemi gerçekten
            //tamamlayan kullanıcıyı tutar.
            modelBuilder.Entity<TemporaryMeasure>()
                .HasOne(x => x.CompletedByUser)
                .WithMany()
                .HasForeignKey(x => x.CompletedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            //Bu bağlantı, geçici önlem kaydını
            //sisteme ekleyen kullanıcıyı tutar.
            modelBuilder.Entity<TemporaryMeasure>()
                .HasOne(x => x.CreatedByUser)
                .WithMany()
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);



        }

    }
}
