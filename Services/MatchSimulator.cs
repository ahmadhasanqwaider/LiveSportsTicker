using LiveSportsTicker.Models;
using System.Runtime.CompilerServices;

namespace LiveSportsTicker.Services;

public class MatchSimulator : IMatchSimulator
{
    private readonly Random _random = new();
    private MatchScore _score;
    private int _minute;
    private int _eventCounter;
    private readonly List<MatchEvent> _recentEvents = new();
    private readonly int _maxEvents = 50;

    public MatchSimulator()
    {
        _score = new MatchScore
        {
            HomeTeam = "Real Madrid",
            AwayTeam = "Barcelona",
            HomeGoals = 0,
            AwayGoals = 0,
            Minute = 0
        };
        _minute = 0;
        _eventCounter = 0;
    }

    public MatchScore GetCurrentScore() => _score;

    public IEnumerable<MatchEvent> GetRecentEvents(int count = 20)
    {
        return _recentEvents.TakeLast(count).Reverse();
    }

    public async IAsyncEnumerable<MatchEvent> GetEventStream([EnumeratorCancellation] CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            await Task.Delay(2000, cancellationToken);
            _minute++;

            // إعادة تعيين المباراة بعد الدقيقة 90
            if (_minute > 90)
            {
                _minute = 0;
                _score.HomeGoals = 0;
                _score.AwayGoals = 0;
                _eventCounter = 0;
                _recentEvents.Clear();
            }

            _score.Minute = _minute;

            if (_random.NextDouble() < 0.3)
            {
                var eventType = GenerateEventType();
                var team = _random.Next(0, 2) == 0 ? "Home" : "Away";

                if (eventType == "Goal")
                {
                    if (team == "Home")
                        _score.HomeGoals++;
                    else
                        _score.AwayGoals++;
                }

                var evt = new MatchEvent
                {
                    Id = ++_eventCounter,
                    Type = eventType,
                    Team = team,
                    Player = GeneratePlayer(team),
                    Minute = _minute,
                    Timestamp = DateTime.Now
                };

                _recentEvents.Add(evt);
                if (_recentEvents.Count > _maxEvents)
                    _recentEvents.RemoveAt(0);

                yield return evt;
            }
            else
            {
                yield return new MatchEvent
                {
                    Id = ++_eventCounter,
                    Type = "MinuteUpdate",
                    Team = "",
                    Player = "",
                    Minute = _minute,
                    Timestamp = DateTime.Now
                };
            }
        }
    }

    private string GenerateEventType()
    {
        var types = new[] { "Goal", "Goal", "YellowCard", "Substitution", "Goal" };
        return types[_random.Next(types.Length)];
    }

    private string GeneratePlayer(string team)
    {
        var players = team == "Home"
            ? new[] { "Modric", "Vinicius", "Bellingham", "Rodrygo", "Valverde" }
            : new[] { "Lewandowski", "Pedri", "Gavi", "Raphinha", "Yamal" };
        return players[_random.Next(players.Length)];
    }

    public double CalculateWinProbability(string team)
    {
        if (_minute == 0) return 0.5;

        var homeGoals = _score.HomeGoals;
        var awayGoals = _score.AwayGoals;
        var remainingMinutes = 90 - _minute;
        var totalGoals = homeGoals + awayGoals;

        // متوسط الأهداف في المباراة (تقريباً 2.5 هدف لكل مباراة)
        var avgGoalsPerMatch = 2.5;
        var expectedRemainingGoals = (remainingMinutes / 90.0) * avgGoalsPerMatch;

        // احتمالية تسجيل كل فريق بناءً على الأداء الحالي
        var homeScoringRate = totalGoals > 0 ? (double)homeGoals / totalGoals : 0.5;
        var awayScoringRate = totalGoals > 0 ? (double)awayGoals / totalGoals : 0.5;

        // إضافة عامل الوقت
        var timeFactor = remainingMinutes / 90.0;

        // حساب الاحتمال النهائي
        double homeProbability;
        if (homeGoals == awayGoals)
        {
            // تعادل: الاحتمال متساوي مع ميل بسيط للأداء
            homeProbability = 0.5 + (homeScoringRate - 0.5) * timeFactor * 0.3;
        }
        else if (homeGoals > awayGoals)
        {
            var lead = homeGoals - awayGoals;
            homeProbability = 0.6 + (lead * 0.1) - (timeFactor * 0.1);
        }
        else
        {
            var lead = awayGoals - homeGoals;
            homeProbability = 0.4 - (lead * 0.1) + (timeFactor * 0.1);
        }

        // التأكد من أن الاحتمال بين 0 و 1
        homeProbability = Math.Max(0.05, Math.Min(0.95, homeProbability));

        return team == "Home" ? homeProbability : 1 - homeProbability;
    }
}