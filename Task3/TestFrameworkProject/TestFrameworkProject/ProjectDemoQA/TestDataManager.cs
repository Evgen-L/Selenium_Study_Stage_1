using TestFrameworkProject.Core.Utils;
using TestFrameworkProject.ProjectDemoQA.Models.TestData;

namespace TestFrameworkProject.ProjectDemoQA;

public static class TestDataManager
{
    private static TestData _data;

    public static TestData GetTestData()
    {
        if (_data == null)
        {
            Logger.Debug("[TEST DATA] Loading test data from file");
            var path = ProjectPathsUtility.GetDataFilePath("testdata.json");
            _data = JsonHelper.LoadFromFile<TestData>(path);
            Logger.Debug("[TEST DATA] Test data loaded successfully");
        }
        return _data;
    }
}