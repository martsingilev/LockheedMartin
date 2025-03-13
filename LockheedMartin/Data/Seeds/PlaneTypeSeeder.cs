using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using LockheedMartin.Models;
using LockheedMartin.Data;

public static class PlaneTypeSeeder
{
    public static async Task Initialize(IServiceProvider serviceProvider)
    {
        using (var scope = serviceProvider.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            // Ensure the database is created
            await context.Database.EnsureCreatedAsync();

            // Check if PlaneTypes already exist
            if (!context.PlaneTypes.Any())
            {
                var planeTypes = new List<PlaneType>
                {
                    new PlaneType
                    {
                        Name = "Товарен самолет",
                        Description = "Самолет за транспортиране на товари и екипировка."
                    },
                    new PlaneType
                    {
                        Name = "Многоцелеви изтребител",
                        Description = "Изтребител, способен да изпълнява различни задачи като бойни операции и разузнаване."
                    },
                    new PlaneType
                    {
                        Name = "Стелт изтребител",
                        Description = "Изтребител с ниска забележимост, проектиран да избягва радиолокационно откриване."
                    },
                    new PlaneType
                    {
                        Name = "Летящ радар",
                        Description = "Самолет, оборудван с радарни системи за откриване и проследяване на цели."
                    }
                };

                // Add and save the seeded data
                await context.PlaneTypes.AddRangeAsync(planeTypes);
                await context.SaveChangesAsync();
            }
        }
    }
}