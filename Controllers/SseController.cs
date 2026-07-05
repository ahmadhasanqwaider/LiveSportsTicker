using LiveSportsTicker.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace LiveSportsTicker.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SseController : ControllerBase
{
    private readonly IMatchSimulator _matchSimulator;

    public SseController(IMatchSimulator matchSimulator)
    {
        _matchSimulator = matchSimulator;
    }

    [HttpGet("scorefeed")]
    public async Task GetScoreFeed(CancellationToken cancellationToken)
    {
        Response.Headers.Append("Content-Type", "text/event-stream");
        Response.Headers.Append("Cache-Control", "no-cache");
        Response.Headers.Append("Connection", "keep-alive");

        // إرسال الحالة الأولية
        var score = _matchSimulator.GetCurrentScore();
        var initialState = new { type = "InitialState", score };
        await Response.WriteAsync($"data: {JsonSerializer.Serialize(initialState)}\n\n");
        await Response.Body.FlushAsync();

        // إرسال الأحداث الأخيرة
        var recentEvents = _matchSimulator.GetRecentEvents(20);
        foreach (var evt in recentEvents)
        {
            await Response.WriteAsync($"data: {JsonSerializer.Serialize(evt)}\n\n");
            await Response.Body.FlushAsync();
        }

        // التدفق المستمر
        await foreach (var evt in _matchSimulator.GetEventStream(cancellationToken))
        {
            var homeProb = _matchSimulator.CalculateWinProbability("Home");
            var awayProb = _matchSimulator.CalculateWinProbability("Away");

            var evtWithProb = new
            {
                evt.Id,
                Type = evt.Type,
                Team = evt.Team,
                Player = evt.Player,
                Minute = evt.Minute,
                Timestamp = evt.Timestamp,
                WinProbability = new { Home = homeProb, Away = awayProb }
            };

            var json = JsonSerializer.Serialize(evtWithProb);
            await Response.WriteAsync($"data: {json}\n\n");
            await Response.Body.FlushAsync();
        }
    }
}