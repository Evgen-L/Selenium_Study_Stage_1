using System.Text.Json.Serialization;

namespace TestFrameworkProject.ProjectDemoQA.Models.TestData.ElementsData;

public class ElementsData
{
    private readonly Dictionary<string, string> _cards = new();
    private readonly Dictionary<string, string> _menuItems = new();
    private readonly Dictionary<string, string> _buttons = new();
    private readonly Dictionary<string, string> _links = new();
    
    [JsonInclude]
    private Dictionary<string, string> Cards
    {
        get => _cards;
        init => _cards = value;
    }

    [JsonInclude]
    private Dictionary<string, string> MenuItems
    {
        get => _menuItems;
        init => _menuItems = value;
    }

    [JsonInclude]
    private Dictionary<string, string> Buttons
    {
        get => _buttons;
        init => _buttons = value;
    }
    
    [JsonInclude]
    private Dictionary<string, string> Links
    {
        get => _links;
        init => _links = value;
    }

    public string GetCardName(CardName value) => _cards[value.ToString()];
    public string GetMenuName(MenuName value) => _menuItems[value.ToString()];
    public string GetButtonName(ButtonName value) => _buttons[value.ToString()];
    public string GetLinkName(LinkName value) => _links[value.ToString()];
}