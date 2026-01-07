using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Globalization;
using System.Reflection;
using Z.BulkOperations;

namespace PersonalPMS.ProjectReport.Services
{
    public class ExcelImportService
    {
        private readonly PersonalPMSModel.PersonalPMSModel _context;
        private readonly ILogger<ExcelImportService> _logger;

        public ExcelImportService(PersonalPMSModel.PersonalPMSModel context, ILogger<ExcelImportService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ImportResult> ImportExcelToDatabase(ExcelData excelData)
        {
            var result = new ImportResult();
            try
            {
                _logger.LogInformation("开始导入Excel数据到数据库...");
                if (excelData.RowCount < 3) return result;

                // 1. 读取第二行作为标题
                var headerRow = excelData.Rows[1];
                var columnMap = BuildColumnMap(headerRow);

                // 2. 构建列名到类型的映射
                var columnTypeMap = BuildColumnTypeMap(columnMap);

                // 3. 转换Excel数据为实体对象
                var entities = new List<PersonalPMSModel.PMS项目明细报表>();
                
                for (int rowIndex = 2; rowIndex < excelData.RowCount; rowIndex++)
                {
                    var row = excelData.Rows[rowIndex];
                    var projectCode = row[0]?.ToString()?.Trim();
                    if (string.IsNullOrEmpty(projectCode)) 
                    { 
                        result.SkippedRows++; 
                        continue; 
                    }

                    var entity = ConvertRowToEntity(row, columnMap, columnTypeMap, rowIndex);
                    if (entity != null)
                    {
                        entities.Add(entity);
                    }
                }

                // 4. 获取Excel中实际存在的字段列表（用于比较）
                var excelFields = new HashSet<string>(columnMap.Values, StringComparer.OrdinalIgnoreCase);
                
                // 5. 使用EF Extensions进行批量操作
                if (entities.Any())
                {
                    await PerformBulkUpsert(entities, excelFields, result);
                }

                result.TotalRows = excelData.RowCount - 2;
                _logger.LogInformation($"导入完成: 总行数={result.TotalRows}, 新增={result.InsertedRows}, 更新={result.UpdatedRows}, 跳过={result.SkippedRows}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "导入Excel数据时发生错误");
                result.HasError = true;
                result.ErrorMessage = ex.Message;
            }
            return result;
        }

        // Excel列名到数据库字段名的完整映射字典
        private static readonly Dictionary<string, string> ExcelToDbColumnMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            // 带横线的字段映射
            { "工程管理经理-主", "工程管理经理主" },
            { "[工程管理经理-主]", "工程管理经理主" },
            { "工程管理经理-主所属二级组织", "工程管理经理主所属二级组织" },
            { "[工程管理经理-主所属二级组织]", "工程管理经理主所属二级组织" },
            { "工程管理经理-主所属组织", "工程管理经理主所属组织" },
            { "[工程管理经理-主所属组织]", "工程管理经理主所属组织" },
            { "工程管理经理-辅", "工程管理经理辅" },
            { "[工程管理经理-辅]", "工程管理经理辅" },
            { "工程实施经理-主", "工程实施经理主" },
            { "[工程实施经理-主]", "工程实施经理主" },
            { "工程实施经理主所属组织", "工程实施经理主所属组织" },
            { "[工程实施经理主所属组织]", "工程实施经理主所属组织" },
            { "工程实施经理-辅", "工程实施经理辅" },
            { "[工程实施经理-辅]", "工程实施经理辅" },
            
            // 带斜线的字段映射
            { "项目取消/终止/失效时间", "项目取消终止失效时间" },
            { "项目取消/终止/失效原因", "项目取消终止失效原因" },
            
            // 带括号的字段映射
            { "是否研发相关（PMS）", "是否研发相关PMS" },
            { "是否研发相关(PMS)", "是否研发相关PMS" },
            { "是否研发相关（RMS）", "是否研发相关RMS" },
            { "是否研发相关(RMS)", "是否研发相关RMS" },
            
            // 项目阶段映射
            { "项目阶段", "项目阶段新" },
            
            // 带"（填报）"的字段映射
            { "需求评审完成（填报）时间", "需求评审完成填报时间" },
            { "需求评审完成(填报)时间", "需求评审完成填报时间" },
            { "建设方案评审完成（填报）时间", "建设方案评审完成填报时间" },
            { "建设方案评审完成(填报)时间", "建设方案评审完成填报时间" },
            { "立项可研委托完成（填报）时间", "立项可研委托完成填报时间" },
            { "立项可研委托完成(填报)时间", "立项可研委托完成填报时间" },
            { "立项可研编制完成（填报）时间", "立项可研编制完成填报时间" },
            { "立项可研编制完成(填报)时间", "立项可研编制完成填报时间" },
            { "立项可研会审完成（填报）时间", "立项可研会审完成填报时间" },
            { "立项可研会审完成(填报)时间", "立项可研会审完成填报时间" },
            { "上会决策完成（填报）时间", "上会决策完成填报时间" },
            { "上会决策完成(填报)时间", "上会决策完成填报时间" },
            { "第一次立项决策完成（填报）时间", "第一次立项决策完成填报时间" },
            { "第一次立项决策完成(填报)时间", "第一次立项决策完成填报时间" },
            { "立项决策完成（填报）时间", "立项决策完成填报时间" },
            { "立项决策完成(填报)时间", "立项决策完成填报时间" },
            { "项目可研委托完成（填报）时间", "项目可研委托完成填报时间" },
            { "项目可研委托完成(填报)时间", "项目可研委托完成填报时间" },
            { "项目可研编制完成（填报）时间", "项目可研编制完成填报时间" },
            { "项目可研编制完成(填报)时间", "项目可研编制完成填报时间" },
            { "项目可研会审完成（填报）时间", "项目可研会审完成填报时间" },
            { "项目可研会审完成(填报)时间", "项目可研会审完成填报时间" },
            { "质监申报开始（填报）时间", "质监申报开始填报时间" },
            { "质监申报开始(填报)时间", "质监申报开始填报时间" },
            { "质监申报完成（填报）时间", "质监申报完成填报时间" },
            { "质监申报完成(填报)时间", "质监申报完成填报时间" },
            { "开工报告完成（填报）时间", "开工报告完成填报时间" },
            { "开工报告完成(填报)时间", "开工报告完成填报时间" },
            { "完工报告完成（填报）时间", "完工报告完成填报时间" },
            { "完工报告完成(填报)时间", "完工报告完成填报时间" },
            { "割接上线交维（填报）时间", "割接上线交维填报时间" },
            { "割接上线交维(填报)时间", "割接上线交维填报时间" },
            { "试运行完成（填报）时间", "试运行完成填报时间" },
            { "试运行完成(填报)时间", "试运行完成填报时间" },
            { "竣工备案申请（填报）时间", "竣工备案完成填报时间" },
            { "竣工备案申请(填报)时间", "竣工备案完成填报时间" },
            
            // 带括号的金额字段映射
            { "立项变更批复金额(只统计变更)", "立项变更批复金额只统计变更" },
            { "立项变更批复金额（只统计变更）", "立项变更批复金额只统计变更" },
            { "设计批复造价-设计费", "设计批复造价设计费" },
            { "设计批复造价-施工费", "设计批复造价施工费" },
            { "设计批复造价-监理费", "设计批复造价监理费" },
            { "设计批复造价-安全生产费", "设计批复造价安全生产费" },
            { "设计批复造价-设备费", "设计批复造价设备费" },
            { "设计批复造价-其他费", "设计批复造价其他费" },
            { "设计批复造价-甲供材料费", "设计批复造价甲供材料费" },
            { "设计批复造价-可研费", "设计批复造价可研费" },
            { "设计批复造价-总金额", "设计批复造价总金额" },
            { "设计变更批复总金额(只统计变更)", "设计变更批复总金额只统计变更" },
            { "设计变更批复总金额（只统计变更）", "设计变更批复总金额只统计变更" },
            { "现场签证申请总金额（仅统计审批完成）", "现场签证申请总金额仅统计审批完成" },
            { "现场签证申请总金额(仅统计审批完成)", "现场签证申请总金额仅统计审批完成" },
            { "现场签证报告总金额（仅统计审批完成）", "现场签证报告总金额仅统计审批完成" },
            { "现场签证报告总金额(仅统计审批完成)", "现场签证报告总金额仅统计审批完成" },
            { "设计费订单金额(PMS)", "设计费订单金额PMS" },
            { "设计费订单金额（PMS）", "设计费订单金额PMS" },
            { "施工费订单金额(PMS)", "施工费订单金额PMS" },
            { "施工费订单金额（PMS）", "施工费订单金额PMS" },
            { "监理费订单金额(PMS)", "监理费订单金额PMS" },
            { "监理费订单金额（PMS）", "监理费订单金额PMS" },
            { "当年资本开支计划（一季度）", "当年资本开支计划一季度" },
            { "当年资本开支计划(一季度)", "当年资本开支计划一季度" },
            { "当年资本开支计划（二季度）", "当年资本开支计划二季度" },
            { "当年资本开支计划(二季度)", "当年资本开支计划二季度" },
            { "当年资本开支计划（三季度）", "当年资本开支计划三季度" },
            { "当年资本开支计划(三季度)", "当年资本开支计划三季度" },
            { "当年资本开支计划（四季度）", "当年资本开支计划四季度" },
            { "当年资本开支计划(四季度)", "当年资本开支计划四季度" },
            
            // 带括号的进度计划字段映射
            { "总体进度计划-立项批复计划完成时间", "总体进度计划立项批复计划完成时间" },
            { "总体进度计划-项目采购计划完成时间", "总体进度计划项目采购计划完成时间" },
            { "总体进度计划-设计批复计划完成时间", "总体进度计划设计批复计划完成时间" },
            { "总体进度计划-开工计划完成时间", "总体进度计划开工计划完成时间" },
            { "总体进度计划-割接上线计划完成时间", "总体进度计划割接上线计划完成时间" },
            { "总体进度计划-竣工验收计划完成时间", "总体进度计划竣工验收计划完成时间" },
            { "总体进度计划-项目关闭计划完成时间", "总体进度计划项目关闭计划完成时间" },
            
            // 带括号的其他字段映射
            { "设计批复完成时间（最后一次）", "设计批复完成时间最后一次" },
            { "设计批复完成时间(最后一次)", "设计批复完成时间最后一次" },
            { "监理规划（细则）审批完成时间", "监理规划细则审批完成时间" },
            { "监理规划(细则)审批完成时间", "监理规划细则审批完成时间" },
            { "监理规划（总结）审批完成时间", "监理规划总结审批完成时间" },
            { "监理规划(总结)审批完成时间", "监理规划总结审批完成时间" },
            { "开工率(项目下的任务开工率)", "开工率项目下的任务开工率" },
            { "开工率（项目下的任务开工率）", "开工率项目下的任务开工率" },
            { "完工率(项目下的任务完工率)", "完工率项目下的任务完工率" },
            { "完工率（项目下的任务完工率）", "完工率项目下的任务完工率" },
            { "割接完成率(项目下的任务割接完成率)", "割接完成率项目下的任务割接完成率" },
            { "割接完成率（项目下的任务割接完成率）", "割接完成率项目下的任务割接完成率" }
        };

        // 标准化Excel列名，将Excel列名映射到数据库字段名
        private string NormalizeColumnName(string excelColumnName)
        {
            if (string.IsNullOrEmpty(excelColumnName))
                return excelColumnName;
            
            var originalName = excelColumnName.Trim();
            
            // 1. 首先检查完整匹配（包括方括号）
            if (ExcelToDbColumnMap.TryGetValue(originalName, out var mappedName))
            {
                if (mappedName != originalName)
                {
                    _logger.LogInformation($"列名映射: '{originalName}' -> '{mappedName}'");
                }
                return mappedName;
            }
            
            // 2. 移除方括号后再次检查
            var withoutBrackets = originalName.TrimStart('[').TrimEnd(']');
            if (withoutBrackets != originalName && ExcelToDbColumnMap.TryGetValue(withoutBrackets, out mappedName))
            {
                if (mappedName != originalName)
                {
                    _logger.LogInformation($"列名映射: '{originalName}' -> '{mappedName}'");
                }
                return mappedName;
            }
            
            // 3. 通用规则处理
            var normalized = withoutBrackets;
            
            // 移除横线（将"-主"转换为"主"，"-辅"转换为"辅"）
            normalized = normalized.Replace("-主", "主");
            normalized = normalized.Replace("-辅", "辅");
            
            // 移除斜线（将"/"转换为空）
            normalized = normalized.Replace("/", "");
            
            // 移除全角括号中的内容（中文括号）
            normalized = System.Text.RegularExpressions.Regex.Replace(normalized, @"（[^）]*）", "");
            // 移除半角括号中的内容（英文括号）
            normalized = System.Text.RegularExpressions.Regex.Replace(normalized, @"\([^)]*\)", "");
            
            // 移除横线（在移除括号后）
            normalized = normalized.Replace("-", "");
            
            // 如果标准化后的名称与原始名称不同，记录日志
            if (normalized != originalName && normalized != withoutBrackets)
            {
                _logger.LogInformation($"列名标准化: '{originalName}' -> '{normalized}'");
            }
            
            return normalized;
        }

        // 构建列名映射（Excel列索引 -> 标准化后的列名）
        private Dictionary<int, string> BuildColumnMap(object[] headerRow)
        {
            var map = new Dictionary<int, string>();
            for (int i = 0; i < headerRow.Length; i++)
            {
                var colName = headerRow[i]?.ToString()?.Trim();
                if (!string.IsNullOrEmpty(colName))
                {
                    // 标准化列名
                    var normalizedName = NormalizeColumnName(colName);
                    map[i] = normalizedName;
                    
                    // 如果列名被标准化了，记录日志
                    if (normalizedName != colName)
                    {
                        _logger.LogInformation($"列名映射: '{colName}' -> '{normalizedName}'");
                    }
                }
            }
            return map;
        }

        // 构建列名到类型的映射
        private Dictionary<string, Type> BuildColumnTypeMap(Dictionary<int, string> columnMap)
        {
            var typeMap = new Dictionary<string, Type>();
            var props = typeof(PersonalPMSModel.PMS项目明细报表).GetProperties();
            foreach (var kv in columnMap)
            {
                var colName = kv.Value; // 这里已经是标准化后的列名
                var prop = props.FirstOrDefault(p => p.Name == colName);
                if (prop != null)
                {
                    typeMap[colName] = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
                }
                else
                {
                    _logger.LogWarning($"未找到对应的属性: '{colName}'");
                }
            }
            return typeMap;
        }

        // 将Excel行转换为实体对象
        private PersonalPMSModel.PMS项目明细报表? ConvertRowToEntity(object[] row, Dictionary<int, string> columnMap, Dictionary<string, Type> columnTypeMap, int rowIndex)
        {
            try
            {
                var entity = new PersonalPMSModel.PMS项目明细报表();
                bool hasValidData = false;

                foreach (var kv in columnMap)
                {
                    int colIndex = kv.Key;
                    string colName = kv.Value;
                    if (colIndex >= row.Length) continue;

                    var cellValue = row[colIndex]?.ToString();
                    var convertedValue = ConvertToPropertyType(cellValue, columnTypeMap.GetValueOrDefault(colName), colName, rowIndex);
                    
                    if (convertedValue != null)
                    {
                        var property = typeof(PersonalPMSModel.PMS项目明细报表).GetProperty(colName);
                        if (property != null && property.CanWrite)
                        {
                            property.SetValue(entity, convertedValue);
                            hasValidData = true;
                        }
                    }
                }

                return hasValidData ? entity : null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"转换第{rowIndex + 1}行数据时发生错误: {ex.Message}");
                return null;
            }
        }

