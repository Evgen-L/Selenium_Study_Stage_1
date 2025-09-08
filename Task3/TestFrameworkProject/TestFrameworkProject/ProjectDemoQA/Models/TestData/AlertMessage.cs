namespace TestFrameworkProject.ProjectDemoQA.Models.TestData;

public enum AlertMessage
{
    [System.ComponentModel.Description("You clicked a button")]
    AlertNotify,

    [System.ComponentModel.Description("Do you confirm action?")]
    AlertConfirm,

    [System.ComponentModel.Description("You selected Ok")]
    AlertOk,

    [System.ComponentModel.Description("Please enter your name")]
    AlertEnterName,

    [System.ComponentModel.Description("You entered {0}")]
    AlertYouEntered
}