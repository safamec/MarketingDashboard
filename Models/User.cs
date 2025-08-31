namespace MarketingDashboard.Models
{
    public class User
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Email { get; set; }

        public List<Campaign> Campaigns { get; set; } = new();
    }
}
