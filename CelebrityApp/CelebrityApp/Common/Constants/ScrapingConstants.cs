namespace CelebrityApp.Common.Constants;

public static class ScrapingConstants
{
    public const string Script_Next_Data = "//script[@id='__NEXT_DATA__']";
    public const string Celebrity_Profile_Url = "https://www.imdb.com/name/{0}/";
    public const string Birth_Date_Xpath = "//div[@data-testid='birth-and-death-birthdate']";
    public const string Span_Xpath = ".//span";

    //LOGGING MESSAGES
    public const string Not_Found_Next_Data = "Could not find __NEXT_DATA__ script tag.";
    public const string Saved_Celebrities = "Saved {0} celebrities to JSON files";
    public const string Error_Saving_Celebrities = "Error occurred while saving scraped data";
    public static string Error_Extracting_Celebrity_Info = "Error extracting celebrity info";
}
