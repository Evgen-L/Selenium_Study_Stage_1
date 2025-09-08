namespace TestFrameworkProject.ProjectDemoQA.Models.TestData;

public class TestData
{
    public WebTablesData WebTables { get; set; } = new();
    public ElementsData.ElementsData Elements { get; set; } = new();
    public MessagesData Messages { get; set; } = new();
    public UrlsData Urls { get; set; } = new();
    public TextParams TextParams { get; set; } = new();
    public FrameTextData FrameText { get; set; } = new();
}