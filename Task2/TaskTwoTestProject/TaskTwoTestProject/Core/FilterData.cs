namespace TaskTwoTestProject.Models;

public class FilterData
{
    public string Key { get; set; }            
    public List<string> Values { get; set; }
    
    public bool HasSearchInput { get; set; }
}