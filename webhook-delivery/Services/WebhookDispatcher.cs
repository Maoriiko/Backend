using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using WebhookSystem.Data;
using WebhookSystem.Models;

namespace WebhookSystem.Services;

public class WebhookDispatcher(AppDbContext db, IHttpClientFactory httpFactory, ILogger<WebhookDispatcher> logger)
{
    public async Task DispatchAsync(string eventType, object payload)
    {
        var json = JsonSerializer.Serialize(payload);
        var endpoints = await db.Endpoints
            .Where(e => e.IsActive && (e.Events == "*" || e.Events.Contains(eventType)))
            .ToListAsync();

        var tasks = endpoints.Select(ep => DeliverAsync(ep, eventType, json));
        await Task.WhenAll(tasks);
    }

    private async Task DeliverAsync(WebhookEndpoint endpoint, string eventType, string json, int attempt = 1)
    {
        var log = new DeliveryLog { EndpointId = endpoint.Id, EventType = eventType, Payload = json, Attempts = attempt };
        try
        {
            var client = httpFactory.CreateClient();
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var signature = Sign(json, endpoint.Secret);
            client.DefaultRequestHeaders.Add("X-Webhook-Signature", $"sha256={signature}");
            client.DefaultRequestHeaders.Add("X-Event-Type", eventType);

            var response = await client.PostAsync(endpoint.Url, content);
            log.ResponseCode = (int)response.StatusCode;
            log.ResponseBody = await response.Content.ReadAsStringAsync();
            log.Success = response.IsSuccessStatusCode;

            if (!log.Success && attempt < 3)
            {
                await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempt)));
                await DeliverAsync(endpoint, eventType, json, attempt + 1);
                return;
            }
        }
        catch (Exception ex)
        {
            log.ErrorMessage = ex.Message;
            log.Success = false;
            logger.LogError(ex, "Webhook delivery failed to {Url}", endpoint.Url);
        }
        db.DeliveryLogs.Add(log);
        await db.SaveChangesAsync();
    }

    private static string Sign(string payload, string secret)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        return Convert.ToHexString(hmac.ComputeHash(Encoding.UTF8.GetBytes(payload))).ToLower();
    }
}
