namespace JusticalLeagueWeb.Data;

public static class ApplicationRoles
{
    public const string Victim = "Victim";
    public const string Family = "Family";
    public const string Lawyer = "Lawyer";
    public const string Admin = "Admin";

    public static readonly string[] All = [Victim, Family, Lawyer, Admin];
}