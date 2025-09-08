using TestFrameworkProject.Core.Models;
using TestFrameworkProject.Core.Utils;

namespace TestFrameworkProject.Core;

public class ConfigManager : Singleton<ConfigManager>
{
    private Config _config;
    public Config GetConfig()
    {
        if (_config == null)
        {
            _config = JsonHelper.LoadFromFile<Config>(ProjectPathsUtility.GetDataFilePath("config.json"));
        }
        
        return _config; 
    }
}