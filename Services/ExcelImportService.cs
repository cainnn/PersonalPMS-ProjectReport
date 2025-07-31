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

                // 4. 使用EF Extensions进行批量操作
                if (entities.Any())
                {
                    await PerformBulkUpsert(entities, result);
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

        // 构建列名映射
        private Dictionary<int, string> BuildColumnMap(object[] headerRow)
        {
            var map = new Dictionary<int, string>();
            for (int i = 0; i < headerRow.Length; i++)
            {
                var colName = headerRow[i]?.ToString()?.Trim();
                if (!string.IsNullOrEmpty(colName))
                {
                    map[i] = colName;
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
                var colName = kv.Value;
                var prop = props.FirstOrDefault(p => p.Name == colName);
                if (prop != null)
                {
                    typeMap[colName] = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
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
        private async Task PerformBulkUpsert(List<PersonalPMSModel.PMS项目明细报表> entities, ImportResult result)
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
                var existingRecords = new Dictionary<string, PersonalPMSModel.PMS项目明细报表>();
                try
                {
                    // 使用原始SQL查询避免NULL值问题
                    var projectCodes = entities.Select(e => e.项目编码).ToList();
                    var placeholders = string.Join(",", projectCodes.Select((_, i) => $"@p{i}"));
                    var sql = $@"
                        SELECT 项目编码, 项目名称, 投资主体, 一级专业名称, 二级专业名称, 三级专业名称, 四级专业名称, 
                               项目集名称, 建设类型, 建设单位, 需求单位, 项目年份, 管理方式, 立项模式, 项目状态,
                               割接上线交维完成时间, 项目立项申请金额, 立项决策金额, 项目创建金额, 第一次立项批复金额,
                               最新立项批复金额, 设计批复金额, 订单金额, 当年资本开支金额, 累计资本开支金额,
                               验收批复金额, 决算审定金额, 立项批复文号, 设计批复文号, 质监受理号, 竣工验收批复文号,
                               计划项目经理, 工程管理经理主, 工程实施经理主, 累计立项变更次数, 累计设计变更次数,
                               设计会审通过任务数, 开工完成任务数, 完工完成任务数, 割接上线交维完成任务数,
                               应签章数, 已签章数, 应归档数, 已归档数, 施工单位, 监理单位, 设计单位, 修改时间
                        FROM PMS项目明细报表 
                        WHERE 项目编码 IN ({placeholders})";
                    
                    var parameters = projectCodes.Select((code, i) => new Microsoft.Data.SqlClient.SqlParameter($"@p{i}", code)).ToArray();
                    
                    var existingEntities = await _context.PMS项目明细报表s
                        .FromSqlRaw(sql, parameters)
                        .ToListAsync();
                    
                    existingRecords = existingEntities.ToDictionary(p => p.项目编码);
                    _logger.LogInformation($"成功查询到 {existingRecords.Count} 个现有记录的详细信息");
                }
                catch (Exception ex)
                {
                    _logger.LogWarning($"查询现有记录详细信息时发生错误: {ex.Message}，将使用简化逻辑");
                }

                // 为记录设置时间戳，并统计修改记录数
                int modifiedCount = 0;
                foreach (var entity in entities)
                {
                    if (existingProjectCodes.Contains(entity.项目编码))
                    {
                        // 现有记录：设置最后更新时间
                        entity.最后更新时间 = DateTime.Now;
                        // 不设置创建时间，保持原有值
                        
                        // 检查内容是否有变化
                        if (existingRecords.TryGetValue(entity.项目编码, out var existingEntity))
                        {
                            bool hasContentChanged = HasContentChanged(entity, existingEntity);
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
        /// 比较两个记录的内容是否有变化（排除时间戳字段）
        /// </summary>
        private bool HasContentChanged(PersonalPMSModel.PMS项目明细报表 newEntity, PersonalPMSModel.PMS项目明细报表 existingEntity)
        {
            // 排除时间戳字段和项目编码，只比较关键字段
            return !string.Equals(newEntity.项目名称 ?? "", existingEntity.项目名称 ?? "") ||
                   !string.Equals(newEntity.投资主体 ?? "", existingEntity.投资主体 ?? "") ||
                   !string.Equals(newEntity.一级专业名称 ?? "", existingEntity.一级专业名称 ?? "") ||
                   !string.Equals(newEntity.二级专业名称 ?? "", existingEntity.二级专业名称 ?? "") ||
                   !string.Equals(newEntity.三级专业名称 ?? "", existingEntity.三级专业名称 ?? "") ||
                   !string.Equals(newEntity.四级专业名称 ?? "", existingEntity.四级专业名称 ?? "") ||
                   !string.Equals(newEntity.项目集名称 ?? "", existingEntity.项目集名称 ?? "") ||
                   !string.Equals(newEntity.建设类型 ?? "", existingEntity.建设类型 ?? "") ||
                   !string.Equals(newEntity.建设单位 ?? "", existingEntity.建设单位 ?? "") ||
                   !string.Equals(newEntity.需求单位 ?? "", existingEntity.需求单位 ?? "") ||
                   !Equals(newEntity.项目年份, existingEntity.项目年份) ||
                   !string.Equals(newEntity.管理方式 ?? "", existingEntity.管理方式 ?? "") ||
                   !string.Equals(newEntity.立项模式 ?? "", existingEntity.立项模式 ?? "") ||
                   !string.Equals(newEntity.项目状态 ?? "", existingEntity.项目状态 ?? "") ||
                   !Equals(newEntity.割接上线交维完成时间, existingEntity.割接上线交维完成时间) ||
                   !Equals(newEntity.项目立项申请金额, existingEntity.项目立项申请金额) ||
                   !Equals(newEntity.立项决策金额, existingEntity.立项决策金额) ||
                   !Equals(newEntity.项目创建金额, existingEntity.项目创建金额) ||
                   !Equals(newEntity.第一次立项批复金额, existingEntity.第一次立项批复金额) ||
                   !Equals(newEntity.最新立项批复金额, existingEntity.最新立项批复金额) ||
                   !Equals(newEntity.设计批复金额, existingEntity.设计批复金额) ||
                   !Equals(newEntity.订单金额, existingEntity.订单金额) ||
                   !Equals(newEntity.当年资本开支金额, existingEntity.当年资本开支金额) ||
                   !Equals(newEntity.累计资本开支金额, existingEntity.累计资本开支金额) ||
                   !Equals(newEntity.验收批复金额, existingEntity.验收批复金额) ||
                   !Equals(newEntity.决算审定金额, existingEntity.决算审定金额) ||
                   !string.Equals(newEntity.立项批复文号 ?? "", existingEntity.立项批复文号 ?? "") ||
                   !string.Equals(newEntity.设计批复文号 ?? "", existingEntity.设计批复文号 ?? "") ||
                   !string.Equals(newEntity.质监受理号 ?? "", existingEntity.质监受理号 ?? "") ||
                   !string.Equals(newEntity.竣工验收批复文号 ?? "", existingEntity.竣工验收批复文号 ?? "") ||
                   !string.Equals(newEntity.计划项目经理 ?? "", existingEntity.计划项目经理 ?? "") ||
                   !string.Equals(newEntity.工程管理经理主 ?? "", existingEntity.工程管理经理主 ?? "") ||
                   !string.Equals(newEntity.工程实施经理主 ?? "", existingEntity.工程实施经理主 ?? "") ||
                   !Equals(newEntity.累计立项变更次数, existingEntity.累计立项变更次数) ||
                   !Equals(newEntity.累计设计变更次数, existingEntity.累计设计变更次数) ||
                   !Equals(newEntity.设计会审通过任务数, existingEntity.设计会审通过任务数) ||
                   !Equals(newEntity.开工完成任务数, existingEntity.开工完成任务数) ||
                   !Equals(newEntity.完工完成任务数, existingEntity.完工完成任务数) ||
                   !Equals(newEntity.割接上线交维完成任务数, existingEntity.割接上线交维完成任务数) ||
                   !Equals(newEntity.应签章数, existingEntity.应签章数) ||
                   !Equals(newEntity.已签章数, existingEntity.已签章数) ||
                   !Equals(newEntity.应归档数, existingEntity.应归档数) ||
                   !Equals(newEntity.已归档数, existingEntity.已归档数) ||
                   !string.Equals(newEntity.施工单位 ?? "", existingEntity.施工单位 ?? "") ||
                   !string.Equals(newEntity.监理单位 ?? "", existingEntity.监理单位 ?? "") ||
                   !string.Equals(newEntity.设计单位 ?? "", existingEntity.设计单位 ?? "");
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