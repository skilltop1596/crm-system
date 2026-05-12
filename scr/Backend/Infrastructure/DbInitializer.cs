using Domain.Entities;
using SqlSugar;
using System;
using System.Threading.Tasks;

namespace Infrastructure
{
    public static class DbInitializer
    {
        public static async Task Initialize(ISqlSugarClient db)
        {
            var tableExists = await db.Queryable<User>().AnyAsync();
            if (!tableExists)
            {
                db.CodeFirst.InitTables(
                    typeof(User),
                    typeof(Role),
                    typeof(Permission),
                    typeof(Customer),
                    typeof(Contact),
                    typeof(FollowRecord),
                    typeof(Project),
                    typeof(Module),
                    typeof(Document),
                    typeof(DocumentVersion),
                    typeof(Feedback)
                );
            }

            await EnsureAdminUser(db);
        }

        private static async Task EnsureAdminUser(ISqlSugarClient db)
        {
            var exists = await db.Queryable<User>().AnyAsync(u => u.UserName == "admin");
            if (!exists)
            {
                var adminRole = await EnsureAdminRole(db);

                var adminUser = new User
                {
                    UserName = "admin",
                    RealName = "Administrator",
                    Password = BCrypt.Net.BCrypt.HashPassword("123456"),
                    Email = "admin@example.com",
                    RoleId = adminRole.ID,
                    Status = "Active",
                    Creater = "System",
                    CreateTime = DateTime.Now,
                    IsDelete = false
                };

                await db.Insertable(adminUser).ExecuteCommandAsync();
            }
        }

        private static async Task<Role> EnsureAdminRole(ISqlSugarClient db)
        {
            var role = await db.Queryable<Role>().FirstAsync(r => r.RoleName == "Admin");
            if (role == null)
            {
                role = new Role
                {
                    RoleName = "Admin",
                    RoleCode = "admin",
                    RoleDesc = "系统管理员",
                    Status = "Active",
                    Creater = "System",
                    CreateTime = DateTime.Now,
                    IsDelete = false
                };
                var id = await db.Insertable(role).ExecuteReturnIdentityAsync();
                role.ID = id;
            }
            return role;
        }
    }
}
