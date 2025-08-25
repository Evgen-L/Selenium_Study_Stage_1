namespace TaskTwoTestProject.Models;

public class TestCase2Data
{
    public string Menu { get; set; }
    public string SubMenu { get; set; }
    public List<FilterData> Filters { get; set; }
}

public class FilterData
{
    public string Key { get; set; }            
    public List<string> Values { get; set; }
    
    public bool HasSearchInput { get; set; }
}