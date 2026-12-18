
using Kanshi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Kanshi.Data.Seeders
{
    public static class UsersSeeder
    {
        public static async Task SeedAsync(KanshiDbContext context)
        {
            var passwordHasher = new PasswordHasher<Users>();

            // Comptes de développement
            var usersToSeed = new List<(Users User, string Password)>
            {
                (
                    new Users
                    {
                        Firstname = "Admin",
                        Lastname = "Maila",
                        RegistrationNumber = "123456",
                        Role = "admin",
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    "1234"
                ),

                (
                    new Users
                    {
                        Firstname = "Ouvrier",
                        Lastname = "Maila",
                        RegistrationNumber = "234567",
                        Role = "ouvrier",
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    "1234"
                )
            };

            foreach (var (user, password) in usersToSeed)
            {
                // Ne pas recréer un utilisateur existant
                bool exists = await context.Users.AnyAsync(
                    u => u.RegistrationNumber == user.RegistrationNumber
                );

                if (exists)
                    continue;

                // Hashage du mot de passe
                user.PasswordHash = passwordHasher.HashPassword(
                    user,
                    password
                );

                context.Users.Add(user);

                Console.WriteLine(
                    $"Utilisateur créé : {user.RegistrationNumber}"
                );
            }

            await context.SaveChangesAsync();
        }
    }
}
