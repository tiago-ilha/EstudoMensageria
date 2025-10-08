using MassTransit;
using Microsoft.Extensions.Logging;
using Models;

namespace Consumidor;

public class MensagemConsumer : IConsumer<Mensagem>
{
	private readonly ILogger<MensagemConsumer> _logger;

	public MensagemConsumer(ILogger<MensagemConsumer> logger)
	{
		_logger = logger;
	}

	public async Task Consume(ConsumeContext<Mensagem> context)
	{
		var mensagem = context.Message;

		_logger.LogInformation("Mensagem recebida: {Texto}", mensagem.Texto);

		// Simular processamento da mensagem
		await Task.Delay(100);

		_logger.LogInformation("Mensagem processada com sucesso: {Texto}", mensagem.Texto);

		// Aqui você pode adicionar lógica de negócio específica
		// Por exemplo: salvar no banco de dados, chamar APIs externas, etc.
	}
}
