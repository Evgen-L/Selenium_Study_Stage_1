using DescriptionAttribute = System.ComponentModel.DescriptionAttribute;

namespace TestFrameworkProject.ProjectDemoQA.Models.TestData.ElementsData;

public enum ButtonId
{
    [Description("tabButton")]
    NewTab,

    [Description("confirmButton")]
    AppearConfirmBox,

    [Description("promtButton")]
    AppearPromptBox,

    [Description("alertButton")]
    CallAlert
}