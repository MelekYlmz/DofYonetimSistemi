using DofYonetimSistemi.Models.Identity;
using DofYonetimSistemi.Models.Organization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DofYonetimSistemi.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(
            IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();

            var roleManager = scope.ServiceProvider
                .GetRequiredService<RoleManager<IdentityRole>>();

            var userManager = scope.ServiceProvider
                .GetRequiredService<UserManager<ApplicationUser>>();

            // Bekleyen migration varsa veritabanına uygular.
            await context.Database.MigrateAsync();

            await CreateRolesAsync(roleManager);

            var organization = await CreateOrganizationAsync(context);

            await CreateAdminUserAsync(
                userManager,
                organization.Company,
                organization.Factory,
                organization.ProductionSite,
                organization.Department,
                organization.Title);
        }

        private static async Task CreateRolesAsync(
            RoleManager<IdentityRole> roleManager)
        {
            string[] roleNames =
            {
                "SistemYoneticisi",
                "KaliteYetkilisi",
                "DofAcanKullanici",
                "DofSorumlusu",
                "DepartmanYoneticisi",
                "Goruntuleyici",
                "CozumEkibiLideri"
            };

            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    var result = await roleManager.CreateAsync(
                        new IdentityRole(roleName));

                    if (!result.Succeeded)
                    {
                        var errors = string.Join(
                            ", ",
                            result.Errors.Select(x => x.Description));

                        throw new Exception(
                            $"{roleName} rolü oluşturulamadı: {errors}");
                    }
                }
            }
        }

        private static async Task<OrganizationSeedResult>
            CreateOrganizationAsync(ApplicationDbContext context)
        {
            var company = await context.Companies
                .FirstOrDefaultAsync(x => x.Code == "MM");

            if (company == null)
            {
                company = new Company
                {
                    Name = "MY San. ve Tic. A.Ş.",
                    Code = "MM",
                    IsActive = true
                };

                context.Companies.Add(company);
                await context.SaveChangesAsync();
            }

            var factory = await context.Factories
                .FirstOrDefaultAsync(x =>
                    x.CompanyId == company.Id &&
                    x.Code == "FAB-01");

            if (factory == null)
            {
                factory = new Factory
                {
                    Name = "Merkez Fabrika",
                    Code = "FAB-01",
                    CompanyId = company.Id,
                    IsActive = true
                };

                context.Factories.Add(factory);
                await context.SaveChangesAsync();
            }

            var productionSite = await context.ProductionSites
                .FirstOrDefaultAsync(x =>
                    x.FactoryId == factory.Id &&
                    x.Code == "URT-01");

            if (productionSite == null)
            {
                productionSite = new ProductionSite
                {
                    Name = "Ana Üretim Yeri",
                    Code = "URT-01",
                    FactoryId = factory.Id,
                    IsActive = true
                };

                context.ProductionSites.Add(productionSite);
                await context.SaveChangesAsync();
            }

            var departmentData = new[]
            {
             new { Name = "Bilgi Teknolojileri", Code = "BT" },
             new { Name = "Kalite Yönetimi", Code = "KALITE" },
             new { Name = "Üretim", Code = "URETIM" },
             new { Name = "Planlama", Code = "PLANLAMA" },
             new { Name = "Bakım ve Onarım", Code = "BAKIM" },
             new { Name = "Ar-Ge", Code = "ARGE" },
             new { Name = "Satın Alma", Code = "SATINALMA" },
             new { Name = "Satış", Code = "SATIS" },
             new { Name = "İnsan Kaynakları", Code = "IK" },
             new { Name = "İş Sağlığı ve Güvenliği", Code = "ISG" },
             new { Name = "Depo", Code = "DEPO" },
             new { Name = "Lojistik ve Sevkiyat", Code = "LOJISTIK" },
             new { Name = "Muhasebe", Code = "MUHASEBE" },
             new { Name = "Finans", Code = "FINANS" },
             new { Name = "Laboratuvar", Code = "LAB" },
             new { Name = "İdari İşler", Code = "IDARI" }
            };

            foreach (var item in departmentData)
            {
                var exists = await context.Departments.AnyAsync(x =>
                    x.ProductionSiteId == productionSite.Id &&
                    x.Code == item.Code);

                if (!exists)
                {
                    context.Departments.Add(new Department
                    {
                        Name = item.Name,
                        Code = item.Code,
                        ProductionSiteId = productionSite.Id,
                        IsActive = true
                    });
                }
            }

            await context.SaveChangesAsync();

            var department = await context.Departments
                .FirstAsync(x =>
                    x.ProductionSiteId == productionSite.Id &&
                    x.Code == "BT");

            var titleDefinitions = new[]
            {
             new
             {
             Name = "Sistem Yöneticisi",
             Code = "SYS-ADMIN",
             IsManagerial = true
             },
             new
             {
             Name = "Çalışan",
             Code = "EMPLOYEE",
             IsManagerial = false
             },
             new
             {
             Name = "Departman Yöneticisi",
             Code = "DEPT-MANAGER",
             IsManagerial = true
             },
             new
             {
             Name = "Kalite Yöneticisi",
             Code = "QUALITY-MANAGER",
             IsManagerial = true
             },
             new
             {
             Name = "Üst Yönetim",
             Code = "SENIOR-MANAGEMENT",
             IsManagerial = true
             },
             new
             {
             Name = "Mühendis",
             Code = "ENGINEER",
             IsManagerial = true
             },
             new
             {
             Name = "Tekniker",
             Code = "TECHNICIAN",
             IsManagerial = true
             },
             new
             {
             Name = "Operatör",
             Code = "OPERATOR",
             IsManagerial = true
             }
            };

            Title? systemAdministratorTitle = null;

            foreach (var titleDefinition in titleDefinitions)
            {
                var title = await context.Titles
                    .FirstOrDefaultAsync(x =>
                        x.CompanyId == company.Id &&
                        x.Code == titleDefinition.Code
                    );

                if (title == null)
                {
                    title = new Title
                    {
                        Name = titleDefinition.Name,
                        Code = titleDefinition.Code,
                        CompanyId = company.Id,
                        IsManagerial = titleDefinition.IsManagerial,
                        IsActive = true
                    };

                    context.Titles.Add(title);
                    await context.SaveChangesAsync();
                }
                else
                {
                    // Daha önce eklenmişse bilgilerini güncel tutar.
                    title.Name = titleDefinition.Name;
                    title.IsManagerial = titleDefinition.IsManagerial;
                    title.IsActive = true;

                    await context.SaveChangesAsync();
                }

                var departmentTitleExists =
                    await context.DepartmentTitles.AnyAsync(x =>
                        x.DepartmentId == department.Id &&
                        x.TitleId == title.Id);

                if (!departmentTitleExists)
                {
                    context.DepartmentTitles.Add(new DepartmentTitle
                    {
                        DepartmentId = department.Id,
                        TitleId = title.Id
                    });

                    await context.SaveChangesAsync();
                }

                if (titleDefinition.Code == "SYS-ADMIN")
                {
                    systemAdministratorTitle = title;
                }
            }

            var adminTitle = systemAdministratorTitle
                ?? throw new InvalidOperationException(
                    "Sistem Yöneticisi ünvanı oluşturulamadı.");

            return new OrganizationSeedResult
            {
                Company = company,
                Factory = factory,
                ProductionSite = productionSite,
                Department = department,
                Title = adminTitle
            };
        }

        private static async Task CreateAdminUserAsync(
            UserManager<ApplicationUser> userManager,
            Company company,
            Factory factory,
            ProductionSite productionSite,
            Department department,
            Title title)
        {
            const string adminEmail = "admin@dof.local";
            const string adminPassword = "Admin123!";

            var admin = await userManager.FindByEmailAsync(adminEmail);

            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,

                    FirstName = "Sistem",
                    LastName = "Yöneticisi",
                    EmployeeNumber = "ADMIN-001",

                    CompanyId = company.Id,
                    FactoryId = factory.Id,
                    ProductionSiteId = productionSite.Id,
                    DepartmentId = department.Id,
                    TitleId = title.Id,

                    ManagerId = null,
                    CanCreateDof = true,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                var createResult = await userManager.CreateAsync(
                    admin,
                    adminPassword);

                if (!createResult.Succeeded)
                {
                    var errors = string.Join(
                        ", ",
                        createResult.Errors.Select(x => x.Description));

                    throw new Exception(
                        $"Yönetici oluşturulamadı: {errors}");
                }
            }

            if (!await userManager.IsInRoleAsync(
                    admin,
                    "SistemYoneticisi"))
            {
                var roleResult = await userManager.AddToRoleAsync(
                    admin,
                    "SistemYoneticisi");

                if (!roleResult.Succeeded)
                {
                    var errors = string.Join(
                        ", ",
                        roleResult.Errors.Select(x => x.Description));

                    throw new Exception(
                        $"Yönetici rolü atanamadı: {errors}");
                }
            }
        }

        private sealed class OrganizationSeedResult
        {
            public Company Company { get; init; } = null!;

            public Factory Factory { get; init; } = null!;

            public ProductionSite ProductionSite { get; init; } = null!;

            public Department Department { get; init; } = null!;

            public Title Title { get; init; } = null!;
        }
    }
}