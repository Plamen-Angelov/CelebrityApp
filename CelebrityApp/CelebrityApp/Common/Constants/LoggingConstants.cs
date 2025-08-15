namespace CelebrityApp.Common.Constants;

public static class LoggingConstants
{
    //ERRORS
    public const string Error_Retrieving_Celebrities = "Error retrieving celebrities";
    public const string Error_Retrieving_Celebritiy = "Error retrieving celebrity with id {0}";
    public const string Error_Updating_Celebritiy = "Error updating celebrity with id {0}";
    public const string Error_Deleting_Celebritiy = "Error deleting celebrity with id {0}";
    public const string Error_Resetting_Data = "Error resetting data";
    public const string Error_Scrap = "Error during manual scrape";
    public const string Error_Reading_Celebrity_Data = "Error reading celebrities data";
    public const string Error_Reseting_Data = "Error resetting data";
    public const string Error_Saving_Celebrityta = "Error saving celebrity";

    public const string Not_Found_Backup_Data = "No backup data found to reset from";
    public const string Not_Found_Backup_File = "Backup file not found, cannot reset";
    public const string Not_Found_Data_File_Return_Empty = "Data file not found, returning empty list";
    public const string Not_Found_Data_File = "Data file not found";
    public const string Not_Found_Celebrity = "Celebrity with id {0} not found";

    public const string Invalid_Date_Format = "Invalid date format";
    public const string Update_Celebrity_Invalid_Date = "Error updating celebrity. Invalid date format.";

    //INFORMATION
    public static string Scraping_Initiated = "Manual scrape initiated";
    public static string Successful_Scrap = "Successfully scraped {0} celebrities";
    public static string Successfully_Retrieved_Celebrities = "Retrieved {0} celebrities";
    public static string Successfully_Updated_Celebrity = "Updated celebrity with id {0}";
    public static string Successfully_Deleted_Celebrity = "Deleted celebrity with id {0}";
    public static string Succesfully_Reset_Data = "Data reset to original state";
}
