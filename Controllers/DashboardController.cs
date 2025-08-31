using MarketingDashboard.Data;
using MarketingDashboard.Models;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace MarketingDashboard.Controllers
{
    public class DashboardController : Controller
    {
        private readonly MarketingContext _context;

        public DashboardController(MarketingContext context)
        {
            _context = context;
        }

        public IActionResult Index(int? filterUserId)
        {
            // Seed sample data if empty
            DbSeeder.SeedSampleData(_context);

            var campaigns = _context.Campaigns.AsQueryable();
            var users = _context.Users.ToList();

            if (filterUserId.HasValue)
            {
                campaigns = campaigns.Where(c => c.UserId == filterUserId.Value);
            }

            var model = new DashboardViewModel
            {
                TotalCampaigns = campaigns.Count(),
                TotalUsers = users.Count,
                TotalClicks = campaigns.Sum(c => c.Clicks),
                TotalConversions = campaigns.Sum(c => c.Conversions),
                CampaignNames = campaigns.Select(c => c.Name).ToList(),
                Impressions = campaigns.Select(c => c.Impressions).ToList(),
                Clicks = campaigns.Select(c => c.Clicks).ToList(),
                Users = users
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult SetLanguage(string culture, string returnUrl)
        {
            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                new Microsoft.AspNetCore.Http.CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1) }
            );

            return LocalRedirect(returnUrl ?? "/Dashboard");
        }
    }
}
