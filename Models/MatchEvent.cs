namespace LiveSportsTicker.Models;

public class MatchEvent
{
    public int Id { get; set; }
    public string Type { get; set; } = string.Empty; // "Goal", "YellowCard", "RedCard", "Substitution", "MinuteUpdate"
    public string Team { get; set; } = string.Empty; // "Home" or "Away"
    public string Player { get; set; } = string.Empty;
    public int Minute { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.Now;
}