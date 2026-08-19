using DofYonetimSistemi.Models.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using DofYonetimSistemi.Data;
using DofYonetimSistemi.Models.Dof;
using Microsoft.EntityFrameworkCore;

namespace DofYonetimSistemi.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public DashboardController(
    ApplicationDbContext context,
    UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);

        if (user is null)
            return Challenge();

        ViewBag.TotalDofCount =
            await _context.DofRecords.CountAsync();

        ViewBag.PendingApprovalCount =
            await _context.DofRecords.CountAsync(x =>
                x.Status == DofStatus.QualityApprovalPending);

        ViewBag.ClosedDofCount =
            await _context.DofRecords.CountAsync(x =>
                x.Status == DofStatus.Closed);

        ViewBag.ActiveDofCount =
            await _context.DofRecords.CountAsync(x =>
                x.Status != DofStatus.Draft &&
                x.Status != DofStatus.Rejected &&
                x.Status != DofStatus.Closed);

        ViewBag.DisplayName =
            User.Identity?.Name ?? user.Email ?? "Yönetici";
        ViewBag.Email = user.Email ?? "-";

        return View();
    }
}
