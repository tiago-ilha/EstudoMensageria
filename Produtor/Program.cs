// See https://aka.ms/new-console-template for more information
using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Produtor;
using Produtor.Models;

Console.WriteLine("Hello, World!");

// Carregar variáveis do .env
DotNetEnv.Env.Load();

// Configuração do serviço
var services = new ServiceCollection();

// Configurar as opções do RabbitMQ lendo das variáveis de ambiente
var rabbitMQConfig = new RabbitMQConfig
{
    Host = Environment.GetEnvironmentVariable("RABBITMQ_HOST") ?? "localhost",
    Port = int.TryParse(Environment.GetEnvironmentVariable("RABBITMQ_PORT"), out var port) ? port : 5672,
    Username = Environment.GetEnvironmentVariable("RABBITMQ_USERNAME") ?? "guest",
    Password = Environment.GetEnvironmentVariable("RABBITMQ_PASSWORD") ?? "guest",
    VirtualHost = Environment.GetEnvironmentVariable("RABBITMQ_VIRTUALHOST") ?? "/"
};

services.AddMassTransit(x =>
{
    x.SetKebabCaseEndpointNameFormatter();

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(rabbitMQConfig.Host, (ushort)rabbitMQConfig.Port, rabbitMQConfig.VirtualHost, h =>
        {
            h.Username(rabbitMQConfig.Username);
            h.Password(rabbitMQConfig.Password);
        });
        
        cfg.ConfigureEndpoints(context);
    });
});

var serviceProvider = services.BuildServiceProvider();

// Obter o endpoint para publicar mensagens
var publishEndpoint = serviceProvider.GetRequiredService<IPublishEndpoint>();

// Iniciar o bus
var busControl = serviceProvider.GetRequiredService<IBusControl>();
await busControl.StartAsync();

try
{
    int numeroCorrente = 0;
    const int MAXIMO_ITENS_ENVIO = 30000;

    while (numeroCorrente != MAXIMO_ITENS_ENVIO)
    {
        // var mensagem = $"Item mensagem {numeroCorrente}";
        var mensagem = new Mensagem
        {
            Texto = $"Item mensagem {numeroCorrente}",
        };

        Console.WriteLine(mensagem.Texto);

        // Aqui você pode publicar mensagens usando publishEndpoint.Publish()
        await publishEndpoint.Publish(mensagem);

        numeroCorrente++;
    }
}
finally
{
    await busControl.StopAsync();
    serviceProvider.Dispose();
}