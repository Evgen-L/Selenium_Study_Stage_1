namespace TaskTwoTestProject.Utils;

public static class ProjectPathsUtility
{
    public static string Root =>
        Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", ".."));

    public static string GetDataFilePath(string relativeFileName) => Path.Combine(Root, "Resources", relativeFileName);
    
    public static string GetLogsPath() => Path.Combine(Root, "ProjectDemoQA", "Tests", "Logs");
    public static string GetJsScriptsPath() => Path.Combine(Root, "Core", "Utils", "Scripts");
}