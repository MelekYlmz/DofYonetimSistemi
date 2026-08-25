using DofYonetimSistemi.Data;
using DofYonetimSistemi.Models.Dof;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DofYonetimSistemi.Documents;
using QuestPDF.Fluent;

namespace DofYonetimSistemi.Controllers
{
    [Authorize]
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [ResponseCache(
            NoStore = true,
            Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> Index(
            string? search,
            DofStatus? result)
        {
            var query = _context.DofRecords
                .AsNoTracking()
                .Where(x =>
                    x.Status == DofStatus.Closed ||
                    x.Status == DofStatus.Rejected)
                .Include(x => x.Company)
                .Include(x => x.Factory)
                .Include(x => x.ProductionSite)
                .Include(x => x.Department)
                .Include(x => x.CreatedByUser)
                .Include(x => x.ClosureApproval)
                    .ThenInclude(x => x.ApprovedByUser)
                .Include(x => x.QualityApprovals)
                    .ThenInclude(x => x.DecidedByUser)
                .AsQueryable();

            //Kullanıcı raporlar sayfasında DÖF numarası veya başlık üzerinden arama yapabilecek.
            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                query = query.Where(x =>
                    x.DofNumber.Contains(search) ||
                    x.Title.Contains(search));
            }

            if (result == DofStatus.Closed ||
                result == DofStatus.Rejected)
            {
                query = query.Where(x => x.Status == result);
            }

            ViewBag.Search = search;
            ViewBag.Result = result;

            var records = await query
                .OrderByDescending(x =>
                    x.UpdatedAt ?? x.CreatedAt)
                .ToListAsync();

            return View(records);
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

                .Include(x => x.TemporaryMeasureDecisionByUser)

                .Include(x => x.TemporaryMeasures)
                    .ThenInclude(x => x.ResponsibleUser)

                .Include(x => x.TemporaryMeasures)
                    .ThenInclude(x => x.CreatedByUser)

                .Include(x => x.TemporaryMeasures)
                    .ThenInclude(x => x.CompletedByUser)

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

                .Include(x => x.Attachments)
                    .ThenInclude(x => x.UploadedByUser)

                .AsSplitQuery()

                .FirstOrDefaultAsync(x =>
                    x.Id == id &&
                    (x.Status == DofStatus.Closed ||
                     x.Status == DofStatus.Rejected));

            if (record == null)
            {
                return NotFound();
            }

            return View(record);
        }

        [HttpGet]
        public async Task<IActionResult> PreviewPdf(int id)
        {
            var record = await GetPdfRecordAsync(id);

            if (record == null)
            {
                return NotFound();
            }

            var document = new DofReportDocument(record);

            var pdfBytes = document.GeneratePdf();

            return File(
                pdfBytes,
                "application/pdf");
        }

        [HttpGet]
        public async Task<IActionResult> DownloadPdf(int id)
        {
            var record = await GetPdfRecordAsync(id);

            if (record == null)
            {
                return NotFound();
            }

            var document = new DofReportDocument(record);

            var pdfBytes = document.GeneratePdf();

            var fileName =
                $"{record.DofNumber}-Dof-Raporu.pdf";

            return File(
                pdfBytes,
                "application/pdf",
                fileName);
        }

        private async Task<DofRecord?> GetPdfRecordAsync(int id)
        {
            return await _context.DofRecords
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

                .Include(x => x.TemporaryMeasureDecisionByUser)

                .Include(x => x.TemporaryMeasures)
                    .ThenInclude(x => x.ResponsibleUser)

                .Include(x => x.TemporaryMeasures)
                    .ThenInclude(x => x.CreatedByUser)

                .Include(x => x.TemporaryMeasures)
                    .ThenInclude(x => x.CompletedByUser)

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

                .Include(x => x.Attachments)
                    .ThenInclude(x => x.UploadedByUser)

                .AsSplitQuery()

                .FirstOrDefaultAsync(x =>
                    x.Id == id &&
                    (x.Status == DofStatus.Closed ||
                     x.Status == DofStatus.Rejected));
        }
    }
}
