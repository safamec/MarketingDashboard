using System.Collections.Generic;

namespace MarketingDashboard.Models
{
    public class DashboardViewModel
    {
        public int TotalCampaigns { get; set; }
        public int TotalUsers { get; set; }
        public int TotalClicks { get; set; }
        public int TotalConversions { get; set; }
        public List<string> CampaignNames { get; set; } = new();
        public List<int> Impressions { get; set; } = new();
        public List<int> Clicks { get; set; } = new();

        public List<User> Users { get; set; } = new();
    }
}
