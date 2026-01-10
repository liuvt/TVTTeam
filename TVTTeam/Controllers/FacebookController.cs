using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using TVTTeam.Libraries.Models;

namespace TVTTeam.Controllers;

[ApiController]
[Route("webhook/fb-message")]
public class FacebookController : ControllerBase
{

    private const string VERIFY_TOKEN = "fb_verify_tvtteam2025";
    private const string FB_APP_SECRET = "2642e6b8b2d7ae851e1633739c2fd1a5";

    private readonly ILogger<FacebookController> logger;
    private readonly IConfiguration config;

    public FacebookController(
        ILogger<FacebookController> _logger,
        IConfiguration _config)
    {
        this.logger = _logger;
        this.config = _config;
    }

    // GET: Verify webhook
    [HttpGet]
    public IActionResult Verify(
        [FromQuery(Name = "hub.mode")] string mode,
        [FromQuery(Name = "hub.verify_token")] string token,
        [FromQuery(Name = "hub.challenge")] string challenge)
    {
        //var verifyToken = config["Facebook:VerifyToken"];

        if (mode == "subscribe" && token == VERIFY_TOKEN)
            return Ok(challenge);

        return Unauthorized();
    }

    // POST: Receive message
    [HttpPost]
    public async Task<IActionResult> Receive()
    {
        using var reader = new StreamReader(Request.Body);
        var body = await reader.ReadToEndAsync();

        var signature = Request.Headers["X-Hub-Signature-256"].FirstOrDefault();
        //var appSecret = config["Facebook:AppSecret"];

        if (!VerifySignature(body, signature, FB_APP_SECRET))
        {
            logger.LogWarning("Invalid Facebook signature");
            return Unauthorized();
        }

        var data = JsonSerializer.Deserialize<FacebookWebhookRequest>(
            body,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        if (data?.Entry == null)
            return Ok();

        foreach (var entry in data.Entry)
        {
            foreach (var messaging in entry.Messaging)
            {
                if (messaging.Message?.Text != null)
                {
                    var senderId = messaging.Sender.Id;
                    var text = messaging.Message.Text;

                    logger.LogInformation($"FB message from {senderId}: {text}");

                    await SendMessage(senderId, "Chào bạn 👋 mình đã nhận được tin nhắn!");
                }
            }
        }

        return Ok();
    }

    private async Task SendMessage(string recipientId, string text)
    {
        var pageToken = config["Facebook:PageAccessToken"];
        var url = $"https://graph.facebook.com/v24.0/me/messages?access_token={pageToken}";

        var payload = new
        {
            recipient = new { id = recipientId },
            message = new { text }
        };

        using var client = new HttpClient();
        var response = await client.PostAsJsonAsync(url, payload);

        var result = await response.Content.ReadAsStringAsync();
        logger.LogInformation(result);
    }

    private static bool VerifySignature(string payload, string signatureHeader, string appSecret)
    {
        if (string.IsNullOrEmpty(signatureHeader))
            return false;

        var signature = signatureHeader.Replace("sha256=", "");

        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(appSecret));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
        var hashString = BitConverter.ToString(hash).Replace("-", "").ToLower();

        return hashString == signature;
    }
}