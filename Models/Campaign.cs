namespace MarketingDashboard.Models
{
    public class Campaign
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public decimal Budget { get; set; }
        public int Impressions { get; set; }
        public int Clicks { get; set; }
        public int Conversions { get; set; }

        // Link to User
        public int UserId { get; set; }
        public User? User { get; set; }
    }
}

