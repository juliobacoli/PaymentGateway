using PaymentGateway.Application.Interfaces;
using PaymentGateway.Application.UseCases;
using PaymentGateway.Domain.Interfaces;
using PaymentGateway.Infrastructure.Repositories;
using PaymentGateway.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Stripe configuration
var stripeSecretKey = builder.Configuration["Stripe:SecretKey"];

// Dependency Injection
builder.Services.AddSingleton<IPaymentRepository, InMemoryPaymentRepository>();
builder.Services.AddSingleton<IPaymentGatewayService>(sp => new StripePaymentGatewayService(stripeSecretKey));
builder.Services.AddScoped<CreatePaymentUseCase>();
builder.Services.AddScoped<GetPaymentStatusUseCase>();
builder.Services.AddScoped<ProcessWebhookEventUseCase>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();

// Torna Program acessível para testes de integração
public partial class Program { }
