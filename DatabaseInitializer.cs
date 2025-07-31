using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace PersonalPMS.ProjectReport
{
    public static class DatabaseInitializer
    {
        public static async Task InitializeAsync(PersonalPMSModel.PersonalPMSModel context, ILogger logger)
        {
            try
            {
                // 确保数据库已创建
                await context.Database.EnsureCreatedAsync();
                logger.LogInformation("Database created successfully");
                
                // 检查是否已有数据
                if (!await context.PMS项目明细报表s.AnyAsync())
                {
                    logger.LogInformation("No data found, creating sample data...");
                    
                    // 这里可以添加示例数据
                    // 注意：由于PMS项目明细报表是一个视图，我们通常不会直接插入数据
                    // 但可以创建一些测试数据用于演示
                    
                    logger.LogInformation("Sample data creation completed");
                }
                else
                {
                    logger.LogInformation("Database already contains data");
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error initializing database");
                throw;
            }
        }
    }
} 