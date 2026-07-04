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
        try
        {
            Response.Headers.Append("Content-Type", "text/event-stream");
            Response.Headers.Append("Cache-Control", "no-cache");
            Response.Headers.Append("Connection", "keep-alive");

            // إرسال الحالة الأولية
            try
            {
                var score = _matchSimulator.GetCurrentScore();

                var initialState = new
                {
                    type = "InitialState",
                    score
                };

                await Response.WriteAsync(
                    $"data: {JsonSerializer.Serialize(initialState)}\n\n",
                    CancellationToken.None);

                await Response.Body.FlushAsync(CancellationToken.None);
            }
            catch (TaskCanceledException)
            {
                return;
            }
            catch (OperationCanceledException)
            {
                return;
            }

            // إرسال آخر الأحداث
            try
            {
                var recentEvents = _matchSimulator.GetRecentEvents(20);

                foreach (var evt in recentEvents)
                {
                    if (cancellationToken.IsCancellationRequested)
                        return;

                    try
                    {
                        await Response.WriteAsync(
                            $"data: {JsonSerializer.Serialize(evt)}\n\n",
                            CancellationToken.None);

                        await Response.Body.FlushAsync(CancellationToken.None);
                    }
                    catch (TaskCanceledException)
                    {
                        return;
                    }
                    catch (OperationCanceledException)
                    {
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"خطأ في إرسال الأحداث السابقة: {ex.Message}");
            }

            // البث المباشر
            try
            {
                await foreach (var evt in _matchSimulator.GetEventStream(cancellationToken))
                {
                    if (cancellationToken.IsCancellationRequested)
                        return;

                    try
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
                            CancellationToken.None);

                        await Response.Body.FlushAsync(CancellationToken.None);
                    }
                    catch (TaskCanceledException)
                    {
                        return;
                    }
                    catch (OperationCanceledException)
                    {
                        return;
                    }
                }
            }
            catch (TaskCanceledException)
            {
                // تم قطع الاتصال من جانب العميل - إنهاء الاتصال بشكل طبيعي
            }
            catch (OperationCanceledException)
            {
                // تم إلغاء العملية - إنهاء الاتصال بشكل طبيعي
            }
            catch (Exception ex)
            {
                // معالجة الأخطاء الأخرى
                Console.WriteLine($"خطأ في بث الأحداث: {ex.Message}");
                Console.WriteLine($"تفاصيل الخطأ: {ex.StackTrace}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"خطأ عام في GetScoreFeed: {ex.Message}");
        }
    }
}