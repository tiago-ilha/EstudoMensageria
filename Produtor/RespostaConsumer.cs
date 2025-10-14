using MassTransit;
using Microsoft.Extensions.Logging;
using Models;

namespace Produtor;

public class RespostaConsumer : BaseMessageHandler<MensagemResposta>, IConsumer<MensagemResposta>
{
	private static int _contadorRespostas = 0;

	public RespostaConsumer(ILogger<RespostaConsumer> logger) : base(logger)
	{
	}

	public async Task Consume(ConsumeContext<MensagemResposta> context)
	{
		await HandleAsync(context.Message);
	}

	protected override async Task ProcessMessageAsync(MensagemResposta resposta)
	{
		_contadorRespostas++;

		Logger.LogInformation($"📨 RESPOSTA #{_contadorRespostas}: '{resposta.MensagemOriginal}' | Status: {resposta.Status} | Duração: {resposta.TempoProcessamento.DuracaoTotal.TotalMilliseconds:F0}ms | Thread: {resposta.Estatisticas.ThreadId}");

		await Task.CompletedTask;
	}

	protected override string GetMessageDescription(MensagemResposta message)
	{
		return message.MensagemOriginal;
	}
}
