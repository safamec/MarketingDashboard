using MarketingDashboard.Data;
using MarketingDashboard.Models;
using System;
using System.Collections.Generic;
using System.Linq;

public static class DbSeeder
{
    public static void SeedSampleData(MarketingContext context)
    {
        // Seed campaigns
        if (!context.Campaigns.Any())
        {
            var campaigns = new List<Campaign>
            {
                new Campaign
                {
                    Name = "Summer Sale 2025",
                    StartDate = DateTime.Now.AddDays(-30),
                    EndDate = DateTime.Now.AddDays(10),
                    Clicks = 5000,
                    Conversions = 450,
                    Impressions = 100000,
                    Budget = 5000
                },
                new Campaign
                {
                    Name = "Back to School Promo",
                    StartDate = DateTime.Now.AddDays(-15),
                    EndDate = DateTime.Now.AddDays(15),
                    Clicks = 3500,
                    Conversions = 300,
                    Impressions = 70000,
                    Budget = 3000
                },
                new Campaign
                {
                    Name = "Holiday Special 2025",
                    StartDate = DateTime.Now.AddDays(5),
                    EndDate = DateTime.Now.AddDays(25),
                    Clicks = 7500,
                    Conversions = 600,
                    Impressions = 150000,
                    Budget = 8000
                }
            };

            context.Campaigns.AddRange(campaigns);
        }

        // Seed users
        if (!context.Users.Any())
        {
            var users = new List<User>
            {
                new User { Name = "Alice", Email = "alice@example.com" },
                new User { Name = "Bob", Email = "bob@example.com" },
                new User { Name = "Charlie", Email = "charlie@example.com" }
            };

            context.Users.AddRange(users);
        }

        context.SaveChanges();
    }
}
