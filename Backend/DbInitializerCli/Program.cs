using Microsoft.Data.SqlClient;
using System;
using System.IO;

namespace DbInitializerCli
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== 数据库初始化工具 ===\n");

            string connectionString = "Server=localhost;Database=business_management_platform;User Id=sa;Password=123456;TrustServerCertificate=True;";

            Console.WriteLine("正在连接到 SQL Server...");
            Console.WriteLine($"数据库: business_management_platform\n");

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                Console.WriteLine("✓ 连接成功!\n");

                string sqlFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "..", "create_tables.sql");
                sqlFile = Path.GetFullPath(sqlFile);

                if (!File.Exists(sqlFile))
                {
                    sqlFile = @"d:\CRM\create_tables.sql";
                }

                if (!File.Exists(sqlFile))
                {
                    Console.WriteLine($"错误: 找不到 SQL 文件!");
                    Console.WriteLine($"搜索路径: {sqlFile}");
                    return;
                }

                Console.WriteLine($"找到 SQL 文件: {sqlFile}\n");

                string sqlContent = File.ReadAllText(sqlFile);
                var commands = sqlContent.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);

                int successCount = 0;
                int failCount = 0;

                Console.WriteLine("开始创建表...\n");

                foreach (var commandText in commands)
                {
                    var trimmed = commandText.Trim();
                    if (string.IsNullOrWhiteSpace(trimmed) || trimmed.StartsWith("--") || trimmed.StartsWith("USE"))
                    {
                        continue;
                    }

                    try
                    {
                        using (var cmd = new SqlCommand(trimmed, connection))
                        {
                            cmd.CommandTimeout = 60;
                            cmd.ExecuteNonQuery();
                            successCount++;

                            var match = System.Text.RegularExpressions.Regex.Match(trimmed, @"CREATE TABLE (\w+)", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                            if (match.Success)
                            {
                                Console.WriteLine($"  ✓ 创建表: {match.Groups[1].Value}");
                            }
                            else if (trimmed.StartsWith("INSERT", StringComparison.OrdinalIgnoreCase))
                            {
                                Console.WriteLine($"  ✓ 插入数据");
                            }
                            else if (trimmed.StartsWith("ALTER", StringComparison.OrdinalIgnoreCase))
                            {
                                Console.WriteLine($"  ✓ 修改表结构");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        failCount++;
                        var msg = ex.Message.Length > 100 ? ex.Message.Substring(0, 100) + "..." : ex.Message;
                        Console.WriteLine($"  ✗ 执行失败: {msg}");
                    }
                }

                Console.WriteLine($"\n=== 完成 ===");
                Console.WriteLine($"成功: {successCount} 条");
                Console.WriteLine($"失败: {failCount} 条");

                if (failCount == 0)
                {
                    Console.WriteLine("\n✓ 所有表创建成功!");
                }
                else
                {
                    Console.WriteLine($"\n! 有 {failCount} 条语句执行失败，请检查错误信息");
                }
            }
        }
    }
}