        // 类型转换辅助方法
        private object? ConvertToPropertyType(string? value, Type? targetType, string columnName, int rowIndex)
        {
            if (targetType == null) return value;
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }
            try
            {
                var underlyingType = Nullable.GetUnderlyingType(targetType) ?? targetType;
                if (underlyingType == typeof(string)) return value;
                if (underlyingType == typeof(int)) return int.Parse(value);
                if (underlyingType == typeof(long)) return long.Parse(value);
                if (underlyingType == typeof(decimal)) return decimal.Parse(value);
                if (underlyingType == typeof(double)) return double.Parse(value);
                if (underlyingType == typeof(float)) return float.Parse(value);
                if (underlyingType == typeof(DateTime)) return DateTime.Parse(value);
                if (underlyingType == typeof(bool))
                {
                    if (value == "1" || value.Equals("true", StringComparison.OrdinalIgnoreCase)) return true;
                    if (value == "0" || value.Equals("false", StringComparison.OrdinalIgnoreCase)) return false;
                    return bool.Parse(value);
                }
                return Convert.ChangeType(value, underlyingType);
            }
            catch (Exception ex)
            {
                _logger.LogWarning($"第{rowIndex + 1}行，列[{columnName}]，值[{value}] 转换为类型[{targetType}]失败: {ex.Message}");
                return null;
            }
        }

