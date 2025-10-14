using System.Threading.Tasks;

namespace Models
{
    /// <summary>
    /// Interface genérica para consumo de mensagens
    /// </summary>
    /// <typeparam name="T">Tipo da mensagem a ser consumida</typeparam>
    public interface IMessageHandler<T> where T : class
    {
        /// <summary>
        /// Processa uma mensagem recebida
        /// </summary>
        /// <param name="message">Mensagem recebida</param>
        /// <returns>Task representando o processamento assíncrono</returns>
        Task HandleAsync(T message);
    }
}
