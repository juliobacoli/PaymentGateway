using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using PaymentGateway.Application.Interfaces;
using PaymentGateway.Domain.Interfaces;
using PaymentGateway.Infrastructure.Repositories;
using PaymentGateway.Infrastructure.Services;

namespace PaymentGateway.IntegrationTests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remove serviços existentes se necessário
            // (para testes, vamos usar os mesmos do Program.cs)

            // Aqui você pode substituir serviços por versões de teste
            // Por exemplo: usar banco de teste, mock do Stripe, etc.

            // Para InMemory, vamos usar o próprio repositório já configurado
            // que está como Singleton no Program.cs

            // Para Stripe, podemos usar a chave de teste que já está no appsettings.json
        });

        builder.UseEnvironment("Development");
    }
}