        // 执行批量Upsert操作
        private async Task PerformBulkUpsert(List<PersonalPMSModel.PMS项目明细报表> entities, HashSet<string> excelFields, ImportResult result)
        {
            try
            {
                result.TotalRows = entities.Count;
                
                // 使用ZZZ EF Extensions的BulkMerge功能
                // 配合UpdateMatchedAndConditionExpression来实现条件更新
                _logger.LogInformation($"开始使用BulkMerge处理 {entities.Count} 条记录");
                
                // 先查询现有的项目编码，用于区分新增和更新
                var existingProjectCodes = new HashSet<string>();
                try
                {
                    existingProjectCodes = (await _context.PMS项目明细报表s
                        .Where(p => entities.Select(e => e.项目编码).Contains(p.项目编码))
                        .Select(p => p.项目编码)
                        .ToListAsync())
                        .ToHashSet();
                    _logger.LogInformation($"成功查询到 {existingProjectCodes.Count} 个现有项目编码");
                }
                catch (Exception ex)
                {
                    _logger.LogWarning($"查询现有项目编码时发生错误: {ex.Message}，将使用简化逻辑");
                }

                // 查询现有记录的详细信息，用于内容比较
                // 只查询Excel中存在的字段，以及审计字段（创建时间、修改时间、最后更新时间）
                var existingRecords = new Dictionary<string, PersonalPMSModel.PMS项目明细报表>();
                try
                {
                    // 使用EF Core查询，避免SQL列名问题
                    // 分批处理以避免SQL Server参数限制（最多2100个参数）
                    var projectCodes = entities.Select(e => e.项目编码).ToList();
                    const int batchSize = 2000; // 每批最多2000个参数，留100个余量
                    var allExistingEntities = new List<PersonalPMSModel.PMS项目明细报表>();
                    
                    for (int i = 0; i < projectCodes.Count; i += batchSize)
                    {
                        var batch = projectCodes.Skip(i).Take(batchSize).ToList();
                        
                        // 使用EF Core查询完整实体（包含所有字段）
                        var batchEntities = await _context.PMS项目明细报表s
                            .Where(p => batch.Contains(p.项目编码))
                            .ToListAsync();
                        
                        allExistingEntities.AddRange(batchEntities);
                    }
                    
                    existingRecords = allExistingEntities.ToDictionary(p => p.项目编码);
                    _logger.LogInformation($"成功查询到 {existingRecords.Count} 个现有记录的详细信息（分{(projectCodes.Count + batchSize - 1) / batchSize}批处理）");
                }
                catch (Exception ex)
                {
                    _logger.LogWarning($"查询现有记录详细信息时发生错误: {ex.Message}，将使用简化逻辑");
                }

                // 为记录设置时间戳，并统计修改记录数
                // 对于现有记录，将Excel中不存在的字段从数据库现有记录中复制，以保持这些字段的值
                int modifiedCount = 0;
                var allProperties = typeof(PersonalPMSModel.PMS项目明细报表).GetProperties();
                var auditFields = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                {
                    "创建时间",
                    "修改时间",
                    "最后更新时间",
                    "项目编码",
                    "序号"
                };
                
                foreach (var entity in entities)
                {
                    if (existingProjectCodes.Contains(entity.项目编码))
                    {
                        // 现有记录：设置最后更新时间
                        entity.最后更新时间 = DateTime.Now;
                        
                        // 检查内容是否有变化（只比较Excel中存在的关键字段）
                        if (existingRecords.TryGetValue(entity.项目编码, out var existingEntity))
                        {
                            // 只比较Excel中存在的字段
                            bool hasContentChanged = HasContentChanged(entity, existingEntity, excelFields);
                            if (hasContentChanged)
                            {
                                // 内容有变化，设置修改时间
                                entity.修改时间 = DateTime.Now;
                                modifiedCount++;
                                _logger.LogInformation($"项目 {entity.项目编码} 内容有变化，更新修改时间");
                            }
                            else
                            {
                                // 内容无变化，保持原有修改时间
                                entity.修改时间 = existingEntity.修改时间;
                                _logger.LogInformation($"项目 {entity.项目编码} 内容无变化，保持原有修改时间: {existingEntity.修改时间}");
                            }
                            
                            // 对于Excel中不存在的字段，从现有记录中复制值（保持审计字段和数据库有而Excel没有的字段）
                            foreach (var prop in allProperties)
                            {
                                if (auditFields.Contains(prop.Name))
                                {
                                    // 保持审计字段的值
                                    if (prop.Name == "创建时间")
                                        prop.SetValue(entity, existingEntity.创建时间);
                                    else if (prop.Name == "修改时间")
                                        // 修改时间已经在上面设置
                                        continue;
                                    else if (prop.Name == "最后更新时间")
                                        // 最后更新时间已经在上面设置为DateTime.Now
                                        continue;
                                }
                                else if (!excelFields.Contains(prop.Name) && prop.CanWrite)
                                {
                                    // Excel中不存在的字段，从现有记录中复制值（这样BulkMerge会保持这些字段的值）
                                    var existingValue = prop.GetValue(existingEntity);
                                    prop.SetValue(entity, existingValue);
                                }
                            }
                        }
                        else
                        {
                            // 无法获取现有记录，设置修改时间
                            entity.修改时间 = DateTime.Now;
                            modifiedCount++;
                        }
                    }
                    else
                    {
                        // 新记录：设置创建时间、最后更新时间和修改时间
                        entity.创建时间 = DateTime.Now;
                        entity.最后更新时间 = DateTime.Now;
                        entity.修改时间 = DateTime.Now;
                    }
                }

                // 使用BulkMerge，配合UpdateMatchedAndConditionExpression
                // 只有在内容发生变化时才更新记录
                await _context.PMS项目明细报表s.BulkMergeAsync(entities, options =>
                {
                    options.ColumnPrimaryKeyExpression = x => x.项目编码;
                    
                    // 指定要比较的关键字段，只有当这些字段有变化时才更新
                    // 这里只选择最重要的字段进行比较，避免字段名称错误
                    options.UpdateMatchedAndConditionExpression = x => new
                    {
                        x.项目名称,
                        x.一级专业名称,
                        x.二级专业名称,
                        x.三级专业名称,
                        x.四级专业名称,
                        x.项目集名称,
                        x.建设类型,
                        x.建设单位,
                        x.需求单位,
                        x.项目年份,
                        x.管理方式,
                        x.立项模式,
                        x.项目状态,
                        x.资金来源,
                        x.产品管理域,
                        x.工程实施流程模板,
                        x.项目取消终止失效时间,
                        x.项目取消终止失效原因,
                        x.是否迁移项目,
                        x.是否当年在建工程,
                        x.资产属性,
                        x.是否研发资本化项目,
                        x.是否研发相关PMS,
                        x.是否研发相关RMS,
                        x.工期模板名称,
                        x.项目阶段新,
                        x.当前环节,
                        x.二级组织,
                        x.任务数,
                        x.是否总部备案,
                        x.是否总部核准,
                        x.ERP项目状态,
                        x.最后一次设计批复,
                        x.设计模式,
                        x.质监申报状态,
                        x.竣工备案状态,
                        x.需求提交完成时间,
                        x.需求评审完成时间,
                        x.项目启动时间,
                        x.建设方案评审完成时间,
                        x.可研编制完成时间,
                        x.可研会审完成时间,
                        x.上会决策通过时间,
                        x.项目创建时间,
                        x.决策名称,
                        x.第一次立项批复类型,
                        x.第一次立项批复完成时间,
                        x.当前立项批复类型,
                        x.当前立项批复完成时间,
                        x.项目移交发起时间,
                        x.项目移交完成时间,
                        x.项目交接完成时间,
                        x.设计委托完成时间,
                        x.设计派工完成时间,
                        x.设计勘察完成时间,
                        x.上线投产时间,
                        x.计划设计批复时间,
                        x.第一次设计会审完成时间,
                        x.设计会审完成时间,
                        x.第一次设计批复类型,
                        x.第一次设计批复完成时间,
                        x.当前设计批复类型,
                        x.当前设计批复完成时间,
                        x.工程交接完成时间,
                        x.施工派工完成时间,
                        x.监理派工完成时间,
                        x.设计交底完成时间,
                        x.计划开工时间,
                        x.开工启动完成时间,
                        x.开工报告完成时间,
                        x.系统调测完成时间,
                        x.质量安全检查完成时间,
                        x.工序质量反馈完成时间,
                        x.计划完工时间,
                        x.完工报告完成时间,
                        x.验收测试完成时间,
                        x.计划割接上线时间,
                        x.割接上线交维完成时间,
                        x.竣工验收类型,
                        x.竣工验收发起时间,
                        x.竣工验收完成时间,
                        x.计划验收批复时间,
                        x.验收批复完成时间,
                        x.竣工备案开始时间,
                        x.竣工备案完成时间,
                        x.计划结算申请时间,
                        x.结算审计申请时间,
                        x.结算审计完成时间,
                        x.计划决算申请时间,
                        x.决算审计申请完成时间,
                        x.决算审计完成时间,
                        x.项目归档完成时间,
                        x.PMS第一次项目关闭时间,
                        x.PMS项目关闭原因,
                        x.ERP第一次项目关闭时间,
                        x.ERP项目关闭时间,
                        x.项目立项申请金额,
                        x.立项决策金额,
                        x.项目创建金额,
                        x.第一次立项批复金额,
                        x.最新立项批复金额,
                        x.方案审批通过金额,
                        x.项目设计派单金额,
                        x.项目施工派单金额,
                        x.项目监理派单金额,
                        x.变更前设计会审总金额,
                        x.设计会审金额,
                        x.设计批复金额,
                        x.订单金额,
                        x.订单接收金额,
                        x.订单已报账已付款金额,
                        x.订单已报账未付款金额,
                        x.当年资本开支金额,
                        x.累计资本开支金额,
                        x.当年转资金额,
                        x.累计转资金额,
                        x.验收批复金额,
                        x.设计费送审金额,
                        x.设计费审定金额,
                        x.施工费送审金额,
                        x.施工费审定金额,
                        x.监理费送审金额,
                        x.监理费审定金额,
                        x.决算审定金额,
                        x.立项批复文号,
                        x.立项变更批复文号,
                        x.设计批复文号,
                        x.质监受理号,
                        x.竣工验收批复文号,
                        x.计划项目经理,
                        x.计划项目经理所属组织,
                        x.工程管理经理主,
                        x.工程管理经理主所属二级组织,
                        x.工程管理经理主所属组织,
                        x.工程管理经理辅,
                        x.工程实施经理主,
                        x.工程实施经理主所属组织,
                        x.工程实施经理辅,
                        x.运维经理,
                        x.采购经理,
                        x.项目会计,
                        x.累计立项变更次数,
                        x.累计设计变更次数,
                        x.设计会审通过任务数,
                        x.开工完成任务数,
                        x.完工完成任务数,
                        x.割接上线交维完成任务数,
                        x.应签章数,
                        x.已签章数,
                        x.应归档数,
                        x.已归档数,
                        x.施工单位,
                        x.监理单位,
                        x.设计单位
                    };
                    
                    // 忽略创建时间字段的更新（只在新记录插入时设置）
                    options.IgnoreOnMergeUpdateExpression = x => new { x.创建时间 };
                });

                // 统计结果
                var newRecordsCount = entities.Count - existingProjectCodes.Count;
                var existingRecordsCount = existingProjectCodes.Count;
                
                result.InsertedRows = newRecordsCount;
                result.UpdatedRows = existingRecordsCount;
                result.ModifiedRows = modifiedCount;
                
                _logger.LogInformation($"BulkMerge成功处理 {entities.Count} 条记录: 新增 {newRecordsCount} 条, 更新 {existingRecordsCount} 条, 修改 {modifiedCount} 条");
            }
            catch (Exception ex)
            {
                _logger.LogError($"BulkMerge失败: {ex.Message}");
                result.HasError = true;
                result.ErrorMessage = ex.Message;
            }
        }

