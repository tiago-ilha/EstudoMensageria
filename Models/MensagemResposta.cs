namespace Models
{
	public class MensagemResposta
	{
		public string MensagemOriginal { get; set; } = string.Empty;
		public string Status { get; set; } = string.Empty;
		public DateTime DataProcessamento { get; set; }
		public string Detalhes { get; set; } = string.Empty;
		
		// Informações adicionais do processamento
		public TempoProcessamento TempoProcessamento { get; set; } = new();
		public InformacoesSistema InformacoesSistema { get; set; } = new();
		public EstatisticasProcessamento Estatisticas { get; set; } = new();
		public List<string> LogsProcessamento { get; set; } = new();
	}

	public class TempoProcessamento
	{
		public DateTime InicioProcessamento { get; set; } = DateTime.Now;
		public DateTime FimProcessamento { get; set; } = DateTime.Now;
		public TimeSpan DuracaoTotal { get; set; } = TimeSpan.Zero;
		public TimeSpan TempoSimulacao { get; set; } = TimeSpan.Zero;
		public TimeSpan TempoResposta { get; set; } = TimeSpan.Zero;
	}

	public class InformacoesSistema
	{
		public string NomeMaquina { get; set; } = Environment.MachineName;
		public string UsuarioSistema { get; set; } = Environment.UserName;
		public string VersaoDotNet { get; set; } = Environment.Version.ToString();
		public int ProcessadorId { get; set; } = Environment.ProcessorCount;
		public long MemoriaUsada { get; set; } = GC.GetTotalMemory(false);
		public string SistemaOperacional { get; set; } = Environment.OSVersion.ToString();
	}

	public class EstatisticasProcessamento
	{
		public int TotalMensagensProcessadas { get; set; }
		public int MensagensProcessadasHoje { get; set; }
		public double TaxaSucesso { get; set; }
		public int ThreadId { get; set; }
		public string StatusThread { get; set; } = "Ativa";
		public Dictionary<string, object> MetricasCustomizadas { get; set; } = new();
	}
}
