namespace TestFrameworkProject.Core.Utils;

public static class RandomUtility
{
    private const string Chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

    public static string GenerateText(int length)
    {
        var random = new Random();
        
        var result = new string(Enumerable.Repeat(Chars, length)
            .Select(s => s[random.Next(s.Length)]).ToArray());

        Logger.Debug($"[GENERATE TEXT] chars length: {length} result: {result}");
        
        return result;
    }
}