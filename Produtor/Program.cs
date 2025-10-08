// See https://aka.ms/new-console-template for more information
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Models;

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
	})
	.Build();

var serviceProvider = host.Services;

//// Exemplo de como acessar outras configurações do appSettings.json
//var configuration = serviceProvider.GetRequiredService<IConfiguration>();

//// Acessar ConnectionStrings
//var rabbitMQConnectionString = configuration.GetConnectionString("RabbitMq");
//Console.WriteLine($"Connection String: {rabbitMQConnectionString}");

//// Acessar seção MessageBroker
//var messageBrokerHost = configuration["MessageBroker:Host"];
//var messageBrokerUser = configuration["MessageBroker:User"];
//var messageBrokerPassword = configuration["MessageBroker:Password"];

//Console.WriteLine($"MessageBroker Host: {messageBrokerHost}");
//Console.WriteLine($"MessageBroker User: {messageBrokerUser}");

// Obter o endpoint para publicar mensagens
var publishEndpoint = serviceProvider.GetRequiredService<IPublishEndpoint>();

// Iniciar o bus
var busControl = serviceProvider.GetRequiredService<IBusControl>();
await busControl.StartAsync();

const int MAXIMO_ITENS_ENVIO = 30000;

try
{
	int numeroCorrente = 0;

	while (numeroCorrente <= MAXIMO_ITENS_ENVIO)
	{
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
	//await busControl.StopAsync();
	//serviceProvider.Dispose();
	await busControl.StopAsync();
	if (host is IAsyncDisposable asyncDisposable)
	{
		await asyncDisposable.DisposeAsync();
	}
	else if (host is IDisposable disposable)
	{
		disposable.Dispose();
	}
}