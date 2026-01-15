using Microsoft.AspNetCore.Mvc;
using PaymentGateway.Application.UseCases;
using Stripe;

namespace PaymentGateway.WebAPI.Webhooks;

[ApiController]
[Route("api/[controller]")]
public class WebhookController : ControllerBase
{
    private readonly ProcessWebhookEventUseCase _processWebhookUseCase;
    private readonly string _webhookSecret;
    private readonly ILogger<WebhookController> _logger;

    public WebhookController(
        ProcessWebhookEventUseCase processWebhookUseCase,
        IConfiguration configuration,
        ILogger<WebhookController> logger)
    {
        _processWebhookUseCase = processWebhookUseCase;
        _webhookSecret = configuration["Stripe:WebhookSecret"] ?? throw new ArgumentNullException("Stripe:WebhookSecret not configured");
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> HandleStripeEvent()
    {
        var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();

        try
        {
            var signatureHeader = Request.Headers["Stripe-Signature"].ToString();

            // Valida a assinatura do Stripe
            var stripeEvent = EventUtility.ConstructEvent(
                json,
                signatureHeader,
                _webhookSecret
            );

            _logger.LogInformation("Webhook event received: {EventType} - {EventId}",
                stripeEvent.Type, stripeEvent.Id);

            // Processa apenas os eventos que nos interessam
            if (stripeEvent.Type == "payment_intent.succeeded" ||
                stripeEvent.Type == "payment_intent.payment_failed")
            {
                var paymentIntent = stripeEvent.Data.Object as PaymentIntent;

                if (paymentIntent != null)
                {
                    await _processWebhookUseCase.ExecuteAsync(stripeEvent.Type, paymentIntent.Id);
                    _logger.LogInformation("Payment {PaymentIntentId} processed with status: {EventType}",
                        paymentIntent.Id, stripeEvent.Type);
                }
            }
            else
            {
                _logger.LogInformation("Unhandled event type: {EventType}", stripeEvent.Type);
            }

            return Ok();
        }
        catch (StripeException ex)
        {
            _logger.LogError(ex, "Stripe webhook signature validation failed");
            return BadRequest();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing webhook event");
            return StatusCode(500);
        }
    }
}
