# PersonalPMS Project Report

这是一个基于.NET 9的控制台应用程序，用于生成个人项目管理系统(PMS)的报表。

## 系统要求

- .NET 9.0 SDK 或更高版本
- Windows 10/11 或支持的操作系统

## 项目结构

```
PersonalPMS.ProjectReport/
├── Program.cs                              # 主程序入口
├── PersonalPMS.ProjectReport.csproj        # 项目文件
├── PersonalPMS.ProjectReport.sln           # 解决方案文件
├── PersonalPMS.ProjectReport.PersonalPMSModel.cs  # 数据模型
├── PersonalPMS.ProjectReport.PMS项目明细报表.cs   # 报表逻辑
├── appsettings.json                        # 应用程序配置
├── appsettings.Development.json            # 开发环境配置
├── global.json                             # .NET SDK版本配置
└── README.md                               # 项目说明
```

## 快速开始

1. 确保已安装.NET 9.0 SDK
2. 克隆或下载项目到本地
3. 在项目根目录打开命令行
4. 运行以下命令：

```bash
# 还原NuGet包
dotnet restore

# 构建项目
dotnet build

# 运行应用程序
dotnet run
```

## 配置

应用程序使用`appsettings.json`进行配置，主要配置项包括：

- **Logging**: 日志级别配置
- **ConnectionStrings**: 数据库连接字符串
- **AppSettings**: 应用程序基本设置

## 开发

项目使用以下.NET 9特性：

- 顶级语句 (Top-level statements)
- 隐式using (Implicit usings)
- 可空引用类型 (Nullable reference types)
- 依赖注入容器
- 日志记录

## 构建和发布

```bash
# 发布到指定目录
dotnet publish -c Release -o ./publish

# 创建自包含部署
dotnet publish -c Release -r win-x64 --self-contained true -o ./publish
```

## 许可证

此项目仅供学习和个人使用。 