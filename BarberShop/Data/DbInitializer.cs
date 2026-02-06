using BarberShop.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BarberShop.Data
{
    public static class DbInitializer
    {
        public static async Task Initialize(IServiceProvider serviceProvider, UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
        {

            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();


            context.Database.EnsureCreated();


            string[] roleNames = { "Admin", "User" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            var adminEmail = "admin@barbershop.pl";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var newAdmin = new AppUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FirstName = "Szef",
                    LastName = "Administrator",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(newAdmin, "Admin123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(newAdmin, "Admin");
                }
            }

            if (!context.Services.Any())
            {
                var services = new Service[]
                {

                    new Service {
                        Name = "Cięcie Odyna (Klasyczne)",
                        Description = "Tradycyjne strzyżenie nożyczkami, zakończone stylizacją pomadą. Godne Wszechojca.",
                        Price = 90.00M,
                        DurationMinutes = 45
                    },
                    new Service {
                        Name = "Topór Berserkera (Buzz Cut)",
                        Description = "Szybkie, brutalne i precyzyjne strzyżenie maszynką na jedną długość.",
                        Price = 50.00M,
                        DurationMinutes = 20
                    },
                    new Service {
                        Name = "Grzywa Lwa (Long Trim)",
                        Description = "Modelowanie dłuższych włosów. Tylko dla cierpliwych wojowników.",
                        Price = 110.00M,
                        DurationMinutes = 60
                    },
                    new Service {
                        Name = "Fade Walkirii",
                        Description = "Perfekcyjne cieniowanie boków (Skin Fade) + strzyżenie góry.",
                        Price = 100.00M,
                        DurationMinutes = 50
                    },
                    new Service {
                        Name = "Odsiwiacie Heimdalla",
                        Description = "Tuszowanie siwizny (Cover). Nikt nie pozna, ile zim przeżyłeś.",
                        Price = 70.00M,
                        DurationMinutes = 30
                    },


                    new Service {
                        Name = "Broda Thora (Trymowanie)",
                        Description = "Nadanie kształtu brodzie maszynką i brzytwą. Piorunujący efekt.",
                        Price = 70.00M,
                        DurationMinutes = 30
                    },
                    new Service {
                        Name = "Gładkość Lokiego (Golenie na mokro)",
                        Description = "Tradycyjne golenie brzytwą z gorącym ręcznikiem. Gładko i podstępnie.",
                        Price = 80.00M,
                        DurationMinutes = 40
                    },
                    new Service {
                        Name = "Wąs Jarla",
                        Description = "Precyzyjna stylizacja wąsów + woskowanie.",
                        Price = 40.00M,
                        DurationMinutes = 15
                    },


                    new Service {
                        Name = "Combo Ragnarok (Włosy + Broda)",
                        Description = "Pełna metamorfoza przed końcem świata. Strzyżenie + Trymowanie Brody + Gorący Ręcznik.",
                        Price = 150.00M,
                        DurationMinutes = 75
                    },
                    new Service {
                        Name = "Valhalla Premium (Full Service)",
                        Description = "Włosy, Broda, Woskowanie uszu/nosa, maseczka, whisky i cygaro (opcjonalnie).",
                        Price = 250.00M,
                        DurationMinutes = 100
                    },


                    new Service {
                        Name = "Rytuał Oczyszczenia (Black Mask)",
                        Description = "Czarna maska oczyszczająca pory.",
                        Price = 40.00M,
                        DurationMinutes = 15
                    },
                    new Service {
                        Name = "Woskowanie Uszu/Nosa",
                        Description = "Szybkie usuwanie niechcianego owłosienia.",
                        Price = 30.00M,
                        DurationMinutes = 10
                    },
                     new Service {
                        Name = "Strzyżenie Juniora (Mały Wiking)",
                        Description = "Dla wojowników poniżej 12 roku życia.",
                        Price = 60.00M,
                        DurationMinutes = 30
                    }
                };

                context.Services.AddRange(services);
                context.SaveChanges(); 
            }
        }
    }
}