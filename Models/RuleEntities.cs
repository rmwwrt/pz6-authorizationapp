using System.Data.Entity;
using UI_Design_Practice_3.Services;

namespace UI_Design_Practice_3.Models
{
    public class RuleEntities : DbContext
    {
        public RuleEntities() : base("DefaultConnection")
        {
            Database.SetInitializer(new DatabaseInitializer());
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }

    public class DatabaseInitializer : DropCreateDatabaseIfModelChanges<RuleEntities>
    {
        protected override void Seed(RuleEntities context)
        {
            // Создаем роли
            var adminRole = new Role { RoleName = "Администратор" };
            var clientRole = new Role { RoleName = "Клиент" };
            var managerRole = new Role { RoleName = "Менеджер" };

            context.Roles.Add(adminRole);
            context.Roles.Add(clientRole);
            context.Roles.Add(managerRole);
            context.SaveChanges();

            // Создаем пользователей с хэшированными паролями
            context.Users.Add(new User
            {
                UserLogin = "admin",
                UserPassword = Hash.HashPassword("admin123"),
                RoleId = adminRole.Id
            });

            context.Users.Add(new User
            {
                UserLogin = "client",
                UserPassword = Hash.HashPassword("client123"),
                RoleId = clientRole.Id
            });

            context.Users.Add(new User
            {
                UserLogin = "manager",
                UserPassword = Hash.HashPassword("manager123"),
                RoleId = managerRole.Id
            });

            context.SaveChanges();
            base.Seed(context);
        }
    }
}