        /// <summary>
        /// 比较两个记录的内容是否有变化（只比较Excel中存在的关键字段）
        /// </summary>
        private bool HasContentChanged(PersonalPMSModel.PMS项目明细报表 newEntity, PersonalPMSModel.PMS项目明细报表 existingEntity, HashSet<string> excelFields)
        {
            // 获取实体类型的所有属性
            var properties = typeof(PersonalPMSModel.PMS项目明细报表).GetProperties();
            
            // 审计字段列表（数据库有而Excel没有的字段，这些字段不应该被比较）
            var auditFields = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "创建时间",
                "修改时间",
                "最后更新时间",
                "项目编码", // 主键，不比较
                "序号" // 序号字段，不比较
            };
            
            // 只比较Excel中存在的字段（排除审计字段）
            foreach (var prop in properties)
            {
                // 跳过审计字段和项目编码
                if (auditFields.Contains(prop.Name))
                    continue;
                
                // 只比较Excel中存在的字段
                if (!excelFields.Contains(prop.Name))
                    continue;
                
                // 比较字段值
                var newValue = prop.GetValue(newEntity);
                var existingValue = prop.GetValue(existingEntity);
                
                // 处理不同类型的比较
                if (prop.PropertyType == typeof(string))
                {
                    if (!string.Equals(newValue as string ?? "", existingValue as string ?? ""))
                    {
                        return true;
                    }
                }
                else if (Nullable.GetUnderlyingType(prop.PropertyType) != null || prop.PropertyType.IsValueType)
                {
                    // 值类型或可空值类型
                    if (!Equals(newValue, existingValue))
                    {
                        return true;
                    }
                }
                else
                {
                    // 其他类型
                    if (!Equals(newValue, existingValue))
                    {
                        return true;
                    }
                }
            }
            
            return false;
        }
    }

    public class ImportResult
    {
        public int TotalRows { get; set; }
        public int InsertedRows { get; set; }
        public int UpdatedRows { get; set; }
        public int ModifiedRows { get; set; }
        public int SkippedRows { get; set; }
        public bool HasError { get; set; }
        public string ErrorMessage { get; set; } = "";
    }
} 