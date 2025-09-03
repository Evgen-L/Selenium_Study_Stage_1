namespace TaskTwoTestProject.Models;

public class LoggingConfig
{
    public bool Enabled { get; set; }
    public TargetConfig Console { get; set; }
    public TargetConfig File { get; set; }
}