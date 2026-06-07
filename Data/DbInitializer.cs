using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NezabudkaDreams.Data;
using NezabudkaDreams.Models;

namespace NezabudkaDreams.Data
{
    public static class DbInitializer
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            // Применяем миграции
            await context.Database.MigrateAsync();

            // Создаём роли
            string[] roles = { "Admin", "User" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // Создаём администратора
            string adminEmail = "admin@flowers.ru";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "Главный администратор",
                    Address = "Центральный офис",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(admin, "Admin123!");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(admin, "Admin");
            }

            // Заполняем категории
            if (!context.Categories.Any())
            {
                context.Categories.AddRange(
                    new Category { Name = "Букеты" },
                    new Category { Name = "Цветы в коробке" },
                    new Category { Name = "Монобукеты" },
                    new Category { Name = "Комнатные растения" }
                );
                await context.SaveChangesAsync();
            }

            // Заполняем товары
            if (!context.Products.Any())
            {
                var catBouquets = context.Categories.First(c => c.Name == "Букеты");
                context.Products.AddRange(
                    new Product { Name = "Букет 'Нежность'", Description = "Розовые розы и альстромерии", Price = 2500, CategoryId = catBouquets.Id, ImageUrl = "/images/default.jpg" },
                    new Product { Name = "Букет 'Солнечный'", Description = "Жёлтые тюльпаны и мимоза", Price = 1800, CategoryId = catBouquets.Id, ImageUrl = "/images/default.jpg" },
                    new Product { Name = "Букет 'Весенний'", Description = "Тюльпаны, нарциссы и ирисы", Price = 2200, CategoryId = catBouquets.Id, ImageUrl = "/images/default.jpg" },
                    new Product { Name = "Букет 'Классика'", Description = "Красные розы и гипсофилы", Price = 3200, CategoryId = catBouquets.Id, ImageUrl = "/images/default.jpg" },
                    new Product { Name = "Букет 'Пион'", Description = "Пионы и эвкалипт", Price = 2800, CategoryId = catBouquets.Id, ImageUrl = "/images/default.jpg" }
                );
                await context.SaveChangesAsync();
            }

            // Генерация тестовых заказов
            if (!context.Orders.Any())
            {
                var random = new Random();
                var products = context.Products.ToList();

                if (products.Any())
                {
                    // Создаём тестового пользователя
                    var testUser = await userManager.FindByEmailAsync("user@flowers.ru");
                    if (testUser == null)
                    {
                        testUser = new ApplicationUser
                        {
                            UserName = "user@flowers.ru",
                            Email = "user@flowers.ru",
                            FullName = "Тестовый Пользователь",
                            Address = "г. Москва, ул. Тестовая, д. 1",
                            EmailConfirmed = true
                        };
                        await userManager.CreateAsync(testUser, "User123!");
                        await userManager.AddToRoleAsync(testUser, "User");
                    }

                    var addresses = new[]
                    {
                "г. Москва, ул. Цветочная, д. 5, кв. 12",
                "г. Москва, ул. Садовая, д. 10, кв. 45",
                "г. Москва, ул. Парковая, д. 3, кв. 8",
                "г. Москва, ул. Весенняя, д. 15, кв. 22"
            };

                    // Создаём заказы за последние 12 месяцев
                    for (int monthOffset = 0; monthOffset < 12; monthOffset++)
                    {
                        int ordersInMonth = random.Next(2, 5);

                        for (int i = 0; i < ordersInMonth; i++)
                        {
                            var orderDate = DateTime.Now.AddMonths(-monthOffset).AddDays(random.Next(1, 28));

                            var orderProducts = products.OrderBy(p => random.Next()).Take(random.Next(1, 4)).ToList();

                            var order = new Order
                            {
                                OrderDate = orderDate,
                                Status = "Доставлен",
                                DeliveryAddress = addresses[random.Next(addresses.Length)],
                                TotalAmount = 0,
                                UserId = testUser.Id,
                                CustomerName = testUser.FullName,
                                OrderItems = new List<OrderItem>()
                            };

                            foreach (var product in orderProducts)
                            {
                                var quantity = random.Next(1, 4);
                                order.OrderItems.Add(new OrderItem
                                {
                                    ProductId = product.Id,
                                    Quantity = quantity,
                                    UnitPrice = product.Price
                                });
                                order.TotalAmount += product.Price * quantity;
                            }

                            context.Orders.Add(order);
                        }
                    }

                    await context.SaveChangesAsync();
                }
            }
        }
    }
}