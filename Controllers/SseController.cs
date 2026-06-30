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

        var initialState = new
        {
            type = "InitialState",
            score
        };

        await Response.WriteAsync(
            $"data: {JsonSerializer.Serialize(initialState)}\n\n",
            cancellationToken);

        await Response.Body.FlushAsync(cancellationToken);

        // إرسال آخر الأحداث
        var recentEvents = _matchSimulator.GetRecentEvents(20);

        foreach (var evt in recentEvents)
        {
            await Response.WriteAsync(
                $"data: {JsonSerializer.Serialize(evt)}\n\n",
                cancellationToken);

            await Response.Body.FlushAsync(cancellationToken);
        }

        // البث المباشر
        await foreach (var evt in _matchSimulator.GetEventStream(cancellationToken))
        {
            var currentScore = _matchSimulator.GetCurrentScore();

            var evtWithProb = new
            {
                evt.Id,
                evt.Type,
                evt.Team,
                evt.Player,
                evt.Minute,

                Score = currentScore,

                evt.Timestamp,

                WinProbability = new
                {
                    Home = _matchSimulator.CalculateWinProbability("Home"),
                    Away = _matchSimulator.CalculateWinProbability("Away")
                }
            };

            var json = JsonSerializer.Serialize(evtWithProb);

            await Response.WriteAsync(
                $"data: {json}\n\n",
                cancellationToken);

            await Response.Body.FlushAsync(cancellationToken);
        }
    }
}