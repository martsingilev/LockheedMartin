using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using LockheedMartin.Models;
using LockheedMartin.Data;
using LockheedMartin.Enums;

public static class InquirySeeder
{
    public static async Task Initialize(IServiceProvider serviceProvider)
    {
        using (var scope = serviceProvider.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            // Ensure the database is created
            await context.Database.EnsureCreatedAsync();

            // Check if inquiries already exist
            if (!context.Inquiries.Any())
            {
                // Fetch all planes from the database
                var planes = await context.Planes.ToListAsync();

                var inquiries = new List<Inquiry>
                {
                    new Inquiry
                    {
                        Subject = "Запитване за SR-71 Блекбард",
                        Content = "Искам да получа повече информация за SR-71 Блекбард и възможностите му за разузнаване.",
                        Email = "info@company1.com",
                        FirmName = "Компания АД",
                        UIC = "123456789",
                        Custodian = "Иван Иванов",
                        Country = Country.Bulgaria.ToString(),
                        City = "София",
                        Address = "бул. Витоша 10",
                        CreatedAt = DateTime.Now.AddDays(-10),
                        Status = InquiryStatus.Completed,
                        PlaneId = planes.FirstOrDefault(p => p.Name == "SR-71 Блекбард")?.Id ?? 0
                    },
                    new Inquiry
                    {
                        Subject = "Запитване за F-35 Lightning II",
                        Content = "Имам интерес към F-35 Lightning II. Моля, изпратете ми подробна информация.",
                        Email = "contact@firm2.com",
                        FirmName = "Фирма ООД",
                        UIC = "987654321",
                        Custodian = "Петър Петров",
                        Country = Country.Germany.ToString(),
                        City = "Берлин",
                        Address = "Alexanderplatz 5",
                        CreatedAt = DateTime.Now.AddDays(-5),
                        Status = InquiryStatus.Pending,
                        PlaneId = planes.FirstOrDefault(p => p.Name == "F-35 Lightning II")?.Id ?? 0
                    },
                    new Inquiry
                    {
                        Subject = "Запитване за C-5 Galaxy",
                        Content = "Търсим информация за транспортния самолет C-5 Galaxy и неговите товарни възможности.",
                        Email = "sales@transportco.com",
                        FirmName = "Транспортна Компания ЕООД",
                        UIC = "567890123",
                        Custodian = "Георги Георгиев",
                        Country = Country.UnitedStates.ToString(),
                        City = "Ню Йорк",
                        Address = "Wall Street 20",
                        CreatedAt = DateTime.Now.AddDays(-7),
                        Status = InquiryStatus.InProgress,
                        PlaneId = planes.FirstOrDefault(p => p.Name == "C-5 Galaxy")?.Id ?? 0
                    },
                    new Inquiry
                    {
                        Subject = "Запитване за U-2 Шпионски самолет",
                        Content = "Искам да разбера повече за U-2 Шпионски самолет и неговите разузнавателни способности.",
                        Email = "admin@spyagency.com",
                        FirmName = "Разузнавателна Агенция",
                        UIC = "345678901",
                        Custodian = "Мария Маринова",
                        Country = Country.UnitedKingdom.ToString(),
                        City = "Лондон",
                        Address = "Baker Street 221B",
                        CreatedAt = DateTime.Now.AddDays(-3),
                        Status = InquiryStatus.Pending,
                        PlaneId = planes.FirstOrDefault(p => p.Name == "U-2 Шпионски самолет")?.Id ?? 0
                    },
                    new Inquiry
                    {
                        Subject = "Запитване за C-130 Hercules",
                        Content = "Търсим информация за C-130 Hercules и неговата универсалност в различни мисии.",
                        Email = "logistics@cargo.com",
                        FirmName = "Логистическа Фирма ЕООД",
                        UIC = "234567890",
                        Custodian = "Станислав Стоянов",
                        Country = Country.France.ToString(),
                        City = "Париж",
                        Address = "Champs-Élysées 15",
                        CreatedAt = DateTime.Now,
                        Status = InquiryStatus.Completed,
                        PlaneId = planes.FirstOrDefault(p => p.Name == "C-130 Hercules")?.Id ?? 0
                    }
                };

                // Add and save the seeded data
                await context.Inquiries.AddRangeAsync(inquiries);
                await context.SaveChangesAsync();
            }
        }
    }
}