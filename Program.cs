using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Aspose.Cells;
using Z.EntityFramework.Extensions;
using Z.BulkOperations;

// 辅助方法：截断字符串
static string TruncateString(string? input, int maxLength)
{
    if (string.IsNullOrEmpty(input)) return "";
    return input.Length <= maxLength ? input : input.Substring(0, maxLength - 3) + "...";
}

// 测试数据库记录的方法
static async Task TestDatabaseRecords(PersonalPMSModel.PersonalPMSModel context, ILogger logger)
{
    try
    {
        Console.WriteLine("\n=== 测试数据库中的记录 ===");
        
        // 查询最近新增的记录
        var recentRecords = await context.PMS项目明细报表s
            .Where(p => p.项目编码 == "R25303310CA6001" || p.项目编码 == "R25303310CBD00C")
            .Select(p => new 
            { 
                p.项目编码, 
                p.创建时间, 
                p.最后更新时间,
                p.项目名称,
                p.项目状态
            })
            .ToListAsync();

        Console.WriteLine($"找到 {recentRecords.Count} 条记录:");
        
        foreach (var record in recentRecords)
        {
            Console.WriteLine($"\n项目编码: {record.项目编码}");
            Console.WriteLine($"项目名称: {record.项目名称}");
            Console.WriteLine($"项目状态: {record.项目状态}");
            Console.WriteLine($"创建时间: {record.创建时间}");
            Console.WriteLine($"最后更新时间: {record.最后更新时间}");
        }

        // 查询所有记录的创建时间统计
        Console.WriteLine("\n=== 创建时间统计 ===");
        var timeStats = await context.PMS项目明细报表s
            .Where(p => p.创建时间 != null)
            .GroupBy(p => p.创建时间!.Value.Date)
            .Select(g => new { Date = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Date)
            .Take(10)
            .ToListAsync();

        Console.WriteLine("最近10天的创建时间分布:");
        foreach (var stat in timeStats)
        {
            Console.WriteLine($"{stat.Date:yyyy-MM-dd}: {stat.Count} 条记录");
        }

        // 查询空创建时间的记录
        Console.WriteLine("\n=== 空创建时间的记录 ===");
        var nullCreateTimeRecords = await context.PMS项目明细报表s
            .Where(p => p.创建时间 == null)
            .OrderBy(p => p.项目编码)
            .Select(p => new { p.项目编码, p.项目名称, p.最后更新时间 })
            .Take(10)
            .ToListAsync();

        Console.WriteLine($"找到 {nullCreateTimeRecords.Count} 条创建时间为空的记录:");
        foreach (var record in nullCreateTimeRecords)
        {
            Console.WriteLine($"项目编码: {record.项目编码}, 项目名称: {record.项目名称}, 最后更新时间: {record.最后更新时间}");
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "测试数据库时发生错误");
        Console.WriteLine($"错误: {ex.Message}");
    }
}

// 检查特定项目的数据
static async Task CheckSpecificProject(PersonalPMSModel.PersonalPMSModel context, ILogger logger, string projectName)
{
    try
    {
        Console.WriteLine($"\n=== 检查特定项目: {projectName} ===");
        
        // 查询数据库中的项目记录，使用原始SQL避免NULL值问题
        var sql = @"
            SELECT 项目编码, 项目名称, 项目状态, 创建时间, 最后更新时间, 修改时间, 割接上线交维完成时间
            FROM PMS项目明细报表 
            WHERE 项目编码 = @projectCode";
        
        var dbRecord = await context.PMS项目明细报表s
            .FromSqlRaw(sql, new Microsoft.Data.SqlClient.SqlParameter("@projectCode", projectName))
            .Select(p => new
            {
                项目编码 = p.项目编码 ?? "",
                项目名称 = p.项目名称 ?? "",
                项目状态 = p.项目状态 ?? "",
                创建时间 = p.创建时间,
                最后更新时间 = p.最后更新时间,
                修改时间 = p.修改时间,
                割接上线交维完成时间 = p.割接上线交维完成时间
            })
            .OrderBy(p => p.项目编码)
            .FirstOrDefaultAsync();

        if (dbRecord != null)
        {
            Console.WriteLine($"\n数据库中的记录:");
            Console.WriteLine($"项目编码: {dbRecord.项目编码}");
            Console.WriteLine($"项目名称: {dbRecord.项目名称}");
            Console.WriteLine($"割接上线交维完成时间: {dbRecord.割接上线交维完成时间}");
            Console.WriteLine($"最后更新时间: {dbRecord.最后更新时间}");
            Console.WriteLine($"创建时间: {dbRecord.创建时间}");
            Console.WriteLine($"修改时间: {dbRecord.修改时间}");
        }
        else
        {
            Console.WriteLine($"未找到项目: {projectName}");
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, $"检查项目 {projectName} 时发生错误");
        Console.WriteLine($"错误: {ex.Message}");
    }
}

// 创建主机构建器
var builder = Host.CreateApplicationBuilder(args);

// 配置服务
builder.Services.AddLogging();
builder.Services.AddDbContext<PersonalPMSModel.PersonalPMSModel>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<PersonalPMS.ProjectReport.Services.ProjectReportService>();
builder.Services.AddScoped<PersonalPMS.ProjectReport.Services.ExcelReaderService>();
builder.Services.AddScoped<PersonalPMS.ProjectReport.Services.ExcelImportService>();

// 构建主机
using var host = builder.Build();

// 获取服务
var logger = host.Services.GetRequiredService<ILogger<Program>>();
var pmsModel = host.Services.GetRequiredService<PersonalPMSModel.PersonalPMSModel>();
var excelReaderService = host.Services.GetRequiredService<PersonalPMS.ProjectReport.Services.ExcelReaderService>();
var excelImportService = host.Services.GetRequiredService<PersonalPMS.ProjectReport.Services.ExcelImportService>();

logger.LogInformation("PersonalPMS Project Report Application Starting...");

try
{
    Console.WriteLine("PersonalPMS Project Report Application is running!");
    
    // 设置Aspose.Cells许可证
    string licensePath = @"D:\AsposeLicense\Aspose.Total.lic";
    excelReaderService.SetAsposeLicense(licensePath);
    
    // 在主函数开始处设置EF Extensions许可证
    Z.EntityFramework.Extensions.LicenseManager.AddLicense("134;100-DOWNLOADDEVTOOLS.COM", "1519351-28861E0-148651C-25E14B3-9428");
    Z.BulkOperations.LicenseManager.AddLicense("235;150-DOWNLOADDEVTOOLS.COM", "F389F13-315DA24-B45DE01-EF2B4BE-632B");
    
    // 在 Main 方法最前面添加
    Z.EntityFramework.Extensions.LicenseManager.AddLicense(
        "134;100-DOWNLOADDEVTOOLS.COM", "1519351-28861E0-148651C-25E14B3-9428"
    );
    Z.BulkOperations.LicenseManager.AddLicense(
        "235;150-DOWNLOADDEVTOOLS.COM", "F389F13-315DA24-B45DE01-EF2B4BE-632B"
    );
    
    // 读取Excel文件
    string excelFilePath = @"C:\Users\p\Downloads\项目明细查询-加工完成时间-2026-01-06-03-141767661891311\项目明细查询-加工完成时间-2026-01-06-03-141767661891311.xlsx";
    var excelData = excelReaderService.ReadExcelFile(excelFilePath);
    
    Console.WriteLine($"\n=== Excel文件信息 ===");
    Console.WriteLine($"文件路径: {excelFilePath}");
    Console.WriteLine($"总行数: {excelData.RowCount}");
    Console.WriteLine($"总列数: {excelData.ColumnCount}");
    Console.WriteLine($"数据类型: 项目明细报表");
    
    // 显示前几行数据预览
    Console.WriteLine($"\n=== Excel文件前5行预览 ===");
    for (int i = 0; i < Math.Min(5, excelData.RowCount); i++)
    {
        var row = excelData.Rows[i];
        Console.WriteLine($"\n--- 第{i + 1}行 ---");
        
        // 显示所有列的数据
        for (int j = 0; j < excelData.ColumnCount; j++)
        {
            var cellValue = row[j]?.ToString() ?? "";
            if (!string.IsNullOrEmpty(cellValue))
            {
                Console.WriteLine($"列{j + 1}: {TruncateString(cellValue, 50)}");
            }
        }
    }
    
    // 开始导入数据库
    Console.WriteLine($"\n=== 开始导入数据到数据库 ===");
    Console.WriteLine("正在连接数据库并导入数据...");
    
    var importResult = await excelImportService.ImportExcelToDatabase(excelData);
    
    // 显示导入结果
    Console.WriteLine($"\n=== 导入结果 ===");
    Console.WriteLine($"总处理行数: {importResult.TotalRows}");
    Console.WriteLine($"新增记录数: {importResult.InsertedRows}");
    Console.WriteLine($"更新记录数: {importResult.UpdatedRows}");
    Console.WriteLine($"修改记录数: {importResult.ModifiedRows}");
    Console.WriteLine($"跳过行数: {importResult.SkippedRows}");
    
    if (importResult.HasError)
    {
        Console.WriteLine($"导入过程中发生错误: {importResult.ErrorMessage}");
    }
    else
    {
        Console.WriteLine("数据导入完成！");
    }
    
    // 测试数据库记录
    await TestDatabaseRecords(pmsModel, logger);
    
    // 检查特定项目
    await CheckSpecificProject(pmsModel, logger, "C24303333CA1001");
    
    // 检查项目 C24303323CA1001
    await CheckSpecificProject(pmsModel, logger, "C24303323CA1001");
    
    Console.WriteLine("\nPress any key to exit...");
    Console.ReadKey();
}
catch (Exception ex)
{
    logger.LogError(ex, "An error occurred while running the application");
    Console.WriteLine($"发生错误: {ex.Message}");
}

logger.LogInformation("Application completed successfully."); 