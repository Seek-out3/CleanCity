using CleanCity.Data;

public static class DbInitializer
{
    public static void Seed(ApplicationDbContext context)
    {
        // 1. Seed Roles
        if (!context.Roles.Any())
        {
            context.Roles.AddRange(
                new Role { RoleName = "Admin", Description = "System administrator" },
                new Role { RoleName = "Collectors", Description = "In charge of executing tasks" },
                new Role { RoleName = "Citizens", Description = "Regular user" }
            );
            context.SaveChanges();
        }

        // 2. Seed Admin User
        if (!context.Users.Any(u => u.Email == "admin@gmail.com"))
        {
            var adminRole = context.Roles.First(r => r.RoleName == "Admin");

            var admin = new User
            {
                FullName = "Admin",
                Email = "admin@gmail.com",
                Password = "admin123",
                Role = "Admin"
            };

            context.Users.Add(admin);
            context.SaveChanges(); // generates UserId

            // 3. Assign Role to User
            context.UserRoles.Add(new UserRole
            {
                UserId = admin.UserId,
                RoleId = adminRole.RoleId
            });

            context.SaveChanges();
        }
    }
}
