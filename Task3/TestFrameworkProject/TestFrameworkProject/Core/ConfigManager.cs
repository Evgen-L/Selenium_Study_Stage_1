using TaskTwoTestProject.Models;

namespace TaskTwoTestProject.Utils;

public static class ConfigManager
{
    public static Config GetConfig()
    {
        return JsonHelper.LoadFromFile<Config>(ProjectPathsUtility.GetDataFilePath("config.json"));
    }
}