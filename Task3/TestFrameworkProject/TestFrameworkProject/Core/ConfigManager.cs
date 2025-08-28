using TaskTwoTestProject.Models;

namespace TaskTwoTestProject.Utils;

public static class ConfigManager
{
    public static int GetWaitTime()
    {
        var config = GetConfig();
        return config.DriverConfig.DriverSettings.Timeout; 
    }

    public static Config GetConfig()
    {
        return JsonHelper.LoadFromFile<Config>(ProjectPathsUtility.GetDataFilePath("config.json"));
    }
}