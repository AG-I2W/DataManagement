namespace DataManagement.Desktop.Services;

public class ValidationSettings
{
    public int MinPasswordLength { get; set; } = 6;
    public bool RequireUppercase { get; set; } = false;
    public bool RequireSpecialChar { get; set; } = false;
    public string EmailRegexPattern { get; set; } = @"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$";
}