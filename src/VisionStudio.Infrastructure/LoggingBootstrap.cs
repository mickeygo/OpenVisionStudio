using Microsoft.Extensions.Logging;
using Serilog;

namespace VisionStudio.Infrastructure;

/// <summary>
/// 应用日志引导：构建 <see cref="ILoggerFactory"/> 并提供默认 <see cref="Microsoft.Extensions.Logging.ILogger{TCategoryName}"/>。
/// </summary>
public static class LoggingBootstrap
{
    private static ILoggerFactory? _factory;

    /// <summary>
    /// 初始化 Serilog，写到控制台 + logs 目录（每日滚动）。
    /// </summary>
    public static ILoggerFactory Initialize()
    {
        if (_factory is not null)
        {
            return _factory;
        }

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .Enrich.FromLogContext()
            .WriteTo.Console()
            .WriteTo.File(
                path: "logs/visionstudio-.log",
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 14)
            .CreateLogger();

        _factory = LoggerFactory.Create(builder => builder.AddSerilog(dispose: true));
        return _factory;
    }

    /// <summary>
    /// 获取指定类别的 <see cref="Microsoft.Extensions.Logging.ILogger{TCategoryName}"/>。
    /// </summary>
    public static Microsoft.Extensions.Logging.ILogger<T> Create<T>()
        => Initialize().CreateLogger<T>();
}