// See https://aka.ms/new-console-template for more information
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Models;
using Produtor;

// Carregar variáveis do .env
DotNetEnv.Env.Load();

// Configurar o HostBuilder com Configuration
var host = Host.CreateDefaultBuilder(args)
	.ConfigureAppConfiguration((context, config) =>
	{
		config.SetBasePath(Directory.GetCurrentDirectory())
			  .AddJsonFile("appSettings.json", optional: false, reloadOnChange: true)
			  .AddEnvironmentVariables();
	})
	.ConfigureServices((context, services) =>
	{
		// Obter configuração do RabbitMQ do appSettings.json
		var rabbitMQConfig = context.Configuration.GetSection("RabbitMQ").Get<RabbitMQConfig>();

		services.AddMassTransit(x =>
		{
			// Registrar o consumer para receber respostas
			x.AddConsumer<RespostaConsumer>();

			x.UsingRabbitMq((context, cfg) =>
			{
				cfg.Host(rabbitMQConfig.Host, (ushort)rabbitMQConfig.Port, rabbitMQConfig.VirtualHost, h =>
				{
					h.Username(rabbitMQConfig.Username);
					h.Password(rabbitMQConfig.Password);
				});

				// Configurar endpoint para receber respostas
				cfg.ReceiveEndpoint("resposta_queue", e =>
				{
					e.ConfigureConsumer<RespostaConsumer>(context);
				});
			});
		});

		// Registrar a implementação única usando MessageFramework como Singleton
		services.AddSingleton<MessageFramework>();
		services.AddSingleton<IMessageBroker>(provider => provider.GetRequiredService<MessageFramework>());
		services.AddSingleton<IMessagingService>(provider => provider.GetRequiredService<MessageFramework>());
	})
	.Build();

var serviceProvider = host.Services;

// Obter o serviço de mensageria genérico
var messagingService = serviceProvider.GetRequiredService<IMessagingService>();
var messageBroker = serviceProvider.GetRequiredService<IMessageBroker>();

// Iniciar o serviço de mensageria
await messagingService.StartAsync();

var logger = serviceProvider.GetRequiredService<ILogger<Program>>();
logger.LogInformation("Produtor iniciado - enviando todas as mensagens e aguardando respostas independentes...");

const int MAXIMO_ITENS_ENVIO = 5; // Reduzido para teste

try
{
	int numeroCorrente = 0;
	var guid = Guid.NewGuid().ToString();

	// FASE 1: Enviar todas as mensagens rapidamente
	logger.LogInformation("📤 FASE 1: Enviando todas as mensagens...");
	
	while (numeroCorrente <= MAXIMO_ITENS_ENVIO)
	{
		var mensagem = new Mensagem
		{
			Texto = $"Item {numeroCorrente} mensagem {guid}",
		};

		logger.LogInformation($"   📨 Enviando mensagem {numeroCorrente}: {mensagem.Texto}");
		
		// Enviar mensagem usando a abstração genérica
		await messageBroker.PublishAsync(mensagem);
		
		numeroCorrente++;
		
		// Pequena pausa entre envios
		await Task.Delay(200);
	}

	logger.LogInformation($"✅ FASE 1 CONCLUÍDA: {numeroCorrente} mensagens enviadas!");
	logger.LogInformation("⏳ FASE 2: Aguardando respostas do consumidor (independentes)...\n");

	// FASE 2: Aguardar indefinidamente para receber respostas
	await host.WaitForShutdownAsync();
}
finally
{
	await messagingService.StopAsync();
	if (host is IAsyncDisposable asyncDisposable)
	{
		await asyncDisposable.DisposeAsync();
	}
	else if (host is IDisposable disposable)
	{
		disposable.Dispose();
	}
}