namespace TestFrameworkProject.ProjectDemoQA.Models.TestData.ElementsData;

public enum ButtonName
{
    [System.ComponentModel.Description("New Tab")]
    NewTab,

    [System.ComponentModel.Description("On button click, confirm box will appear")]
    AppearConfirmBox,

    [System.ComponentModel.Description("On button click, prompt box will appear")]
    AppearPromptBox,

    [System.ComponentModel.Description("Click Button to see alert")]
    CallAlert
}