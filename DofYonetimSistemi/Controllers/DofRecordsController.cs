using DofYonetimSistemi.Data;
using DofYonetimSistemi.Models.Dof;
using DofYonetimSistemi.Models.Identity;
using DofYonetimSistemi.ViewModels.Dof;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;

namespace DofYonetimSistemi.Controllers
{
    [Authorize]
    public class DofRecordsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        private readonly IWebHostEnvironment _environment;

        private const long MaxAttachmentSize = 10 * 1024 * 1024;
        private const int MaxAttachmentCount = 5;

        private static readonly string[] AllowedAttachmentExtensions =
        {
     
            ".pdf",  
            ".png",
            ".jpg",
            ".jpeg",
            ".docx",
            ".xlsx"
        };
        public DofRecordsController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IWebHostEnvironment environment)
        {
            _context = context;
            _userManager = userManager;
            _environment = environment;
        }

        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> Index(string? search, DofStatus? status)
        {
            var query = _context.DofRecords
                .AsNoTracking()
                .Include(x => x.Company)
                .Include(x => x.ProductionSite)
                .Include(x => x.Department)
                .Include(x => x.CreatedByUser)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                query = query.Where(x => x.DofNumber.Contains(search) || x.Title.Contains(search));
            }

            if (status.HasValue)
                query = query.Where(x => x.Status == status.Value);

            ViewBag.Search = search;
            ViewBag.Status = status;

            return View(await query.OrderByDescending(x => x.CreatedAt).ToListAsync());
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var record = await _context.DofRecords
                .AsNoTracking()
                .Include(x => x.Company)
                .Include(x => x.Factory)
                .Include(x => x.ProductionSite)
                .Include(x => x.Department)
                .Include(x => x.CreatedByUser)
                .Include(x => x.QualityApprovals)
                    .ThenInclude(x => x.DecidedByUser)
                .Include(x => x.DepartmentAssignments)
                    .ThenInclude(x => x.AssignedManager)
                .Include(x => x.DepartmentAssignments)
                    .ThenInclude(x => x.AssignedByUser)
                .Include(x => x.SolutionTeamAssignments)
                    .ThenInclude(x => x.SolutionManager)
                .Include(x => x.SolutionTeamAssignments)
                    .ThenInclude(x => x.SolutionByUser)
                .Include(x => x.RootCauseAnalysis)
                    .ThenInclude(x => x.CreatedByUser)
                .Include(x => x.ActionPlanItems)
                    .ThenInclude(x => x.ResponsibleUser)
                .Include(x => x.ActionPlanItems)
                    .ThenInclude(x => x.CreatedByUser)
                .Include(x => x.ActionPlanItems)
                    .ThenInclude(x => x.CompletedByUser)
                .Include(x => x.ClosureApproval)
                     .ThenInclude(x => x.ApprovedByUser)
                .Include(x => x.TemporaryMeasureDecisionByUser)
                .Include(x => x.TemporaryMeasures)
                    .ThenInclude(x => x.ResponsibleUser)
                .Include(x => x.TemporaryMeasures)
                    .ThenInclude(x => x.CompletedByUser)
                .Include(x => x.TemporaryMeasures)
                    .ThenInclude(x => x.CreatedByUser)
                .Include(x => x.Attachments)
                    .ThenInclude(x => x.UploadedByUser)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (record != null &&
                record.Status == DofStatus.DepartmentAssignmentPending)
            {
                ViewBag.DepartmentManagers =
                    await _context.Users
                        .AsNoTracking()
                        .Where(x =>
                            x.IsActive &&
                            x.DepartmentId == record.DepartmentId)
                        .OrderBy(x => x.FirstName)
                        .ThenBy(x => x.LastName)
                        .Select(x => new SelectListItem(
                            x.FirstName + " " + x.LastName,
                            x.Id))
                        .ToListAsync();
            }

            if (record != null &&
                record.Status == DofStatus.TemporaryActionPending &&
                record.TemporaryMeasureRequired == true)
            {
                ViewBag.TemporaryMeasureResponsibleUsers =
                    await _context.Users
                        .AsNoTracking()
                        .Where(x =>
                            x.IsActive &&
                            x.DepartmentId == record.DepartmentId)
                        .OrderBy(x => x.FirstName)
                        .ThenBy(x => x.LastName)
                        .Select(x => new SelectListItem(
                            x.FirstName + " " + x.LastName,
                            x.Id))
                        .ToListAsync();
            }

            if (record != null &&
            record.Status == DofStatus.SolutionTeamAssignmentPending)
            {
                var solutionTeamLeaders =
                    await _userManager.GetUsersInRoleAsync("CozumEkibiLideri");

                var solutionManagerOptions = solutionTeamLeaders
                    .Where(x =>
                        x.IsActive &&
                        x.DepartmentId == record.DepartmentId)
                    .OrderBy(x => x.FirstName)
                    .ThenBy(x => x.LastName)
                    .Select(x => new SelectListItem
                    {
                        Value = x.Id,
                        Text = x.FirstName + " " + x.LastName
                    })
                    .ToList();

                if (solutionManagerOptions.Count == 1)
                {
                    solutionManagerOptions[0].Selected = true;
                }

                ViewBag.SolutionManagers = solutionManagerOptions;
                ViewBag.HasSolutionManagers = solutionManagerOptions.Any();

                var currentUser = await _userManager.GetUserAsync(User);

                var isAdmin =
                    currentUser != null &&
                    await _userManager.IsInRoleAsync(
                        currentUser,
                        "SistemYoneticisi");

                var latestAssignedManagerId =
                    await _context.DofDepartmentAssignments
                        .AsNoTracking()
                        .Where(x => x.DofRecordId == record.Id)
                        .OrderByDescending(x => x.AssignedAt)
                        .Select(x => x.AssignedManagerId)
                        .FirstOrDefaultAsync();

                ViewBag.CanAssignSolutionTeam =
                    currentUser != null &&
                    currentUser.IsActive &&
                    (isAdmin || latestAssignedManagerId == currentUser.Id);
            }

            if (record != null &&
                record.Status == DofStatus.ActionPlanPending)
            {
                ViewBag.ActionResponsibleUsers =
                    await _context.Users
                        .AsNoTracking()
                        .Where(x =>
                            x.IsActive &&
                            x.DepartmentId == record.DepartmentId)
                        .OrderBy(x => x.FirstName)
                        .ThenBy(x => x.LastName)
                        .Select(x => new SelectListItem(
                            x.FirstName + " " + x.LastName,
                            x.Id))
                        .ToListAsync();
            }

            return record == null
                ? NotFound()
                : View(record);
        }

        [HttpGet]
        public async Task<IActionResult> DownloadAttachment(int id)
        {
            var currentUser = await _userManager.GetUserAsync(User);

            if (currentUser == null || !currentUser.IsActive)
                return Forbid();

            var attachment = await _context.DofAttachments
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (attachment == null)
                return NotFound();

            var safeStoredFileName =
                Path.GetFileName(attachment.StoredFileName);

            if (safeStoredFileName != attachment.StoredFileName)
                return NotFound();

            var filePath = Path.Combine(
                _environment.ContentRootPath,
                "App_Data",
                "DofAttachments",
                safeStoredFileName);

            if (!System.IO.File.Exists(filePath))
                return NotFound();

            return PhysicalFile(
                filePath,
                attachment.ContentType,
                attachment.OriginalFileName);
        }

        [HttpGet]
        public async Task<IActionResult> QualityApprovals()
        {
            var records = await _context.DofRecords.AsNoTracking()
                .Where(x => x.Status == DofStatus.QualityApprovalPending)
                .Include(x => x.Company).Include(x => x.ProductionSite)
                .Include(x => x.Department).Include(x => x.CreatedByUser)
                .OrderBy(x => x.CreatedAt).ToListAsync();

            return View(records);
        }

        [HttpGet]
        public async Task<IActionResult> TemporaryMeasures()
        {
            var records = await _context.DofRecords
                .AsNoTracking()
                .Where(x => x.Status == DofStatus.TemporaryActionPending)
                .Include(x => x.Company)
                .Include(x => x.ProductionSite)
                .Include(x => x.Department)
                .Include(x => x.CreatedByUser)
                .OrderBy(x => x.CreatedAt)
                .ToListAsync();

            return View(records);
        }

        [HttpGet]
        public async Task<IActionResult> SolutionTeamAssignments()
        {
            var records = await _context.DofRecords
                .AsNoTracking()
                .Where(x =>
                    x.Status == DofStatus.SolutionTeamAssignmentPending)
                .Include(x => x.Company)
                .Include(x => x.ProductionSite)
                .Include(x => x.Department)
                .Include(x => x.CreatedByUser)
                .OrderBy(x => x.CreatedAt)
                .ToListAsync();

            return View(records);
        }

        [HttpGet]

        //Bu metot, kök neden analizi yapılmayı
        //bekleyen DÖF kayıtlarını ilişkili bilgileriyle
        //birlikte veritabanından getirip View’a gönderiyor.
        public async Task<IActionResult> RootCauseAnalyses()
        {
            var records = await _context.DofRecords
                .AsNoTracking()
                .Where(x =>
                    x.Status == DofStatus.RootCauseAnalysisPending)
                .Include(x => x.Company)
                .Include(x => x.ProductionSite)
                .Include(x => x.Department)
                .Include(x => x.CreatedByUser)
                .Include(x => x.SolutionTeamAssignments)
                    .ThenInclude(x => x.SolutionManager)
                .OrderBy(x => x.UpdatedAt ?? x.CreatedAt)
                .ToListAsync();

            return View(records);
        }

        [HttpGet]
        public async Task<IActionResult> ActionPlans()
        {
            var records = await _context.DofRecords
                .AsNoTracking()
                .Where(x =>
                    x.Status == DofStatus.ActionPlanPending ||
                    x.Status == DofStatus.ImplementationInProgress)
                .Include(x => x.Company)
                .Include(x => x.ProductionSite)
                .Include(x => x.Department)
                .Include(x => x.ActionPlanItems)
                .OrderBy(x => x.UpdatedAt ?? x.CreatedAt)
                .ToListAsync();

            return View(records);
        }

        [HttpGet]
        public async Task<IActionResult> ClosureProcesses()
        {
            var records = await _context.DofRecords
                .AsNoTracking()
                .Where(x =>
                 x.Status == DofStatus.ClosureApprovalPending ||
                 x.Status == DofStatus.Closed ||
                 x.Status == DofStatus.Rejected)
                .Include(x => x.Company)
                .Include(x => x.ProductionSite)
                .Include(x => x.Department)
                .Include(x => x.CreatedByUser)
                .OrderBy(x =>
                    x.Status == DofStatus.ClosureApprovalPending ? 0 : 1)
                .ThenByDescending(x =>
                    x.UpdatedAt ?? x.CreatedAt)
                .ToListAsync();

            return View(records);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DecideQualityApproval(QualityApprovalViewModel model)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null || !currentUser.IsActive)
                return Forbid();

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = string.Join(" ", ModelState.Values
                    .SelectMany(x => x.Errors).Select(x => x.ErrorMessage));
                return RedirectToAction(nameof(Details), new { id = model.DofRecordId });
            }

            var record = await _context.DofRecords.FirstOrDefaultAsync(x => x.Id == model.DofRecordId);
            if (record == null)
                return NotFound();

            if (record.Status != DofStatus.QualityApprovalPending)
            {
                TempData["ErrorMessage"] = "Bu DÖF kalite onayı aşamasında değildir veya daha önce karara bağlanmıştır.";
                return RedirectToAction(nameof(Details), new { id = record.Id });
            }

            record.Status = model.Decision switch
            {
                QualityApprovalDecision.Approved => DofStatus.DepartmentAssignmentPending,
                QualityApprovalDecision.Rejected => DofStatus.Rejected,
                QualityApprovalDecision.RevisionRequested => DofStatus.RevisionRequested,
                _ => record.Status
            };
            record.UpdatedAt = DateTime.UtcNow;

            _context.DofQualityApprovals.Add(new DofQualityApproval
            {
                DofRecordId = record.Id,
                Decision = model.Decision!.Value,
                Comment = model.Comment.Trim(),
                DecidedByUserId = currentUser.Id,
                DecidedAt = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"{record.DofNumber} için kalite kararı kaydedildi.";
            return RedirectToAction(nameof(Details), new { id = record.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignDepartmentManager(DepartmentAssignmentViewModel model)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null || !currentUser.IsActive)
                return Forbid();

            var record = await _context.DofRecords.FirstOrDefaultAsync(x => x.Id == model.DofRecordId);
            if (record == null)
                return NotFound();

            if (record.Status != DofStatus.DepartmentAssignmentPending)
                ModelState.AddModelError(string.Empty, "Bu DÖF departman ataması aşamasında değildir.");

            var manager = await _context.Users.FirstOrDefaultAsync(x =>
                x.Id == model.AssignedManagerId &&
                x.IsActive &&
                x.DepartmentId == record.DepartmentId);

            if (manager == null)
                ModelState.AddModelError(nameof(model.AssignedManagerId), "Seçilen kullanıcı ilgili departmanda aktif değildir.");

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = string.Join(" ", ModelState.Values
                    .SelectMany(x => x.Errors).Select(x => x.ErrorMessage));
                return RedirectToAction(nameof(Details), new { id = record.Id });
            }

            _context.DofDepartmentAssignments.Add(new DofDepartmentAssignment
            {
                DofRecordId = record.Id,
                AssignedManagerId = manager!.Id,
                AssignedByUserId = currentUser.Id,
                Note = model.Note.Trim(),
                AssignedAt = DateTime.UtcNow
            });

            record.Status = DofStatus.TemporaryActionPending;
            record.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"{record.DofNumber}, {manager.FullName} kullanıcısına atandı.";
            return RedirectToAction(nameof(Details), new { id = record.Id });


        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignSolutionsTeamManager(SolutionsTeamViewModel model)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null || !currentUser.IsActive)
                return Forbid();

            var record = await _context.DofRecords.FirstOrDefaultAsync(x => x.Id == model.DofRecordId);
            if (record == null)
                return NotFound();

            var isAdmin = await _userManager.IsInRoleAsync(currentUser, "SistemYoneticisi");

            var latestAssignedManagerId =
                await _context.DofDepartmentAssignments
                    .AsNoTracking()
                    .Where(x => x.DofRecordId == record.Id)
                    .OrderByDescending(x => x.AssignedAt)
                    .Select(x => x.AssignedManagerId)
                    .FirstOrDefaultAsync();

            if (!isAdmin &&
                latestAssignedManagerId != currentUser.Id)
            {
                TempData["ErrorMessage"] =
                    "Çözüm ekibi lideri atama yetkiniz bulunmamaktadır.";

                return RedirectToAction(
                    nameof(Details),
                    new { id = record.Id });
            }

            if (record.Status != DofStatus.SolutionTeamAssignmentPending)
                ModelState.AddModelError(string.Empty, "Bu DÖF çözüm ekibi ataması aşamasında değildir.");

            var solutionTeam = await _context.Users.FirstOrDefaultAsync(x =>
             x.Id == model.SolutionsTeamManagerId &&
             x.IsActive &&
             x.DepartmentId == record.DepartmentId);

            if (solutionTeam == null)
            {
                ModelState.AddModelError(
                    nameof(model.SolutionsTeamManagerId),
                    "Seçilen kullanıcı ilgili departmanda aktif değildir.");
            }
            else
            {
                var isSolutionTeamLeader =
                    await _userManager.IsInRoleAsync(
                        solutionTeam,
                        "CozumEkibiLideri");

                if (!isSolutionTeamLeader)
                {
                    ModelState.AddModelError(
                        nameof(model.SolutionsTeamManagerId),
                        "Seçilen kullanıcı çözüm ekibi lideri rolüne sahip değildir.");
                }
            }

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = string.Join(" ", ModelState.Values
                    .SelectMany(x => x.Errors).Select(x => x.ErrorMessage));
                return RedirectToAction(nameof(Details), new { id = record.Id });
            }

            _context.SolutionsTeams.Add(new SolutionTeamAssignment
            {
                DofRecordId = record.Id,
                SolutionTeamManagerId = solutionTeam!.Id,
                SolutionTeamByUserId = currentUser.Id,
                Note = model.Note.Trim(),
                AssignedAt = DateTime.UtcNow
            });

            record.Status = DofStatus.RootCauseAnalysisPending;
            record.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                $"{record.DofNumber}, çözüm ekibi lideri olarak " +
                $"{solutionTeam.FullName} kullanıcısına atandı.";

            return RedirectToAction(
                nameof(Details),
                new { id = record.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CompleteRootCauseAnalysis(RootCauseAnalysisViewModel model)
        /*
        Oturumdaki aktif kullanıcıyı alır.
        DÖF kaydını bulur.
        Kaydın kök neden aşamasında olduğunu kontrol eder.
        Aynı DÖF’e ikinci bir analiz eklenmesini engeller.
        Form alanlarını doğrular.
        Kök neden analizini kaydeder.
        DÖF durumunu ActionPlanPending yapar.
        */
        {
            var currentUser = await _userManager.GetUserAsync(User);

            if (currentUser == null || !currentUser.IsActive)
                return Forbid();

            var record = await _context.DofRecords
                .FirstOrDefaultAsync(x => x.Id == model.DofRecordId);

            if (record == null)
                return NotFound();

            if (record.Status != DofStatus.RootCauseAnalysisPending)
            {
                TempData["ErrorMessage"] =
                    "Bu DÖF kök neden analizi aşamasında değildir.";

                return RedirectToAction(
                    nameof(Details),
                    new { id = record.Id });
            }

            var analysisExists = await _context.RootCauseAnalyses
                .AnyAsync(x => x.DofRecordId == record.Id);

            if (analysisExists)
            {
                TempData["ErrorMessage"] =
                    "Bu DÖF için daha önce kök neden analizi kaydedilmiştir.";

                return RedirectToAction(
                    nameof(Details),
                    new { id = record.Id });
            }

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = string.Join(
                    " ",
                    ModelState.Values
                        .SelectMany(x => x.Errors)
                        .Select(x => x.ErrorMessage));

                return RedirectToAction(
                    nameof(Details),
                    new { id = record.Id });
            }

            var rootCauseAnalysis = new RootCauseAnalysis
            {
                DofRecordId = record.Id,
                RootCause = model.RootCause.Trim(),
                Explanation = model.Explanation.Trim(),
                CreatedByUserId = currentUser.Id,
                CreatedAt = DateTime.UtcNow
            };

            _context.RootCauseAnalyses.Add(rootCauseAnalysis);

            record.Status = DofStatus.ActionPlanPending;
            record.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Kök neden analizi kaydedildi. DÖF aksiyon planı aşamasına geçirildi.";

            return RedirectToAction(
                nameof(Details),
                new { id = record.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddActionPlanItem(
            CreateActionPlanItemViewModel model)
        {
            var currentUser = await _userManager.GetUserAsync(User);

            if (currentUser == null || !currentUser.IsActive)
                return Forbid();

            var record = await _context.DofRecords
                .FirstOrDefaultAsync(x => x.Id == model.DofRecordId);

            if (record == null)
                return NotFound();

            if (record.Status != DofStatus.ActionPlanPending)
            {
                TempData["ErrorMessage"] =
                    "Bu DÖF aksiyon planı aşamasında değildir.";

                return RedirectToAction(
                    nameof(Details),
                    new { id = record.Id });
            }
            if (model.PlannedCompletionDate.HasValue &&
                model.PlannedCompletionDate.Value.Date < DateTime.Today)
            {
                ModelState.AddModelError(
                    nameof(model.PlannedCompletionDate),
                    "Planlanan tamamlanma tarihi geçmiş bir tarih olamaz.");
            }

            if (model.Priority.HasValue &&
                !Enum.IsDefined(
                    typeof(ActionPriority),
                    model.Priority.Value))
            {
                ModelState.AddModelError(
                    nameof(model.Priority),
                    "Geçerli bir aksiyon önceliği seçiniz.");
            }

            ApplicationUser? responsibleUser = null;

            if (!string.IsNullOrWhiteSpace(model.ResponsibleUserId))
            {
                responsibleUser = await _context.Users
                    .FirstOrDefaultAsync(x =>
                        x.Id == model.ResponsibleUserId &&
                        x.IsActive &&
                        x.DepartmentId == record.DepartmentId);
            }

            if (responsibleUser == null)
            {
                ModelState.AddModelError(
                    nameof(model.ResponsibleUserId),
                    "Seçilen kullanıcı ilgili departmanda aktif değildir.");
            }

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = string.Join(
                    " ",
                    ModelState.Values
                        .SelectMany(x => x.Errors)
                        .Select(x => x.ErrorMessage));

                return RedirectToAction(
                    nameof(Details),
                    new { id = record.Id });
            }

            var actionItem = new ActionPlanItem
            {
                DofRecordId = record.Id,
                ActionDescription = model.ActionDescription.Trim(),
                ResponsibleUserId = responsibleUser!.Id,
                PlannedCompletionDate =
                    model.PlannedCompletionDate!.Value.Date,
                Priority = model.Priority!.Value,
                Status = ActionItemStatus.Pending,
                CreatedByUserId = currentUser.Id,
                CreatedAt = DateTime.UtcNow
            };

            _context.ActionPlanItems.Add(actionItem);

            record.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Yeni bir aksiyon planı eklendi.";

            return RedirectToAction(
                nameof(Details),
                new { id = record.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveActionPlan(int id)
        {
            var currentUser = await _userManager.GetUserAsync(User);

            if (currentUser == null || !currentUser.IsActive)
                return Forbid();

            var record = await _context.DofRecords
                .Include(x => x.ActionPlanItems)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (record == null)
                return NotFound();

            if (record.Status != DofStatus.ActionPlanPending)
            {
                TempData["ErrorMessage"] =
                    "Bu DÖF aksiyon planı aşamasında değildir.";

                return RedirectToAction(
                    nameof(Details),
                    new { id = record.Id });
            }

            if (!record.ActionPlanItems.Any())
            {
                TempData["ErrorMessage"] =
                    "Aksiyon planı onaylanmadan önce en az bir aksiyon eklenmelidir.";

                return RedirectToAction(
                    nameof(Details),
                    new { id = record.Id });
            }

            record.Status = DofStatus.ImplementationInProgress;
            record.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Aksiyon planı onaylandı. DÖF uygulama aşamasına geçirildi.";

            return RedirectToAction(
                nameof(Details),
                new { id = record.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CompleteActionPlanItem(
        CompleteActionPlanItemViewModel model)
        {
            var currentUser = await _userManager.GetUserAsync(User);

            if (currentUser == null || !currentUser.IsActive)
                return Forbid();

            var actionItem = await _context.ActionPlanItems
                .Include(x => x.DofRecord)
                .FirstOrDefaultAsync(x =>
                    x.Id == model.ActionPlanItemId);

            if (actionItem == null)
                return NotFound();

            if (actionItem.DofRecord.Status !=
                DofStatus.ImplementationInProgress)
            {
                TempData["ErrorMessage"] =
                    "Bu DÖF uygulama aşamasında değildir.";

                return RedirectToAction(
                    nameof(Details),
                    new { id = actionItem.DofRecordId });
            }

            if (actionItem.Status != ActionItemStatus.Pending)
            {
                TempData["ErrorMessage"] =
                    "Bu aksiyon daha önce tamamlanmıştır.";

                return RedirectToAction(
                    nameof(Details),
                    new { id = actionItem.DofRecordId });
            }

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = string.Join(
                    " ",
                    ModelState.Values
                        .SelectMany(x => x.Errors)
                        .Select(x => x.ErrorMessage));

                return RedirectToAction(
                    nameof(Details),
                    new { id = actionItem.DofRecordId });
            }

            actionItem.Status = ActionItemStatus.Completed;

            actionItem.CompletionDescription =
                model.CompletionDescription.Trim();

            actionItem.CompletedByUserId = currentUser.Id;
            actionItem.CompletedAt = DateTime.UtcNow;
            actionItem.UpdatedAt = DateTime.UtcNow;

            actionItem.DofRecord.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Aksiyon başarıyla tamamlandı.";

            return RedirectToAction(
                nameof(Details),
                new { id = actionItem.DofRecordId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CompleteImplementation(int id)
        {
            var currentUser = await _userManager.GetUserAsync(User);

            if (currentUser == null || !currentUser.IsActive)
                return Forbid();

            var record = await _context.DofRecords
                .Include(x => x.ActionPlanItems)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (record == null)
                return NotFound();

            if (record.Status != DofStatus.ImplementationInProgress)
            {
                TempData["ErrorMessage"] =
                    "Bu DÖF uygulama aşamasında değildir.";

                return RedirectToAction(
                    nameof(Details),
                    new { id = record.Id });
            }

            if (!record.ActionPlanItems.Any())
            {
                TempData["ErrorMessage"] =
                    "Bu DÖF'e ait herhangi bir aksiyon bulunmamaktadır.";

                return RedirectToAction(
                    nameof(Details),
                    new { id = record.Id });
            }

            var hasPendingAction = record.ActionPlanItems.Any(x =>
                x.Status != ActionItemStatus.Completed);

            if (hasPendingAction)
            {
                TempData["ErrorMessage"] =
                    "Uygulama aşamasını tamamlamak için bütün aksiyonlar tamamlanmalıdır.";

                return RedirectToAction(
                    nameof(Details),
                    new { id = record.Id });
            }

            record.Status = DofStatus.ClosureApprovalPending;
            record.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Uygulama aşaması tamamlandı. DÖF kapatma onayına gönderildi.";

            return RedirectToAction(
                nameof(Details),
                new { id = record.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveClosure(ApproveDofClosureViewModel model)
        {
            var currentUser = await _userManager.GetUserAsync(User);

            if (currentUser == null || !currentUser.IsActive)
                return Forbid();

            var record = await _context.DofRecords
                .Include(x => x.ClosureApproval)
                .FirstOrDefaultAsync(x => x.Id == model.DofRecordId);

            if (record == null)
                return NotFound();

            if (record.Status != DofStatus.ClosureApprovalPending)
            {
                TempData["ErrorMessage"] =
                    "Bu DÖF kapatma onayı aşamasında değildir.";

                return RedirectToAction(
                    nameof(Details),
                    new { id = record.Id });
            }

            if (record.ClosureApproval != null)
            {
                TempData["ErrorMessage"] =
                    "Bu DÖF için daha önce kapatma onayı verilmiştir.";

                return RedirectToAction(
                    nameof(Details),
                    new { id = record.Id });
            }

            if (string.IsNullOrWhiteSpace(model.ClosureNote))
            {
                ModelState.AddModelError(
                    nameof(model.ClosureNote),
                    "Kapatma açıklaması zorunludur.");
            }

            if (!ModelState.IsValid)
            {
                var errorMessage = ModelState.Values
                    .SelectMany(x => x.Errors)
                    .Select(x => x.ErrorMessage)
                    .FirstOrDefault();

                TempData["ErrorMessage"] =
                    errorMessage ?? "Kapatma bilgileri geçerli değildir.";

                return RedirectToAction(
                    nameof(Details),
                    new { id = record.Id });
            }

            var closureApproval = new DofClosureApproval
            {
                DofRecordId = record.Id,
                ClosureNote = model.ClosureNote.Trim(),
                ApprovedByUserId = currentUser.Id,
                ApprovedAt = DateTime.UtcNow
            };

            _context.DofClosureApprovals.Add(closureApproval);

            record.Status = DofStatus.Closed;
            record.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                $"{record.DofNumber} başarıyla kapatıldı.";

            return RedirectToAction(nameof(ClosureProcesses));
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DecideTemporaryMeasure(
            TemporaryMeasureDecisionViewModel model)
        {
            var currentUser = await _userManager.GetUserAsync(User);

            if (currentUser == null || !currentUser.IsActive)
                return Forbid();

            var record = await _context.DofRecords
                .FirstOrDefaultAsync(x => x.Id == model.DofRecordId);

            if (record == null)
                return NotFound();

            if (record.Status != DofStatus.TemporaryActionPending)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Bu DÖF geçici önlem aşamasında değildir.");
            }

            var isAdmin = await _userManager.IsInRoleAsync(
                currentUser,
                "SistemYoneticisi");

            var isAssignedManager =
                await _context.DofDepartmentAssignments.AnyAsync(x =>
                x.DofRecordId == record.Id &&
                x.AssignedManagerId == currentUser.Id);

            if (!isAdmin && !isAssignedManager)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Bu DÖF için geçici önlem kararı verme yetkiniz bulunmamaktadır");
            }

            if (model.TemporaryMeasureRequired == false &&
                string.IsNullOrWhiteSpace(model.NotRequiredReason))
            {
                ModelState.AddModelError(
                    nameof(model.NotRequiredReason),
                    "Geçici önlem gerekli değilse gerekçe yazılmalıdır.");
            }

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = string.Join(
                    " ",
                    ModelState.Values
                    .SelectMany(x => x.Errors)
                    .Select(x => x.ErrorMessage));

                return RedirectToAction(
                    nameof(Details),
                    new { id = record.Id });
            }

            record.TemporaryMeasureRequired = model.TemporaryMeasureRequired!.Value;

            record.TemporaryMeasureNotRequiredReason =
                model.TemporaryMeasureRequired == false
                ? model.NotRequiredReason!.Trim()
                : null;

            record.TemporaryMeasureDecisionByUserId = currentUser.Id;
            record.TemporaryMeasureDecisionDate = DateTime.UtcNow;
            record.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["SuccesMessage"] =
                model.TemporaryMeasureRequired == true
                ? "Geçici önlem gerekli kararı kaydedildi."
                : "Geçici önlem gerekli değil kararı gerekçesiyle kaydedildi.";

            return RedirectToAction(
                nameof(Details),
                new { id = record.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddTemporaryMeasure(
        CreateTemporaryMeasureViewModel model)
        {
            var currentUser = await _userManager.GetUserAsync(User);

            if (currentUser == null || !currentUser.IsActive)
                return Forbid();

            var record = await _context.DofRecords
                .FirstOrDefaultAsync(x => x.Id == model.DofRecordId);

            if (record == null)
                return NotFound();

            if (record.Status != DofStatus.TemporaryActionPending)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Bu DÖF geçici önlem aşamasında değildir.");
            }

            if (record.TemporaryMeasureRequired != true)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Bu DÖF için geçici önlem gerekli kararı verilmemiştir.");
            }

            var isAdmin = await _userManager.IsInRoleAsync(
                currentUser,
                "SistemYoneticisi");

            var isAssignedManager =
                await _context.DofDepartmentAssignments.AnyAsync(x =>
                    x.DofRecordId == record.Id &&
                    x.AssignedManagerId == currentUser.Id);

            if (!isAdmin && !isAssignedManager)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Bu DÖF'e geçici önlem ekleme yetkiniz bulunmamaktadır.");
            }

            var responsibleUser = await _context.Users
                .FirstOrDefaultAsync(x =>
                    x.Id == model.ResponsibleUserId &&
                    x.IsActive &&
                    x.DepartmentId == record.DepartmentId);

            if (responsibleUser == null)
            {
                ModelState.AddModelError(
                    nameof(model.ResponsibleUserId),
                    "Seçilen sorumlu kullanıcı geçerli değildir.");
            }

            if (model.PlannedCompletionDate.HasValue &&
                model.PlannedCompletionDate.Value.Date < DateTime.UtcNow.Date)
            {
                ModelState.AddModelError(
                    nameof(model.PlannedCompletionDate),
                    "Planlanan bitiş tarihi geçmiş bir tarih olamaz.");
            }

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = string.Join(
                    " ",
                    ModelState.Values
                        .SelectMany(x => x.Errors)
                        .Select(x => x.ErrorMessage));

                return RedirectToAction(
                    nameof(Details),
                    new { id = record.Id });
            }

            var temporaryMeasure = new TemporaryMeasure
            {
                DofRecordId = record.Id,
                Description = model.Description.Trim(),
                ResponsibleUserId = responsibleUser!.Id,
                PlannedCompletionDate =
                    model.PlannedCompletionDate!.Value.Date,
                Status = TemporaryMeasureStatus.Pending,
                CreatedByUserId = currentUser.Id,
                CreatedAt = DateTime.UtcNow
            };

            _context.TemporaryMeasures.Add(temporaryMeasure);

            record.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Geçici önlem başarıyla eklendi.";

            return RedirectToAction(
                nameof(Details),
                new { id = record.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CompleteTemporaryMeasure(
        CompleteTemporaryMeasureViewModel model)
        {
            var currentUser = await _userManager.GetUserAsync(User);

            if (currentUser == null || !currentUser.IsActive)
                return Forbid();

            var temporaryMeasure = await _context.TemporaryMeasures
                .Include(x => x.DofRecord)
                .FirstOrDefaultAsync(x =>
                    x.Id == model.TemporaryMeasureId);

            if (temporaryMeasure == null)
                return NotFound();

            var record = temporaryMeasure.DofRecord;

            if (record.Status != DofStatus.TemporaryActionPending)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Bu DÖF geçici önlem aşamasında değildir.");
            }

            if (temporaryMeasure.Status != TemporaryMeasureStatus.Pending)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Bu geçici önlem daha önce tamamlanmıştır.");
            }

            var isAdmin = await _userManager.IsInRoleAsync(
                currentUser,
                "SistemYoneticisi");

            var isResponsibleUser =
                temporaryMeasure.ResponsibleUserId == currentUser.Id;

            if (!isAdmin && !isResponsibleUser)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Bu geçici önlemi tamamlama yetkiniz bulunmamaktadır.");
            }

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = string.Join(
                    " ",
                    ModelState.Values
                        .SelectMany(x => x.Errors)
                        .Select(x => x.ErrorMessage));

                return RedirectToAction(
                    nameof(Details),
                    new { id = record.Id });
            }

            temporaryMeasure.CompletionDescription =
                model.CompletionDescription.Trim();

            temporaryMeasure.ActualCompletionDate = DateTime.UtcNow;
            temporaryMeasure.CompletedByUserId = currentUser.Id;
            temporaryMeasure.Status = TemporaryMeasureStatus.Completed;

            record.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Geçici önlem başarıyla tamamlandı.";

            return RedirectToAction(
                nameof(Details),
                new { id = record.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> FinishTemporaryMeasureStage(int id)
        {
            var currentUser = await _userManager.GetUserAsync(User);

            if (currentUser == null || !currentUser.IsActive)
                return Forbid();

            var record = await _context.DofRecords
                .Include(x => x.TemporaryMeasures)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (record == null)
                return NotFound();

            if (record.Status != DofStatus.TemporaryActionPending)
            {
                TempData["ErrorMessage"] =
                    "Bu DÖF geçici önlem aşamasında değildir.";

                return RedirectToAction(nameof(Details), new { id });
            }

            var isAdmin = await _userManager.IsInRoleAsync(
                currentUser,
                "SistemYoneticisi");

            var isAssignedManager =
                await _context.DofDepartmentAssignments.AnyAsync(x =>
                    x.DofRecordId == record.Id &&
                    x.AssignedManagerId == currentUser.Id);

            if (!isAdmin && !isAssignedManager)
            {
                TempData["ErrorMessage"] =
                    "Geçici önlem aşamasını tamamlama yetkiniz bulunmamaktadır.";

                return RedirectToAction(nameof(Details), new { id });
            }

            if (record.TemporaryMeasureRequired == null)
            {
                TempData["ErrorMessage"] =
                    "Önce geçici önlem gerekliliği hakkında karar verilmelidir.";

                return RedirectToAction(nameof(Details), new { id });
            }

            if (record.TemporaryMeasureRequired == true)
            {
                if (!record.TemporaryMeasures.Any())
                {
                    TempData["ErrorMessage"] =
                        "Aşama tamamlanmadan önce en az bir geçici önlem eklenmelidir.";

                    return RedirectToAction(nameof(Details), new { id });
                }

                if (record.TemporaryMeasures.Any(x =>
                    x.Status != TemporaryMeasureStatus.Completed))
                {
                    TempData["ErrorMessage"] =
                        "Bütün geçici önlemler tamamlanmadan sonraki aşamaya geçilemez.";

                    return RedirectToAction(nameof(Details), new { id });
                }
            }

            record.Status = DofStatus.SolutionTeamAssignmentPending;
            record.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
              "Geçici önlem aşaması tamamlandı. DÖF çözüm ekibi ataması aşamasına geçirildi.";
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new CreateDofViewModel();
            await PrepareFormAsync(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateDofViewModel model)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null || !currentUser.IsActive)
                return Forbid();

            var isAdmin = await _userManager.IsInRoleAsync(currentUser, "SistemYoneticisi");
            if (!currentUser.CanCreateDof && !isAdmin)
                return Forbid();

            if (model.DetectionDate.HasValue && model.DetectionDate.Value.Date > DateTime.Today)
                ModelState.AddModelError(nameof(model.DetectionDate), "Tespit tarihi gelecekte olamaz.");

            if (model.CompanyId.HasValue && model.CompanyId != currentUser.CompanyId && !isAdmin)
                ModelState.AddModelError(nameof(model.CompanyId), "Yalnızca bağlı olduğunuz şirket için DÖF açabilirsiniz.");

            if (model.ProductionSiteId.HasValue && model.ProductionSiteId != currentUser.ProductionSiteId && !isAdmin)
                ModelState.AddModelError(nameof(model.ProductionSiteId), "Yalnızca bağlı olduğunuz üretim yeri için DÖF açabilirsiniz.");

            if (model.FactoryId.HasValue && model.CompanyId.HasValue &&
                !await _context.Factories.AnyAsync(x => x.Id == model.FactoryId && x.CompanyId == model.CompanyId && x.IsActive))
                ModelState.AddModelError(nameof(model.FactoryId), "Seçilen fabrika bu şirkete bağlı değildir.");

            if (model.ProductionSiteId.HasValue && model.FactoryId.HasValue &&
                !await _context.ProductionSites.AnyAsync(x => x.Id == model.ProductionSiteId && x.FactoryId == model.FactoryId && x.IsActive))
                ModelState.AddModelError(nameof(model.ProductionSiteId), "Seçilen üretim yeri bu fabrikaya bağlı değildir.");

            if (model.DepartmentId.HasValue && model.ProductionSiteId.HasValue &&
                !await _context.Departments.AnyAsync(x => x.Id == model.DepartmentId && x.ProductionSiteId == model.ProductionSiteId && x.IsActive))
                ModelState.AddModelError(nameof(model.DepartmentId), "Seçilen departman bu üretim yerine bağlı değildir.");

            var uploadedAttachments = model.Attachments
              .Where(x => x.Length > 0)
              .ToList();

            if (uploadedAttachments.Count > MaxAttachmentCount)
            {
                ModelState.AddModelError(
                    nameof(model.Attachments),
                    $"En fazla {MaxAttachmentCount} dosya ekleyebilirsiniz.");
            }

            foreach (var attachment in uploadedAttachments)
            {
                var originalFileName = Path.GetFileName(attachment.FileName);
                var extension = Path.GetExtension(originalFileName).ToLowerInvariant();

                if (!AllowedAttachmentExtensions.Contains(extension))
                {
                    ModelState.AddModelError(
                        nameof(model.Attachments),
                        $"{originalFileName} dosya türüne izin verilmiyor.");
                }

                if (attachment.Length > MaxAttachmentSize)
                {
                    ModelState.AddModelError(
                        nameof(model.Attachments),
                        $"{originalFileName} dosyası 10 MB sınırını aşıyor.");
                }

                if (originalFileName.Length > 255)
                {
                    ModelState.AddModelError(
                        nameof(model.Attachments),
                        "Dosya adı en fazla 255 karakter olabilir.");
                }
            }

            if (!ModelState.IsValid)
            {
                await PrepareFormAsync(model);
                return View(model);
            }

            var record = new DofRecord
            {
                DofNumber = await GenerateDofNumberAsync(),
                CompanyId = model.CompanyId!.Value,
                FactoryId = model.FactoryId!.Value,
                ProductionSiteId = model.ProductionSiteId!.Value,
                DepartmentId = model.DepartmentId!.Value,
                ProcessSource = model.ProcessSource.Trim(),
                DofType = model.DofType.Trim(),
                Category = model.Category.Trim(),
                NotificationMethod = model.NotificationMethod.Trim(),
                DetectionDate = model.DetectionDate!.Value.Date,
                Title = model.Title.Trim(),
                Description = model.Description.Trim(),
                Status = DofStatus.QualityApprovalPending,
                CreatedByUserId = currentUser.Id,
                CreatedAt = DateTime.UtcNow
            };

            _context.DofRecords.Add(record);
            await _context.SaveChangesAsync();

            var attachmentDirectory = Path.Combine(
             _environment.ContentRootPath,
             "App_Data",
             "DofAttachments");

            Directory.CreateDirectory(attachmentDirectory);

            foreach (var attachment in uploadedAttachments)
            {
                var originalFileName = Path.GetFileName(attachment.FileName);
                var extension = Path
                    .GetExtension(originalFileName)
                    .ToLowerInvariant();

                var storedFileName =
                    $"{Guid.NewGuid():N}{extension}";

                var filePath = Path.Combine(
                    attachmentDirectory,
                    storedFileName);

                await using (var fileStream = new FileStream(
                    filePath,
                    FileMode.CreateNew))
                {
                    await attachment.CopyToAsync(fileStream);
                }

                var contentType = extension switch
                {
                    ".pdf" => "application/pdf",
                    ".png" => "image/png",
                    ".jpg" => "image/jpeg",
                    ".jpeg" => "image/jpeg",
                    ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                    ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    _ => "application/octet-stream"
                };

                _context.DofAttachments.Add(new DofAttachment
                {
                    DofRecordId = record.Id,
                    OriginalFileName = originalFileName,
                    StoredFileName = storedFileName,
                    ContentType = contentType,
                    FileSize = attachment.Length,
                    UploadedByUserId = currentUser.Id,
                    UploadedAt = DateTime.UtcNow
                });
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"{record.DofNumber} numaralı DÖF kaydı oluşturuldu ve kalite onayına gönderildi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var record = await _context.DofRecords.AsNoTracking()
                .Include(x => x.QualityApprovals)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (record == null)
                return NotFound();

            if (record.Status != DofStatus.RevisionRequested)
            {
                TempData["ErrorMessage"] = "Yalnızca düzenleme bekleyen DÖF kayıtları düzenlenebilir.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var model = new EditDofViewModel
            {
                Id = record.Id,
                DofNumber = record.DofNumber,
                RevisionReason = record.QualityApprovals
                    .Where(x => x.Decision == QualityApprovalDecision.RevisionRequested)
                    .OrderByDescending(x => x.DecidedAt)
                    .Select(x => x.Comment)
                    .FirstOrDefault() ?? string.Empty,
                CompanyId = record.CompanyId,
                FactoryId = record.FactoryId,
                ProductionSiteId = record.ProductionSiteId,
                DepartmentId = record.DepartmentId,
                ProcessSource = record.ProcessSource,
                DofType = record.DofType,
                Category = record.Category,
                NotificationMethod = record.NotificationMethod,
                DetectionDate = record.DetectionDate,
                Title = record.Title,
                Description = record.Description
            };

            await PrepareEditFormAsync(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditDofViewModel model)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null || !currentUser.IsActive)
                return Forbid();

            var record = await _context.DofRecords
                .Include(x => x.QualityApprovals)
                .FirstOrDefaultAsync(x => x.Id == model.Id);

            if (record == null)
                return NotFound();

            if (record.Status != DofStatus.RevisionRequested)
            {
                TempData["ErrorMessage"] = "Bu DÖF artık düzenleme aşamasında değildir.";
                return RedirectToAction(nameof(Details), new { id = record.Id });
            }

            model.DofNumber = record.DofNumber;
            model.RevisionReason = record.QualityApprovals
                .Where(x => x.Decision == QualityApprovalDecision.RevisionRequested)
                .OrderByDescending(x => x.DecidedAt)
                .Select(x => x.Comment)
                .FirstOrDefault() ?? string.Empty;

            if (model.DetectionDate.HasValue && model.DetectionDate.Value.Date > DateTime.Today)
                ModelState.AddModelError(nameof(model.DetectionDate), "Tespit tarihi gelecekte olamaz.");

            if (model.FactoryId.HasValue && model.CompanyId.HasValue &&
                !await _context.Factories.AnyAsync(x => x.Id == model.FactoryId && x.CompanyId == model.CompanyId && x.IsActive))
                ModelState.AddModelError(nameof(model.FactoryId), "Seçilen fabrika bu şirkete bağlı değildir.");

            if (model.ProductionSiteId.HasValue && model.FactoryId.HasValue &&
                !await _context.ProductionSites.AnyAsync(x => x.Id == model.ProductionSiteId && x.FactoryId == model.FactoryId && x.IsActive))
                ModelState.AddModelError(nameof(model.ProductionSiteId), "Seçilen üretim yeri bu fabrikaya bağlı değildir.");

            if (model.DepartmentId.HasValue && model.ProductionSiteId.HasValue &&
                !await _context.Departments.AnyAsync(x => x.Id == model.DepartmentId && x.ProductionSiteId == model.ProductionSiteId && x.IsActive))
                ModelState.AddModelError(nameof(model.DepartmentId), "Seçilen departman bu üretim yerine bağlı değildir.");

            if (!ModelState.IsValid)
            {
                await PrepareEditFormAsync(model);
                return View(model);
            }

            record.CompanyId = model.CompanyId!.Value;
            record.FactoryId = model.FactoryId!.Value;
            record.ProductionSiteId = model.ProductionSiteId!.Value;
            record.DepartmentId = model.DepartmentId!.Value;
            record.ProcessSource = model.ProcessSource.Trim();
            record.DofType = model.DofType.Trim();
            record.Category = model.Category.Trim();
            record.NotificationMethod = model.NotificationMethod.Trim();
            record.DetectionDate = model.DetectionDate!.Value.Date;
            record.Title = model.Title.Trim();
            record.Description = model.Description.Trim();
            record.Status = DofStatus.QualityApprovalPending;
            record.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"{record.DofNumber} güncellendi ve yeniden kalite onayına gönderildi.";
            return RedirectToAction(nameof(Details), new { id = record.Id });
        }

        private async Task<string> GenerateDofNumberAsync()
        {
            var year = DateTime.Today.Year;
            var prefix = $"DOF-{year}-";
            var lastNumber = await _context.DofRecords
                .Where(x => x.DofNumber.StartsWith(prefix))
                .OrderByDescending(x => x.DofNumber)
                .Select(x => x.DofNumber)
                .FirstOrDefaultAsync();

            var sequence = 1;
            if (lastNumber != null && int.TryParse(lastNumber[prefix.Length..], out var parsed))
                sequence = parsed + 1;

            return $"{prefix}{sequence:000000}";
        }

        private async Task PrepareFormAsync(CreateDofViewModel model)
        {
            model.Companies = await _context.Companies.AsNoTracking().Where(x => x.IsActive)
                .OrderBy(x => x.Name).Select(x => new SelectListItem(x.Name, x.Id.ToString())).ToListAsync();
            model.Factories = await _context.Factories.AsNoTracking().Where(x => x.IsActive)
                .OrderBy(x => x.Name).Select(x => new SelectListItem(x.Name, x.Id.ToString())).ToListAsync();
            model.ProductionSites = await _context.ProductionSites.AsNoTracking().Where(x => x.IsActive)
                .OrderBy(x => x.Name).Select(x => new SelectListItem(x.Name, x.Id.ToString())).ToListAsync();
            model.Departments = await _context.Departments.AsNoTracking().Where(x => x.IsActive)
                .OrderBy(x => x.Name).Select(x => new SelectListItem(x.Name, x.Id.ToString())).ToListAsync();
        }

        private async Task PrepareEditFormAsync(EditDofViewModel model)
        {
            model.Companies = await _context.Companies.AsNoTracking().Where(x => x.IsActive)
                .OrderBy(x => x.Name).Select(x => new SelectListItem(x.Name, x.Id.ToString())).ToListAsync();
            model.Factories = await _context.Factories.AsNoTracking().Where(x => x.IsActive)
                .OrderBy(x => x.Name).Select(x => new SelectListItem(x.Name, x.Id.ToString())).ToListAsync();
            model.ProductionSites = await _context.ProductionSites.AsNoTracking().Where(x => x.IsActive)
                .OrderBy(x => x.Name).Select(x => new SelectListItem(x.Name, x.Id.ToString())).ToListAsync();
            model.Departments = await _context.Departments.AsNoTracking().Where(x => x.IsActive)
                .OrderBy(x => x.Name).Select(x => new SelectListItem(x.Name, x.Id.ToString())).ToListAsync();
        }
    }
}
