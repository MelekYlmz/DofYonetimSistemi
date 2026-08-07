using System.ComponentModel.DataAnnotations;
using DofYonetimSistemi.Models.Identity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DofYonetimSistemi.Areas.Identity.Pages.Account;

public class LoginModel : PageModel
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<LoginModel> _logger;

    public LoginModel(
        SignInManager<ApplicationUser> signInManager,
        UserManager<ApplicationUser> userManager,
        ILogger<LoginModel> logger)
    {
        _signInManager = signInManager;
        _userManager = userManager;
        _logger = logger;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? ReturnUrl { get; set; }

    [TempData]
    public string? ErrorMessage { get; set; }

    public class InputModel
    {
        [Required(ErrorMessage = "E-posta adresi zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        [Display(Name = "E-posta adresi")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Parola zorunludur.")]
        [DataType(DataType.Password)]
        [Display(Name = "Parola")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Beni hatırla")]
        public bool RememberMe { get; set; }
    }

    public async Task OnGetAsync(string? returnUrl = null)
    {
        if (!string.IsNullOrEmpty(ErrorMessage))
            ModelState.AddModelError(string.Empty, ErrorMessage);

        returnUrl ??= Url.Content("~/Dashboard");
        await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);
        ReturnUrl = returnUrl;
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        returnUrl ??= Url.Content("~/Dashboard");
        ReturnUrl = returnUrl;

        if (!ModelState.IsValid)
            return Page();

        var email = Input.Email.Trim();
        var user = await _userManager.FindByEmailAsync(email);

        // Kullanıcının sistemde bulunup bulunmadığına ilişkin ayrıntıyı dışarı
        // vermemek için bulunamayan hesaplarda genel hata mesajı gösterilir.
        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "E-posta adresi veya parola hatalı.");
            return Page();
        }

        if (!user.IsActive)
        {
            ModelState.AddModelError(
                string.Empty,
                "Bu kullanıcı hesabı pasif durumdadır. Lütfen sistem yöneticinize başvurunuz.");
            return Page();
        }

        var result = await _signInManager.PasswordSignInAsync(
            user,
            Input.Password,
            Input.RememberMe,
            lockoutOnFailure: true);

        if (result.Succeeded)
        {
            user.LastLoginAt = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);

            _logger.LogInformation("Kullanıcı sisteme giriş yaptı: {UserId}", user.Id);
            return LocalRedirect(returnUrl);
        }

        if (result.IsLockedOut)
        {
            _logger.LogWarning("Kullanıcı hesabı geçici olarak kilitlendi: {UserId}", user.Id);
            ModelState.AddModelError(
                string.Empty,
                "Çok sayıda hatalı deneme yapıldı. Lütfen daha sonra tekrar deneyiniz.");
            return Page();
        }

        if (result.IsNotAllowed)
        {
            ModelState.AddModelError(
                string.Empty,
                "Bu hesapla girişe izin verilmiyor. Lütfen sistem yöneticinize başvurunuz.");
            return Page();
        }

        ModelState.AddModelError(string.Empty, "E-posta adresi veya parola hatalı.");
        return Page();
    }
}
