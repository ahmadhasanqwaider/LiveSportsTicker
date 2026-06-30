namespace LiveSportsTicker.Models;

public class MatchScore
{
    public string HomeTeam { get; set; } = string.Empty;
    public string AwayTeam { get; set; } = string.Empty;
    public int HomeGoals { get; set; }
    public int AwayGoals { get; set; }
    public int Minute { get; set; }
}