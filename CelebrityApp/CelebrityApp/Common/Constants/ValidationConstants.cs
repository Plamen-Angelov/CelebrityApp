namespace CelebrityApp.Common.Constants;

public static class ValidationConstants
{
    public const string Celebrity_Name_Required = "Celebrity name is required.";
    public const string Celebrity_Name_Min_Length = "Name must be at least 2 characters long.";
    public const string Birth_Date_Required = "Date of birth is required.";
    public const string Birth_Date_Invalid = "BirthDate must be a valid date.";
    public const string Birth_Date_Must_Be_In_Range = "Date of birth must be between {0:dd.MM.yyyy} and {1:dd.MM.yyyy}.";
    public const string Gender_Required = "Gender is required.";
    public const string Gender_Invalid = "Gender must be either male, female, or unknown.";
    public const string Role_Required = "Role is required.";
    public const string Role_Min_Lenght = "Role must be at least 3 characters long.";
    public const string Image_Required = "Image url is required.";
}
