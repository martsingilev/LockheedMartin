using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using LockheedMartin.Models;
using LockheedMartin.Data;

public static class PlaneSeeder
{
    public static async Task Initialize(IServiceProvider serviceProvider)
    {
        using (var scope = serviceProvider.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            // Ensure the database is created
            await context.Database.EnsureCreatedAsync();

            // Check if planes already exist
            if (!context.Planes.Any())
            {
                // Fetch all plane types from the database
                var planeTypes = await context.PlaneTypes.ToListAsync();

                var planes = new List<Plane>
                {
                    new Plane
                    {
                        Name = "SR-71 Блекбард",
                        Specification = "Максимална скорост: 3530 км/ч, Височина на полет: 25900 м, Дължина: 32.74 м, Размах на крилете: 16.94 м",
                        IsAvailable = true,
                        PlaneType = planeTypes.FirstOrDefault(pt => pt.Name == "Стелт изтребител"),
                        Images = new List<PlaneImage>
                        {
                            new PlaneImage { ImagePath = "/images/planes/featured/s-71.jpeg" },
                            new PlaneImage { ImagePath = "/images/planes/featured/s-71-2.jpeg" },
                            new PlaneImage { ImagePath = "/images/planes/featured/s-71-3.jpeg" }
                        }
                    },
                    new Plane
                    {
                        Name = "F-35 Lightning II",
                        Specification = "Максимална скорост: 1930 км/ч, Височина на полет: 18288 м, Дължина: 15.6 м, Размах на крилете: 10.7 м",
                        IsAvailable = true,
                        PlaneType = planeTypes.FirstOrDefault(pt => pt.Name == "Многоцелеви изтребител"),
                        Images = new List<PlaneImage>
                        {
                            new PlaneImage { ImagePath = "/images/planes/featured/f-35.jpeg" },
                            new PlaneImage { ImagePath = "/images/planes/featured/f-35-2.jpeg" },
                            new PlaneImage { ImagePath = "/images/planes/featured/f-35-3.jpeg" }
                        }
                    },
                    new Plane
                    {
                        Name = "C-5 Galaxy",
                        Specification = "Максимален товар: 122 тона, Максимална скорост: 919 км/ч, Дължина: 75.31 м, Размах на крилете: 67.89 м",
                        IsAvailable = true,
                        PlaneType = planeTypes.FirstOrDefault(pt => pt.Name == "Товарен самолет"),
                        Images = new List<PlaneImage>
                        {
                            new PlaneImage { ImagePath = "/images/planes/featured/c-5.jpeg" },
                            new PlaneImage { ImagePath = "/images/planes/featured/c-5-2.jpeg" },
                            new PlaneImage { ImagePath = "/images/planes/featured/c-5-3.jpeg" }
                        }
                    },
                    new Plane
                    {
                        Name = "U-2 Шпионски самолет",
                        Specification = "Максимална скорост: 805 км/ч, Височина на полет: 21336 м, Дължина: 19.2 м, Размах на крилете: 31.4 м",
                        IsAvailable = true,
                        PlaneType = planeTypes.FirstOrDefault(pt => pt.Name == "Летящ радар"),
                        Images = new List<PlaneImage>
                        {
                            new PlaneImage { ImagePath = "/images/planes/featured/u-2.jpeg" },
                            new PlaneImage { ImagePath = "/images/planes/featured/u-2-2.jpeg" },
                            new PlaneImage { ImagePath = "/images/planes/featured/u-2-3.jpeg" }
                        }
                    },
                    new Plane
                    {
                        Name = "C-130 Hercules",
                        Specification = "Максимална скорост: 1930 км/ч, Височина на полет: 18288 м, Дължина: 15.6 м, Размах на крилете: 10.7 м",
                        IsAvailable = true,
                        PlaneType = planeTypes.FirstOrDefault(pt => pt.Name == "Товарен самолет"),
                        Images = new List<PlaneImage>
                        {
                            new PlaneImage { ImagePath = "/images/planes/featured/c-130.jpeg" },
                            new PlaneImage { ImagePath = "/images/planes/featured/c-130-2.jpeg" },
                            new PlaneImage { ImagePath = "/images/planes/featured/c-130-3.jpeg" }
                        }
                    },
                    new Plane
                    {
                        Name = "F-22 Raptor",
                        Specification = "Максимална скорост: 2410 км/ч, Височина на полет: 19812 м, Дължина: 18.9 м, Размах на крилете: 13.6 м",
                        IsAvailable = true,
                        PlaneType = planeTypes.FirstOrDefault(pt => pt.Name == "Товарен самолет"),
                        Images = new List<PlaneImage>
                        {
                            new PlaneImage { ImagePath = "/images/planes/featured/f-22.jpeg" },
                            new PlaneImage { ImagePath = "/images/planes/featured/f-22-2.jpeg" },
                            new PlaneImage { ImagePath = "/images/planes/featured/f-22-3.jpeg" }
                        }
                    }
                };

                // Add and save the seeded data
                await context.Planes.AddRangeAsync(planes);
                await context.SaveChangesAsync();
            }
        }
    }
}