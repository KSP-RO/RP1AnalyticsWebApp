using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;
using RP1AnalyticsWebApp.Models;
using RP1AnalyticsWebApp.Services;

namespace RP1AnalyticsWebApp.Areas.Identity.Pages.Account.Manage
{
    [Authorize(Roles = Constants.Roles.Member)]
    [EnableRateLimiting(Constants.RateLimitPolicies.Upload)]
    public partial class EditCareerModel : PageModel
    {
        public string Username { get; set; }
        [BindProperty] public IndexModel.CareerInputModel Input { get; set; }
        private readonly UserManager<WebAppUser> _userManager;
        private readonly CareerLogService _careerLogService;

        public CareerLog CareerLog { get; private set; }

        public EditCareerModel(UserManager<WebAppUser> userManager, CareerLogService careerLogService)
        {
            _userManager = userManager;
            _careerLogService = careerLogService;
            Input = new IndexModel.CareerInputModel();
        }

        private async Task LoadAsync(WebAppUser user)
        {
            var userName = await _userManager.GetUserNameAsync(user);
            Username = userName;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");
            }

            CareerLog = await _careerLogService.GetByTokenAsync(RouteData.Values["token"].ToString());
            if (CareerLog == null || CareerLog.UserLogin != User.Identity.Name) return NotFound();

            if (CareerLog.CareerLogMeta != null) InitFieldValues();
            else Input.CareerName = CareerLog.Name;

            await LoadAsync(user);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            string token = RouteData.Values["token"].ToString();
            CareerLog c = await _careerLogService.GetByTokenAsync(token);
            if (c == null || c.UserLogin != User.Identity.Name) return NotFound();

            if (!ModelState.IsValid)
            {
                return Page();
            }

            await _careerLogService.UpdateMetaByTokenAsync(token,
                Input.CareerName,
                CreateCareerLogMeta());

            return new RedirectToPageResult("Index");
        }

        public CareerLogMeta CreateCareerLogMeta()
        {
            return new CareerLogMeta
            {
                CareerPlaystyle = Input.CareerPlaystyle,
                DifficultyLevel = Input.DifficultyLevel,
                FailureModel = Input.FailureModel,
                DescriptionText = Input.DescriptionText,
                ModRecency = Input.ModRecency,
                VersionTag = Input.ModVersion?.ToString(),
                VersionSort = CareerLogMeta.CreateSortableVersion(Input.ModVersion),
                CreationDate = Input.CreationDate.HasValue ? DateTime.SpecifyKind(Input.CreationDate.Value, DateTimeKind.Utc) : (DateTime?)null
            };
        }

        private void InitFieldValues()
        {
            Input.CareerName = CareerLog.Name;
            Input.DifficultyLevel = CareerLog.CareerLogMeta.DifficultyLevel;
            Input.FailureModel = CareerLog.CareerLogMeta.FailureModel;
            Input.CareerPlaystyle = CareerLog.CareerLogMeta.CareerPlaystyle;
            Input.DescriptionText = CareerLog.CareerLogMeta.DescriptionText;
            Input.ModRecency = CareerLog.CareerLogMeta.ModRecency;
            Input.ModVersion = string.IsNullOrWhiteSpace(CareerLog.CareerLogMeta.VersionTag) ? null : new Version(CareerLog.CareerLogMeta.VersionTag);
            Input.CreationDate = CareerLog.CareerLogMeta.CreationDate;
        }
    }
}