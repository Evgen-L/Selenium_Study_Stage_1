namespace TestFrameworkProject.ProjectDemoQA.Models;

public class TestData
{
    public WebTablesData WebTables { get; set; } = new();
    public ElementsData Elements { get; set; } = new();
    public MessagesData Messages { get; set; } = new();
    public UrlsData Urls { get; set; } = new();
    public TextParams TextParams { get; set; } = new();
    public FrameTextData FrameText { get; set; } = new();
}

public class WebTablesData
{
    public List<User> Users { get; set; } = new();
}

public class ElementsData
{
    public Dictionary<string, string> Cards { get; set; } = new();
    public Dictionary<string, string> MenuItems { get; set; } = new();
    public Dictionary<string, string> Buttons { get; set; } = new();
    public Dictionary<string, string> Links { get; set; } = new();
}

public class MessagesData
{
    public string SamplePageTitle { get; set; } = string.Empty;
    public string AlertNotify { get; set; } = string.Empty;
    public string AlertConfirm { get; set; } = string.Empty;
    public string AlertOk { get; set; } = string.Empty;
    public string AlertEnterName { get; set; } = string.Empty;
    
    public string AlertYouEntered { get; set; } = string.Empty;
}

public class UrlsData
{
    public string SamplePage { get; set; } = string.Empty;
    public string HomePage { get; set; } = string.Empty;
}

public class TextParams
{
    public short CharsNumber { get; set; }
}

public class FrameTextData
{
    public string ParentFrame { get; set; } = string.Empty;
    public string ChildFrame { get; set; } = string.Empty;
}

