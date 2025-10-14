using System.Threading.Tasks;

namespace Models
{
    /// <summary>
    /// Interface genérica para gerenciamento do serviço de mensageria
    /// </summary>
    public interface IMessagingService
    {
        /// <summary>
        /// Inicia o serviço de mensageria
        /// </summary>
        /// <returns>Task representando a inicialização assíncrona</returns>
        Task StartAsync();

        /// <summary>
        /// Para o serviço de mensageria
        /// </summary>
        /// <returns>Task representando a parada assíncrona</returns>
        Task StopAsync();
    }
}