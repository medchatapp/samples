using ExternalBotSample.Models.Events;
using ExternalBotSample.Services;
using ExternalBotSample.Utilities;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace ExternalBotSample.Controllers;

/// <summary>
/// Provides endpoints for handling Medchat webhook verification and event processing.
/// </summary>
[ApiController]
[Route("[controller]")]
public class WebhookController(MockServiceBus serviceBus, MedchatConfiguration medchatConfiguration, ILogger<WebhookController> logger) : ControllerBase
{
    /// <summary>
    /// Before Medchat will send events to your webhook, the webhook must be verified. This endpoint proves that your
    /// webhook has access to the secret key used to sign the challenge code.
    /// </summary>
    /// <param name="challengeCode">A unique challenge code to be used in computing a verification response.</param>
    /// <returns>An object with the result of the challenge response computation.</returns>
    [HttpGet]
    public IActionResult HandleWebhookVerificationRequest([FromQuery] string challengeCode)
    {
        var challengeResponse = HmacUtilities.Sign(challengeCode, medchatConfiguration.WebhookSecret);

        return Ok(new
        {
            challengeCode,
            challengeResponse
        });
    }

    /// <summary>
    /// Handles incoming webhook events and queues items for background processing.
    /// This method performs initial validation, queues background processing, and returns immediately with a 200 response.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> HandleWebhookAsync()
    {
        using var reader = new StreamReader(Request.Body, Encoding.UTF8);
        var requestBody = await reader.ReadToEndAsync();

        logger.LogInformation("Received webhook event: {RequestBody}", requestBody);

        // Step 1: Validate the request signature
        if (!ValidateRequestSignature(requestBody))
        {
            logger.LogWarning("Failed to validate request signature.");
            return Unauthorized("Invalid signature");
        }
        logger.LogInformation("Webhook signature validation succeeded.");

        // Step 2: Deserialize and validate the request body using polymorphic base class
        var webhookEvent = JsonSerializer.Deserialize<MedchatWebhookEvent>(requestBody);
        if (webhookEvent == null)
        {
            logger.LogWarning("Failed to deserialize the event payload.");
            return BadRequest("Invalid request body");
        }
        logger.LogInformation("Webhook payload deserialization succeeded.");

        // Step 3: Queue the event for background processing
        logger.LogInformation("Queuing event for background processing...");
        serviceBus.QueueEvent(webhookEvent);

        // Step 4: Return 200 immediately
        return Ok(new
        {
            message = $"{webhookEvent.Type} event received and queued for processing",
            timestamp = DateTime.UtcNow
        });
    }

    private bool ValidateRequestSignature(string requestBody)
    {
        var dateHeader = Request.Headers.Date.SingleOrDefault();
        if (!DateTimeOffset.TryParse(dateHeader, out var requestDate))
            return false;

        var providedSignature = Request.Headers["x-medchat-signature-sha256"].SingleOrDefault();
        if (string.IsNullOrEmpty(providedSignature))
            return false;

        var computedSignature = ComputeSignature(Request.Method, Request.GetEncodedPathAndQuery(), requestDate, requestBody, medchatConfiguration.WebhookSecret);
        return string.Equals(providedSignature, computedSignature, StringComparison.Ordinal);
    }

    private static string ComputeSignature(string requestMethod, string requestPathAndQuery,
        DateTimeOffset requestDate, string requestBody, string webhookSecret)
    {
        var stringToSign = new StringBuilder();
        stringToSign.Append($"{requestMethod.ToUpper()}\n"); // e.g. POST\n
        stringToSign.Append($"{requestPathAndQuery}\n"); // e.g. /webhook?foo=bar\n
        stringToSign.Append($"{requestDate.ToUnixTimeSeconds()}\n"); // e.g. 1605888000\n

        var requestBodyBytes = Encoding.UTF8.GetBytes(requestBody);

        using var md5 = MD5.Create();
        var md5Bytes = md5.ComputeHash(requestBodyBytes);
        var md5Hash = Convert.ToBase64String(md5Bytes);
        stringToSign.Append($"{md5Hash}"); // e.g. N3qBVCHS42o41ff4Q/FIeg==

        return HmacUtilities.Sign(stringToSign.ToString(), webhookSecret); // e.g. JLfji1ARdL/lXs7npq+DnpiPXfBRXUfUu6+CPpPEPoM=
    }
}