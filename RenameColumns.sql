-- =============================================
-- 根据规范后的映射字段重命名数据库表列名
-- 表名: PMS项目明细报表
-- =============================================

USE PersonalPMS;
GO

-- 开始事务
BEGIN TRANSACTION;

BEGIN TRY
    -- 带横线的字段重命名
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '工程管理经理-主')
        EXEC sp_rename 'dbo.PMS项目明细报表.[工程管理经理-主]', '工程管理经理主', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '工程管理经理-主所属二级组织')
        EXEC sp_rename 'dbo.PMS项目明细报表.[工程管理经理-主所属二级组织]', '工程管理经理主所属二级组织', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '工程管理经理-主所属组织')
        EXEC sp_rename 'dbo.PMS项目明细报表.[工程管理经理-主所属组织]', '工程管理经理主所属组织', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '工程管理经理-辅')
        EXEC sp_rename 'dbo.PMS项目明细报表.[工程管理经理-辅]', '工程管理经理辅', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '工程实施经理-主')
        EXEC sp_rename 'dbo.PMS项目明细报表.[工程实施经理-主]', '工程实施经理主', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '工程实施经理-辅')
        EXEC sp_rename 'dbo.PMS项目明细报表.[工程实施经理-辅]', '工程实施经理辅', 'COLUMN';
    
    -- 带斜线的字段重命名
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '项目取消/终止/失效时间')
        EXEC sp_rename 'dbo.PMS项目明细报表.[项目取消/终止/失效时间]', '项目取消终止失效时间', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '项目取消/终止/失效原因')
        EXEC sp_rename 'dbo.PMS项目明细报表.[项目取消/终止/失效原因]', '项目取消终止失效原因', 'COLUMN';
    
    -- 带括号的字段重命名
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '是否研发相关（PMS）')
        EXEC sp_rename 'dbo.PMS项目明细报表.[是否研发相关（PMS）]', '是否研发相关PMS', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '是否研发相关(PMS)')
        EXEC sp_rename 'dbo.PMS项目明细报表.[是否研发相关(PMS)]', '是否研发相关PMS', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '是否研发相关（RMS）')
        EXEC sp_rename 'dbo.PMS项目明细报表.[是否研发相关（RMS）]', '是否研发相关RMS', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '是否研发相关(RMS)')
        EXEC sp_rename 'dbo.PMS项目明细报表.[是否研发相关(RMS)]', '是否研发相关RMS', 'COLUMN';
    
    -- 项目阶段映射
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '项目阶段' AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '项目阶段新'))
        EXEC sp_rename 'dbo.PMS项目明细报表.[项目阶段]', '项目阶段新', 'COLUMN';
    
    -- 带"（填报）"的字段重命名
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '需求评审完成（填报）时间')
        EXEC sp_rename 'dbo.PMS项目明细报表.[需求评审完成（填报）时间]', '需求评审完成填报时间', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '建设方案评审完成（填报）时间')
        EXEC sp_rename 'dbo.PMS项目明细报表.[建设方案评审完成（填报）时间]', '建设方案评审完成填报时间', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '立项可研委托完成（填报）时间')
        EXEC sp_rename 'dbo.PMS项目明细报表.[立项可研委托完成（填报）时间]', '立项可研委托完成填报时间', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '立项可研编制完成（填报）时间')
        EXEC sp_rename 'dbo.PMS项目明细报表.[立项可研编制完成（填报）时间]', '立项可研编制完成填报时间', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '立项可研会审完成（填报）时间')
        EXEC sp_rename 'dbo.PMS项目明细报表.[立项可研会审完成（填报）时间]', '立项可研会审完成填报时间', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '上会决策完成（填报）时间')
        EXEC sp_rename 'dbo.PMS项目明细报表.[上会决策完成（填报）时间]', '上会决策完成填报时间', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '第一次立项决策完成（填报）时间')
        EXEC sp_rename 'dbo.PMS项目明细报表.[第一次立项决策完成（填报）时间]', '第一次立项决策完成填报时间', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '立项决策完成（填报）时间')
        EXEC sp_rename 'dbo.PMS项目明细报表.[立项决策完成（填报）时间]', '立项决策完成填报时间', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '项目可研委托完成（填报）时间')
        EXEC sp_rename 'dbo.PMS项目明细报表.[项目可研委托完成（填报）时间]', '项目可研委托完成填报时间', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '项目可研编制完成（填报）时间')
        EXEC sp_rename 'dbo.PMS项目明细报表.[项目可研编制完成（填报）时间]', '项目可研编制完成填报时间', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '项目可研会审完成（填报）时间')
        EXEC sp_rename 'dbo.PMS项目明细报表.[项目可研会审完成（填报）时间]', '项目可研会审完成填报时间', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '质监申报开始（填报）时间')
        EXEC sp_rename 'dbo.PMS项目明细报表.[质监申报开始（填报）时间]', '质监申报开始填报时间', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '质监申报完成（填报）时间')
        EXEC sp_rename 'dbo.PMS项目明细报表.[质监申报完成（填报）时间]', '质监申报完成填报时间', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '开工报告完成（填报）时间')
        EXEC sp_rename 'dbo.PMS项目明细报表.[开工报告完成（填报）时间]', '开工报告完成填报时间', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '完工报告完成（填报）时间')
        EXEC sp_rename 'dbo.PMS项目明细报表.[完工报告完成（填报）时间]', '完工报告完成填报时间', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '割接上线交维（填报）时间')
        EXEC sp_rename 'dbo.PMS项目明细报表.[割接上线交维（填报）时间]', '割接上线交维填报时间', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '试运行完成（填报）时间')
        EXEC sp_rename 'dbo.PMS项目明细报表.[试运行完成（填报）时间]', '试运行完成填报时间', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '竣工备案申请（填报）时间')
        EXEC sp_rename 'dbo.PMS项目明细报表.[竣工备案申请（填报）时间]', '竣工备案完成填报时间', 'COLUMN';
    
    -- 带括号的金额字段重命名
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '立项变更批复金额(只统计变更)')
        EXEC sp_rename 'dbo.PMS项目明细报表.[立项变更批复金额(只统计变更)]', '立项变更批复金额只统计变更', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '设计批复造价-设计费')
        EXEC sp_rename 'dbo.PMS项目明细报表.[设计批复造价-设计费]', '设计批复造价设计费', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '设计批复造价-施工费')
        EXEC sp_rename 'dbo.PMS项目明细报表.[设计批复造价-施工费]', '设计批复造价施工费', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '设计批复造价-监理费')
        EXEC sp_rename 'dbo.PMS项目明细报表.[设计批复造价-监理费]', '设计批复造价监理费', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '设计批复造价-安全生产费')
        EXEC sp_rename 'dbo.PMS项目明细报表.[设计批复造价-安全生产费]', '设计批复造价安全生产费', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '设计批复造价-设备费')
        EXEC sp_rename 'dbo.PMS项目明细报表.[设计批复造价-设备费]', '设计批复造价设备费', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '设计批复造价-其他费')
        EXEC sp_rename 'dbo.PMS项目明细报表.[设计批复造价-其他费]', '设计批复造价其他费', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '设计批复造价-甲供材料费')
        EXEC sp_rename 'dbo.PMS项目明细报表.[设计批复造价-甲供材料费]', '设计批复造价甲供材料费', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '设计批复造价-可研费')
        EXEC sp_rename 'dbo.PMS项目明细报表.[设计批复造价-可研费]', '设计批复造价可研费', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '设计批复造价-总金额')
        EXEC sp_rename 'dbo.PMS项目明细报表.[设计批复造价-总金额]', '设计批复造价总金额', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '设计变更批复总金额(只统计变更)')
        EXEC sp_rename 'dbo.PMS项目明细报表.[设计变更批复总金额(只统计变更)]', '设计变更批复总金额只统计变更', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '现场签证申请总金额（仅统计审批完成）')
        EXEC sp_rename 'dbo.PMS项目明细报表.[现场签证申请总金额（仅统计审批完成）]', '现场签证申请总金额仅统计审批完成', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '现场签证报告总金额（仅统计审批完成）')
        EXEC sp_rename 'dbo.PMS项目明细报表.[现场签证报告总金额（仅统计审批完成）]', '现场签证报告总金额仅统计审批完成', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '设计费订单金额(PMS)')
        EXEC sp_rename 'dbo.PMS项目明细报表.[设计费订单金额(PMS)]', '设计费订单金额PMS', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '施工费订单金额(PMS)')
        EXEC sp_rename 'dbo.PMS项目明细报表.[施工费订单金额(PMS)]', '施工费订单金额PMS', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '监理费订单金额(PMS)')
        EXEC sp_rename 'dbo.PMS项目明细报表.[监理费订单金额(PMS)]', '监理费订单金额PMS', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '当年资本开支计划（一季度）')
        EXEC sp_rename 'dbo.PMS项目明细报表.[当年资本开支计划（一季度）]', '当年资本开支计划一季度', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '当年资本开支计划（二季度）')
        EXEC sp_rename 'dbo.PMS项目明细报表.[当年资本开支计划（二季度）]', '当年资本开支计划二季度', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '当年资本开支计划（三季度）')
        EXEC sp_rename 'dbo.PMS项目明细报表.[当年资本开支计划（三季度）]', '当年资本开支计划三季度', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '当年资本开支计划（四季度）')
        EXEC sp_rename 'dbo.PMS项目明细报表.[当年资本开支计划（四季度）]', '当年资本开支计划四季度', 'COLUMN';
    
    -- 带括号的进度计划字段重命名
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '总体进度计划-立项批复计划完成时间')
        EXEC sp_rename 'dbo.PMS项目明细报表.[总体进度计划-立项批复计划完成时间]', '总体进度计划立项批复计划完成时间', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '总体进度计划-项目采购计划完成时间')
        EXEC sp_rename 'dbo.PMS项目明细报表.[总体进度计划-项目采购计划完成时间]', '总体进度计划项目采购计划完成时间', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '总体进度计划-设计批复计划完成时间')
        EXEC sp_rename 'dbo.PMS项目明细报表.[总体进度计划-设计批复计划完成时间]', '总体进度计划设计批复计划完成时间', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '总体进度计划-开工计划完成时间')
        EXEC sp_rename 'dbo.PMS项目明细报表.[总体进度计划-开工计划完成时间]', '总体进度计划开工计划完成时间', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '总体进度计划-割接上线计划完成时间')
        EXEC sp_rename 'dbo.PMS项目明细报表.[总体进度计划-割接上线计划完成时间]', '总体进度计划割接上线计划完成时间', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '总体进度计划-竣工验收计划完成时间')
        EXEC sp_rename 'dbo.PMS项目明细报表.[总体进度计划-竣工验收计划完成时间]', '总体进度计划竣工验收计划完成时间', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '总体进度计划-项目关闭计划完成时间')
        EXEC sp_rename 'dbo.PMS项目明细报表.[总体进度计划-项目关闭计划完成时间]', '总体进度计划项目关闭计划完成时间', 'COLUMN';
    
    -- 带括号的其他字段重命名
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '设计批复完成时间（最后一次）')
        EXEC sp_rename 'dbo.PMS项目明细报表.[设计批复完成时间（最后一次）]', '设计批复完成时间最后一次', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '监理规划（细则）审批完成时间')
        EXEC sp_rename 'dbo.PMS项目明细报表.[监理规划（细则）审批完成时间]', '监理规划细则审批完成时间', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '监理规划（总结）审批完成时间')
        EXEC sp_rename 'dbo.PMS项目明细报表.[监理规划（总结）审批完成时间]', '监理规划总结审批完成时间', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '开工率(项目下的任务开工率)')
        EXEC sp_rename 'dbo.PMS项目明细报表.[开工率(项目下的任务开工率)]', '开工率项目下的任务开工率', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '完工率(项目下的任务完工率)')
        EXEC sp_rename 'dbo.PMS项目明细报表.[完工率(项目下的任务完工率)]', '完工率项目下的任务完工率', 'COLUMN';
    
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PMS项目明细报表') AND name = '割接完成率(项目下的任务割接完成率)')
        EXEC sp_rename 'dbo.PMS项目明细报表.[割接完成率(项目下的任务割接完成率)]', '割接完成率项目下的任务割接完成率', 'COLUMN';
    
    PRINT '列名重命名完成！';
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    PRINT '错误: ' + ERROR_MESSAGE();
    ROLLBACK TRANSACTION;
END CATCH;
GO

