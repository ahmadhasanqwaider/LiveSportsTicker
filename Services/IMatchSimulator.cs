using LiveSportsTicker.Models;

namespace LiveSportsTicker.Services;

public interface IMatchSimulator
{
    IAsyncEnumerable<MatchEvent> GetEventStream(CancellationToken cancellationToken);
    MatchScore GetCurrentScore();
    IEnumerable<MatchEvent> GetRecentEvents(int count = 20);
    double CalculateWinProbability(string team); 
}