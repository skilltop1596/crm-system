using Application.Services;
using Domain.Repositories;
using Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SqlSugar;
using System.IO;

namespace Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton<ISqlSugarClient>(s =>
            {
                var connectionString = configuration.GetConnectionString("DefaultConnection") ?? "";
                DbType dbType = DbType.Sqlite;
                
                if (connectionString.StartsWith("Data Source=", StringComparison.OrdinalIgnoreCase))
                {
                    var dbPath = connectionString.Substring("Data Source=".Length);
                    if (!Path.IsPathRooted(dbPath))
                    {
                        var appRoot = Path.GetDirectoryName(AppContext.BaseDirectory) ?? Directory.GetCurrentDirectory();
                        dbPath = Path.GetFullPath(Path.Combine(appRoot, dbPath));
                    }

                    var dbDir = Path.GetDirectoryName(dbPath);
                    if (!string.IsNullOrEmpty(dbDir) && !Directory.Exists(dbDir))
                    {
                        Directory.CreateDirectory(dbDir);
                    }

                    connectionString = $"Data Source={dbPath}";
                    dbType = DbType.Sqlite;
                }
                else if (connectionString.ToLower().Contains("server=") ||
                         connectionString.ToLower().Contains("data source="))
                {
                    dbType = DbType.SqlServer;
                }

                var db = new SqlSugarClient(new ConnectionConfig
                {
                    ConnectionString = connectionString,
                    DbType = dbType,
                    IsAutoCloseConnection = true,
                    MoreSettings = new ConnMoreSettings
                    {
                        IsAutoToUpper = false
                    },
                    InitKeyType = InitKeyType.Attribute
                });

                db.Aop.OnLogExecuting = (sql, pars) =>
                {
                    Console.WriteLine($"SQL: {sql}");
                };

                db.Aop.OnError = (exp) =>
                {
                    Console.WriteLine($"SQL Error: {exp.Message}");
                };

                return db;
            });

            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<ICustomerService, CustomerService>();

            services.AddScoped<IContactRepository, ContactRepository>();
            services.AddScoped<IContactService, ContactService>();

            services.AddScoped<IFollowRecordRepository, FollowRecordRepository>();
            services.AddScoped<IFollowRecordService, FollowRecordService>();

            services.AddScoped<IFeedbackRepository, FeedbackRepository>();
            services.AddScoped<IFeedbackService, FeedbackService>();

            services.AddScoped<IProjectRepository, ProjectRepository>();
            services.AddScoped<IProjectService, ProjectService>();

            services.AddScoped<IModuleRepository, ModuleRepository>();
            services.AddScoped<IModuleService, ModuleService>();

            services.AddScoped<IDocumentRepository, DocumentRepository>();
            services.AddScoped<IDocumentService, DocumentService>();

            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IUserService, UserService>();

            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddScoped<IRoleService, RoleService>();

            services.AddScoped<IPermissionRepository, PermissionRepository>();
            services.AddScoped<IPermissionService, PermissionService>();

            return services;
        }
    }
}
