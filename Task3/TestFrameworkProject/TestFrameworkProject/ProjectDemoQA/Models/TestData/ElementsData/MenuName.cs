using DescriptionAttribute = System.ComponentModel.DescriptionAttribute;

namespace TestFrameworkProject.ProjectDemoQA.Models.TestData.ElementsData;

public enum MenuName
{
    [Description("Web Tables")]
    WebTables,
        
    [Description("Links")]
    Links,
        
    [Description("Alerts")]
    Alerts,
        
    [Description("Browser Windows")]
    BrowserWindows,
        
    [Description("Nested Frames")]
    NestedFrames,
        
    [Description("Frames")]
    Frames
}