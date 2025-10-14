using MassTransit;
using Microsoft.Extensions.Logging;
using Models;

namespace Consumidor;

public class MensagemConsumer : BaseMessageHandler<Mensagem>, IConsumer<Mensagem>
{
	private readonly IMessageBroker _messageBroker;
	private static int _totalMensagensProcessadas = 0;
	private static int _mensagensProcessadasHoje = 0;
	private static readonly DateTime _inicioDia = DateTime.Today;

	public MensagemConsumer(ILogger<MensagemConsumer> logger, IMessageBroker messageBroker) 
		: base(logger)
	{
		_messageBroker = messageBroker;
	}

	public async Task Consume(ConsumeContext<Mensagem> context)
	{
		await HandleAsync(context.Message);
	}

	protected override async Task ProcessMessageAsync(Mensagem mensagem)
	{
		var inicioProcessamento = DateTime.Now;
		var threadId = Thread.CurrentThread.ManagedThreadId;

		// Simular processamento da mensagem
		var inicioSimulacao = DateTime.Now;
		await Task.Delay(3000);
		var fimSimulacao = DateTime.Now;

		// Atualizar estatísticas
		_totalMensagensProcessadas++;
		if (DateTime.Now.Date == _inicioDia.Date)
		{
			_mensagensProcessadasHoje++;
		}

		var fimProcessamento = DateTime.Now;
		var duracaoTotal = fimProcessamento - inicioProcessamento;
		var tempoSimulacao = fimSimulacao - inicioSimulacao;

		Logger.LogInformation($"Mensagem processada com sucesso: {threadId} {mensagem.Texto}");

		// Criar objeto complexo de resposta
		var resposta = new MensagemResposta
		{
			MensagemOriginal = mensagem.Texto,
			Status = "Processado com sucesso",
			DataProcessamento = fimProcessamento,
			Detalhes = $"Processado na thread {threadId}",
			
			TempoProcessamento = new TempoProcessamento
			{
				InicioProcessamento = inicioProcessamento,
				FimProcessamento = fimProcessamento,
				DuracaoTotal = duracaoTotal,
				TempoSimulacao = tempoSimulacao,
				TempoResposta = fimProcessamento - inicioSimulacao
			},
			
			InformacoesSistema = new InformacoesSistema
			{
				NomeMaquina = Environment.MachineName,
				UsuarioSistema = Environment.UserName,
				VersaoDotNet = Environment.Version.ToString(),
				ProcessadorId = Environment.ProcessorCount,
				MemoriaUsada = GC.GetTotalMemory(false),
				SistemaOperacional = Environment.OSVersion.ToString()
			},
			
			Estatisticas = new EstatisticasProcessamento
			{
				TotalMensagensProcessadas = _totalMensagensProcessadas,
				MensagensProcessadasHoje = _mensagensProcessadasHoje,
				TaxaSucesso = 100.0,
				ThreadId = threadId,
				StatusThread = Thread.CurrentThread.IsAlive ? "Ativa" : "Inativa",
				MetricasCustomizadas = new Dictionary<string, object>
				{
					{ "TamanhoMensagem", mensagem.Texto.Length },
					{ "Prioridade", "Normal" },
					{ "TipoProcessamento", "Simulado" },
					{ "VersaoConsumer", "1.0.0" }
				}
			},
			
			LogsProcessamento = new List<string>
			{
				$"[{inicioProcessamento:HH:mm:ss.fff}] Iniciando processamento",
				$"[{inicioSimulacao:HH:mm:ss.fff}] Simulando processamento (3s)",
				$"[{fimSimulacao:HH:mm:ss.fff}] Simulação concluída",
				$"[{fimProcessamento:HH:mm:ss.fff}] Processamento finalizado"
			}
		};

		// Enviar resposta de volta para o produtor usando a abstração genérica
		await _messageBroker.PublishAsync(resposta);
		Logger.LogInformation($"Resposta complexa enviada para o produtor: {resposta.Status}");
	}

	protected override string GetMessageDescription(Mensagem message)
	{
		return message.Texto;
	}
}
