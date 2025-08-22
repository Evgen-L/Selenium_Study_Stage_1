namespace TaskTwoTestProject.Models;

public class TestCase2Data
{
    public string Menu { get; set; }
    public string SubMenu { get; set; }
    public FiltersData Filters { get; set; }
}

public class FiltersData
{
    public string OS { get; set; }
    public string Players { get; set; }
    public string Tags { get; set; }
}