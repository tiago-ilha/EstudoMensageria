// See https://aka.ms/new-console-template for more information
using Consumidor;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Models;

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
			// Registrar o consumer
			x.AddConsumer<MensagemConsumer>();

			x.UsingRabbitMq((context, cfg) =>
			{
				cfg.Host(rabbitMQConfig.Host, (ushort)rabbitMQConfig.Port, rabbitMQConfig.VirtualHost, h =>
				{
					h.Username(rabbitMQConfig.Username);
					h.Password(rabbitMQConfig.Password);
				});

				cfg.ReceiveEndpoint("hello_queue", e =>
				{
					e.ConfigureConsumer<MensagemConsumer>(context);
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

// Iniciar o host para garantir que o MassTransit esteja pronto
await host.StartAsync();

// Obter e iniciar o serviço de mensageria
var messagingService = serviceProvider.GetRequiredService<IMessagingService>();
await messagingService.StartAsync();

var logger = serviceProvider.GetRequiredService<ILogger<Program>>();
logger.LogInformation("Consumidor iniciado e aguardando mensagens...");

// Manter o aplicativo em execução para continuar recebendo mensagens
await host.WaitForShutdownAsync();
