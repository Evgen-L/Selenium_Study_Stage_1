using NLog;
using NLog.Config;
using NLog.Targets;

namespace TestFrameworkProject.Core.Utils;

public static class Logger
{
    private static readonly ILogger _logger;
    
    private const string FileTargetName = "file";
    private const string ConsoleTargetName = "console";
    private const string LogFileName = "${shortdate}.log";
    private const string FileLayout = "${longdate} [${level:uppercase=true}] ${message} ${exception:format=tostring}";
    private const string ConsoleLayout = "${time} [${level:uppercase=true}] ${message}";
    private const string LoggerName = "TestFrameworkLogger";

    static Logger()
    {
        var config = new LoggingConfiguration();
        var loggingConfig = ConfigManager.Instance.GetConfig().Logging;

        var logDirectory = ProjectPathsUtility.GetLogsPath();
        if (!Directory.Exists(logDirectory))
            Directory.CreateDirectory(logDirectory);

        if (loggingConfig.File.Enabled)
        {
            var fileTarget = new FileTarget(FileTargetName)
            {
                FileName = Path.Combine(logDirectory, LogFileName),
                Layout = FileLayout
            };

            var minFileLevel = LogLevel.FromString(loggingConfig.File.MinLevel);
            var maxFileLevel = LogLevel.FromString(loggingConfig.File.MaxLevel);
            config.AddRule(minFileLevel, maxFileLevel, fileTarget);
        }

        if (loggingConfig.Console.Enabled)
        {
            var consoleTarget = new ColoredConsoleTarget(ConsoleTargetName)
            {
                Layout = ConsoleLayout,
            };

            var minConsoleLevel = LogLevel.FromString(loggingConfig.Console.MinLevel);
            var maxConsoleLevel = LogLevel.FromString(loggingConfig.Console.MaxLevel);
            config.AddRule(minConsoleLevel, maxConsoleLevel, consoleTarget);
            consoleTarget.AutoFlush = true;
        }

        LogManager.Configuration = config;
        _logger = LogManager.GetLogger(LoggerName);
    }
    
    public static void Info(string message) => _logger.Info(message);
    public static void Debug(string message) => _logger.Debug(message);
    public static void Warn(string message) => _logger.Warn(message);
    public static void Error(string message) => _logger.Error(message);
    public static void Fatal(string message) => _logger.Fatal(message);
    
    public static void Error(Exception ex, string message = null)
    {
        var logMessage = string.IsNullOrEmpty(message) ? ex.Message : $"{message}";
        _logger?.Error(ex, logMessage);
    }
    
    public static void StartTest(string testName)
    {
        Info("============  START TEST  ============");
        Info($"===========  {testName}  ============");
    }

    public static void EndTest(string testName, bool passed = true)
    {
        string status = passed ? "PASSED" : "FAILED";
        Info($"============  {testName}  ============");
        Info($"============  {status}  ============");
        Info("============  TEST ENDED ============\n");
    }

    public static void Step(int stepNumber, string description)
    {
        Info($"Step {stepNumber}: {description}");
    }
}