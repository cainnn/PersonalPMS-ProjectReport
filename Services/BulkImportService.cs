using Z.EntityFramework.Extensions;
using PersonalPMSModel;

namespace PersonalPMS.ProjectReport.Services
{
    public class BulkImportService
    {
        private readonly PersonalPMSModel.PersonalPMSModel _context;

        public BulkImportService(PersonalPMSModel.PersonalPMSModel context)
        {
            _context = context;
        }

        public async Task<ImportResult> ImportExcelToDatabase(List<PMS项目明细报表> excelEntities)
        {
            var dbItems = _context.PMS项目明细报表s.ToList();
            var dbMap = dbItems.ToDictionary(x => x.项目编码);
            int inserted = 0, updated = 0, skipped = 0;
            foreach (var entity in excelEntities)
            {
                if (dbMap.TryGetValue(entity.项目编码, out var dbEntity))
                {
                    bool changed = false;
                    foreach (var prop in typeof(PMS项目明细报表).GetProperties())
                    {
                        if (prop.Name == "项目编码" || prop.Name == "最后更新时间") continue;
                        var oldValue = prop.GetValue(dbEntity);
                        var newValue = prop.GetValue(entity);
                        if (!object.Equals(oldValue, newValue))
                        {
                            changed = true;
                            break;
                        }
                    }
                    if (changed)
                    {
                        entity.最后更新时间 = DateTime.Now;
                        updated++;
                    }
                    else
                    {
                        entity.最后更新时间 = dbEntity.最后更新时间;
                        skipped++;
                    }
                }
                else
                {
                    entity.最后更新时间 = DateTime.Now;
                    inserted++;
                }
            }
            await _context.PMS项目明细报表s.BulkMergeAsync(excelEntities, options => {
                options.ColumnPrimaryKeyExpression = x => x.项目编码;
            });
            return new ImportResult
            {
                TotalRows = excelEntities.Count,
                InsertedRows = inserted,
                UpdatedRows = updated,
                SkippedRows = skipped,
                HasError = false,
                ErrorMessage = ""
            };
        }
    }
} 