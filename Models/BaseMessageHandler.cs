using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Models
{
    /// <summary>
    /// Handler genérico base para mensagens
    /// </summary>
    /// <typeparam name="T">Tipo da mensagem a ser processada</typeparam>
    public abstract class BaseMessageHandler<T> : IMessageHandler<T> where T : class
    {
        protected readonly ILogger Logger;

        protected BaseMessageHandler(ILogger logger)
        {
            Logger = logger;
        }

        /// <summary>
        /// Processa uma mensagem recebida
        /// </summary>
        /// <param name="message">Mensagem recebida</param>
        /// <returns>Task representando o processamento assíncrono</returns>
        public async Task HandleAsync(T message)
        {
            try
            {
                Logger.LogInformation($"Iniciando processamento: {GetMessageDescription(message)}");
                
                await ProcessMessageAsync(message);
                
                Logger.LogInformation($"Processamento concluído: {GetMessageDescription(message)}");
            }
            catch (System.Exception ex)
            {
                Logger.LogError(ex, $"Erro ao processar mensagem: {GetMessageDescription(message)}");
                throw;
            }
        }

        /// <summary>
        /// Processa a mensagem específica - deve ser implementado pelas classes derivadas
        /// </summary>
        /// <param name="message">Mensagem a ser processada</param>
        /// <returns>Task representando o processamento assíncrono</returns>
        protected abstract Task ProcessMessageAsync(T message);

        /// <summary>
        /// Obtém uma descrição da mensagem para logging
        /// </summary>
        /// <param name="message">Mensagem</param>
        /// <returns>Descrição da mensagem</returns>
        protected virtual string GetMessageDescription(T message)
        {
            return message.ToString() ?? typeof(T).Name;
        }
    }
}
