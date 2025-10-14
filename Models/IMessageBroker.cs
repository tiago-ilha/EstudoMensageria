using System.Threading.Tasks;

namespace Models
{
    /// <summary>
    /// Interface genérica para publicação de mensagens
    /// </summary>
    public interface IMessageBroker
    {
        /// <summary>
        /// Publica uma mensagem de forma assíncrona
        /// </summary>
        /// <typeparam name="T">Tipo da mensagem</typeparam>
        /// <param name="message">Mensagem a ser publicada</param>
        /// <returns>Task representando a operação assíncrona</returns>
        Task PublishAsync<T>(T message) where T : class;
    }
}
