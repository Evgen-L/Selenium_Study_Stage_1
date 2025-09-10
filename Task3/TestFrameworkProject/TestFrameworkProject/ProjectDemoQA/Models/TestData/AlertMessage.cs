using DescriptionAttribute = System.ComponentModel.DescriptionAttribute;

namespace TestFrameworkProject.ProjectDemoQA.Models.TestData;

public enum AlertMessage
{
    [Description("You clicked a button")]
    AlertNotify,

    [Description("Do you confirm action?")]
    AlertConfirm,

    [Description("You selected Ok")]
    AlertOk,

    [Description("Please enter your name")]
    AlertEnterName,

    [Description("You entered {0}")]
    AlertYouEntered
}