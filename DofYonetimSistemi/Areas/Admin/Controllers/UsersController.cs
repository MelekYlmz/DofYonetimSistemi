using DofYonetimSistemi.Data;
using DofYonetimSistemi.Models.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DofYonetimSistemi.ViewModels.Admin;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DofYonetimSistemi.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "SistemYoneticisi")]
    public class UsersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public UsersController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        
        public async Task<IActionResult> Index( //Bu action kullanıcı listesini açar ve filtreleme yapar.
            string? search,
            int? companyId,
            int? departmentId,
            bool? isActive)
        {
            var query = _context.Users
                .AsNoTracking()
                .Include(x => x.Company)
                .Include(x => x.Factory)
                .Include(x => x.ProductionSite)
                .Include(x => x.Department)
                .Include(x => x.Title)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                query = query.Where(x =>
                    x.EmployeeNumber.Contains(search) ||
                    x.FirstName.Contains(search) ||
                    x.LastName.Contains(search) ||
                    (x.Email != null && x.Email.Contains(search)));
            }

            if (companyId.HasValue)
                query = query.Where(x => x.CompanyId == companyId.Value);

            if (departmentId.HasValue)
                query = query.Where(x => x.DepartmentId == departmentId.Value);

            if (isActive.HasValue)
                query = query.Where(x => x.IsActive == isActive.Value);

            var users = await query
                .OrderBy(x => x.FirstName)
                .ThenBy(x => x.LastName)
                .ToListAsync();

            var createModel = new CreateUserViewModel();

            await PrepareCreateFormAsync(createModel);

            ViewBag.CreateUserModel = createModel;
            ViewBag.Search = search;
            ViewBag.CompanyId = companyId;
            ViewBag.DepartmentId = departmentId;
            ViewBag.IsActive = isActive;

            var userRoles = new Dictionary<string, string>();
            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userRoles[user.Id] = roles.FirstOrDefault() ?? string.Empty;
            }

            ViewBag.UserRoles = userRoles;

            return View(users);
        }
        private async Task PrepareCreateFormAsync(
        CreateUserViewModel model)
        { //Metot, ilk beş listeyi veritabanından getiriyor;
          //rol listesini ise kod içinde elle oluşturuyor.
            model.Companies = await _context.Companies
                .AsNoTracking()
                .Where(x => x.IsActive)
                .OrderBy(x => x.Name)
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.Name
                })
                .ToListAsync();

            model.Factories = await _context.Factories
                .AsNoTracking()
                .Where(x => x.IsActive)
                .OrderBy(x => x.Name)
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.Name
                })
                .ToListAsync();

            model.ProductionSites = await _context.ProductionSites
                .AsNoTracking()
                .Where(x => x.IsActive)
                .OrderBy(x => x.Name)
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.Name
                })
                .ToListAsync();

            model.Departments = await _context.Departments
                .AsNoTracking()
                .Where(x => x.IsActive)
                .OrderBy(x => x.Name)
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.Name
                })
                .ToListAsync();

            model.Titles = await _context.Titles
                .AsNoTracking()
                .Where(x => x.IsActive)
                .OrderBy(x => x.Name)
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.Name
                })
                .ToListAsync();

            model.Roles = new List<SelectListItem>
    {
              new()
              {
                Value = "SistemYoneticisi",
                Text = "Sistem Yöneticisi"
              },
              new()
              {
               Value = "KaliteYetkilisi",
               Text = "Kalite Yetkilisi"
              },
              new()
              {
               Value = "DepartmanYoneticisi",
               Text = "Departman Yöneticisi"
              },
              new()
              {
               Value = "CozumEkibiLideri",
               Text = "Çözüm Ekibi Lideri"
              },
              new()
              {
               Value = "Goruntuleyici",
               Text = "Görüntüleyici"

              }
            };

        }

        [HttpGet]
        public async Task<IActionResult> GetUser(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest(new { message = "Kullanıcı kimliği gönderilmedi." });

            var user = await _context.Users
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Select(x => new
                {
                    x.Id,
                    x.EmployeeNumber,
                    x.FirstName,
                    x.LastName,
                    x.Email,
                    x.CompanyId,
                    x.FactoryId,
                    x.ProductionSiteId,
                    x.DepartmentId,
                    x.TitleId,
                    x.CanCreateDof
                })
                .FirstOrDefaultAsync();

            if (user == null)
                return NotFound(new { message = "Kullanıcı bulunamadı." });

            var identityUser = await _userManager.FindByIdAsync(id);
            if (identityUser == null)
                return NotFound(new { message = "Kullanıcı bulunamadı." });

            var roles = await _userManager.GetRolesAsync(identityUser);

            return Json(new
            {
                user.Id,
                user.EmployeeNumber,
                user.FirstName,
                user.LastName,
                user.Email,
                user.CompanyId,
                user.FactoryId,
                user.ProductionSiteId,
                user.DepartmentId,
                user.TitleId,
                RoleName = roles.FirstOrDefault() ?? string.Empty,
                user.CanCreateDof
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
        CreateUserViewModel model)
        {
            // Sicil numarası kullanıcıdan alınmaz; kayıt sırasında otomatik üretilir.
            model.EmployeeNumber = await GenerateEmployeeNumberAsync();
            ModelState.Remove(nameof(model.EmployeeNumber));

            if (!string.IsNullOrWhiteSpace(model.Email) &&
                await _userManager.FindByEmailAsync(model.Email.Trim()) != null)
            {
                ModelState.AddModelError(
                    nameof(model.Email),
                    "Bu e-posta adresiyle kayıtlı bir kullanıcı zaten bulunuyor.");
            }

            if (!ModelState.IsValid)
            {
                return await ReturnIndexWithCreateErrorsAsync(model);
            }

            var user = new ApplicationUser
            {
                UserName = model.Email.Trim(),
                Email = model.Email.Trim(),
                EmailConfirmed = true,

                EmployeeNumber = model.EmployeeNumber,
                FirstName = model.FirstName.Trim(),
                LastName = model.LastName.Trim(),

                CompanyId = (int)model.CompanyId,
                FactoryId = (int)model.FactoryId,
                ProductionSiteId = (int)model.ProductionSiteId,
                DepartmentId = (int)model.DepartmentId,
                TitleId = (int)model.TitleId,

                CanCreateDof = model.CanCreateDof,
                IsActive = model.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            var createResult = await _userManager.CreateAsync(
                user,
                model.Password);

            if (!createResult.Succeeded)
            {
                foreach (var error in createResult.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);

                return await ReturnIndexWithCreateErrorsAsync(model);
            }

            var roleResult = await _userManager.AddToRoleAsync(
                user,
                model.RoleName);

            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);
                ModelState.AddModelError(
                    nameof(model.RoleName),
                    "Seçilen rol bulunamadı veya kullanıcıya atanamadı.");

                return await ReturnIndexWithCreateErrorsAsync(model);
            }

            TempData["SuccessMessage"] =
                $"{user.FirstName} {user.LastName} adlı kullanıcı başarıyla oluşturuldu.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditUserViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Lütfen düzenleme formundaki zorunlu alanları doğru şekilde doldurunuz.";
                return RedirectToAction(nameof(Index));
            }

            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null)
            {
                TempData["ErrorMessage"] = "Güncellenecek kullanıcı bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            var email = model.Email.Trim();
            var emailOwner = await _userManager.FindByEmailAsync(email);

            if (emailOwner != null && emailOwner.Id != user.Id)
            {
                TempData["ErrorMessage"] = "Bu e-posta adresi başka bir kullanıcı tarafından kullanılıyor.";
                return RedirectToAction(nameof(Index));
            }

            var currentRoles = await _userManager.GetRolesAsync(user);
            if (user.Id == _userManager.GetUserId(User) &&
                currentRoles.Contains("SistemYoneticisi") &&
                model.RoleName != "SistemYoneticisi")
            {
                TempData["ErrorMessage"] = "Oturum açtığınız yönetici hesabının Sistem Yöneticisi rolünü kaldıramazsınız.";
                return RedirectToAction(nameof(Index));
            }

            // Mevcut sicil numarası düzenleme sırasında değiştirilmez.
            user.FirstName = model.FirstName.Trim();
            user.LastName = model.LastName.Trim();
            user.Email = email;
            user.UserName = email;
            user.CompanyId = model.CompanyId!.Value;
            user.FactoryId = model.FactoryId!.Value;
            user.ProductionSiteId = model.ProductionSiteId!.Value;
            user.DepartmentId = model.DepartmentId!.Value;
            user.TitleId = model.TitleId!.Value;
            user.CanCreateDof = model.CanCreateDof;

            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                TempData["ErrorMessage"] = string.Join(" ", updateResult.Errors.Select(x => x.Description));
                return RedirectToAction(nameof(Index));
            }

            // UpdateAsync normalde değişiklikleri kaydeder. Bu çağrı, farklı bir
            // UserStore ayarı kullanılsa bile bekleyen değişikliklerin yazılmasını sağlar.
            await _context.SaveChangesAsync();

            if (!currentRoles.Contains(model.RoleName))
            {
                if (currentRoles.Count > 0)
                {
                    var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);
                    if (!removeResult.Succeeded)
                    {
                        TempData["ErrorMessage"] = "Kullanıcının mevcut rolü kaldırılamadı.";
                        return RedirectToAction(nameof(Index));
                    }
                }

                var addResult = await _userManager.AddToRoleAsync(user, model.RoleName);
                if (!addResult.Succeeded)
                {
                    TempData["ErrorMessage"] = "Seçilen rol kullanıcıya atanamadı.";
                    return RedirectToAction(nameof(Index));
                }
            }

            TempData["SuccessMessage"] = $"{user.FirstName} {user.LastName} adlı kullanıcı başarıyla güncellendi.";
            // Liste her güncellemeden sonra veritabanından yeniden oluşturulsun ve
            // tarayıcı eski GET sonucunu kullanmasın.
            return RedirectToAction(nameof(Index), new
            {
                refresh = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetUserPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Parolalar eşleşmiyor veya parola gerekli kuralları karşılamıyor.";
                return RedirectToAction(nameof(Index));
            }

            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null)
            {
                TempData["ErrorMessage"] = "Parolası değiştirilecek kullanıcı bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, model.NewPassword);
            if (!result.Succeeded)
            {
                TempData["ErrorMessage"] = string.Join(" ", result.Errors.Select(x => x.Description));
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = $"{user.FirstName} {user.LastName} adlı kullanıcının parolası değiştirildi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                TempData["ErrorMessage"] = "Durumu değiştirilecek kullanıcı bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            if (user.Id == _userManager.GetUserId(User) && user.IsActive)
            {
                TempData["ErrorMessage"] = "Oturum açtığınız yönetici hesabını pasif yapamazsınız.";
                return RedirectToAction(nameof(Index));
            }

            user.IsActive = !user.IsActive;
            user.LockoutEnd = user.IsActive ? null : DateTimeOffset.MaxValue;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                TempData["ErrorMessage"] = string.Join(" ", result.Errors.Select(x => x.Description));
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] =
                $"{user.FirstName} {user.LastName} adlı kullanıcı {(user.IsActive ? "aktif" : "pasif")} yapıldı.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                TempData["ErrorMessage"] = "Silinecek kullanıcı bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            if (user.Id == _userManager.GetUserId(User))
            {
                TempData["ErrorMessage"] = "Oturum açtığınız kullanıcı hesabını silemezsiniz.";
                return RedirectToAction(nameof(Index));
            }

            var hasDofHistory = await _context.DofRecords
                .AnyAsync(x => x.CreatedByUserId == user.Id);

            var hasApprovalHistory = await _context.DofQualityApprovals
                .AnyAsync(x => x.DecidedByUserId == user.Id);

            if (hasDofHistory || hasApprovalHistory)
            {
                TempData["ErrorMessage"] =
                    "Bu kullanıcı DÖF işlem geçmişinde bulunduğu için silinemez. Kayıt geçmişini korumak için kullanıcıyı pasif yapabilirsiniz.";
                return RedirectToAction(nameof(Index));
            }

            // Başka çalışanların yöneticisi ise önce bağlantıyı kaldırırız.
            var subordinates = await _context.Users
                .Where(x => x.ManagerId == user.Id)
                .ToListAsync();

            foreach (var subordinate in subordinates)
                subordinate.ManagerId = null;

            if (subordinates.Count > 0)
                await _context.SaveChangesAsync();

            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                TempData["ErrorMessage"] = string.Join(" ", result.Errors.Select(x => x.Description));
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] =
                $"{user.FirstName} {user.LastName} adlı kullanıcı silindi.";

            return RedirectToAction(nameof(Index));
        }

        private async Task<IActionResult> ReturnIndexWithCreateErrorsAsync(
            CreateUserViewModel model)
        {
            await PrepareCreateFormAsync(model);

            var users = await _context.Users
                .AsNoTracking()
                .Include(x => x.Company)
                .Include(x => x.Factory)
                .Include(x => x.ProductionSite)
                .Include(x => x.Department)
                .Include(x => x.Title)
                .OrderBy(x => x.FirstName)
                .ThenBy(x => x.LastName)
                .ToListAsync();

            ViewBag.CreateUserModel = model;
            ViewBag.OpenCreateModal = true;

            return View("Index", users);
        }

        private async Task<string> GenerateEmployeeNumberAsync()
        {
            const string prefix = "PRS-";

            var employeeNumbers = await _context.Users
                .AsNoTracking()
                .Where(x => x.EmployeeNumber != null &&
                            x.EmployeeNumber.StartsWith(prefix))
                .Select(x => x.EmployeeNumber)
                .ToListAsync();

            var greatestNumber = employeeNumbers
                .Select(employeeNumber =>
                {
                    var numericPart = employeeNumber[prefix.Length..];
                    return int.TryParse(numericPart, out var number) ? number : 0;
                })
                .DefaultIfEmpty(0)
                .Max();

            return $"{prefix}{greatestNumber + 1:D3}";
        }


    }
}
