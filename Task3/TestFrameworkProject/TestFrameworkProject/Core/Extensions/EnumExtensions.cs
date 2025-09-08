namespace TestFrameworkProject.Core.Extensions;

public static class EnumExtensions
{
    public static string GetDescription(this Enum value)
    {
        var field = value.GetType().GetField(value.ToString());

        var attribute = (System.ComponentModel.DescriptionAttribute)
            Attribute.GetCustomAttribute(field, typeof(System.ComponentModel.DescriptionAttribute));

        return attribute?.Description ?? value.ToString();
    }
}