using TaskTwoTestProject.Utils;
using TestFrameworkProject.ProjectDemoQA.Models;

namespace TestFrameworkProject.ProjectDemoQA;

public static class TestDataManager
{
    private static TestData _data;

    public static TestData GetTestData()
    {
        if (_data == null)
        {
            var path = ProjectPathsUtility.GetDataFilePath("testdata.json");
            _data = JsonHelper.LoadFromFile<TestData>(path);
        }
        return _data;
    }
}