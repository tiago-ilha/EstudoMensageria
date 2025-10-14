using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using MassTransit;

namespace Models
{
    /// <summary>
    /// Classe única para implementação de qualquer framework de mensageria.
    /// Vem com implementação padrão do RabbitMQ usando MassTransit.
    /// Para outros frameworks, sobrescreva os métodos virtuais.
    /// </summary>
    public class MessageFramework : IMessageBroker, IMessagingService
    {
        protected readonly ILogger Logger;
        protected bool IsStarted { get; private set; }

        // Dependências do RabbitMQ (MassTransit)
        private readonly IPublishEndpoint? _publishEndpoint;
        private readonly IBusControl? _busControl;

        protected MessageFramework(ILogger logger)
        {
            Logger = logger;
        }

        // Construtor específico para RabbitMQ
        public MessageFramework(
            IPublishEndpoint publishEndpoint,
            IBusControl busControl,
            ILogger<MessageFramework> logger)
        {
            _publishEndpoint = publishEndpoint;
            _busControl = busControl;
            Logger = logger;
        }

        #region IMessageBroker Implementation

        public async Task PublishAsync<T>(T message) where T : class
        {
            if (!IsStarted)
            {
                throw new InvalidOperationException("Framework de mensageria não foi iniciado. Chame StartAsync() primeiro.");
            }

            try
            {
                await PublishMessageInternalAsync(message);
                Logger.LogDebug($"Mensagem publicada com sucesso: {typeof(T).Name}");
            }
            catch (System.Exception ex)
            {
                Logger.LogError(ex, $"Erro ao publicar mensagem do tipo {typeof(T).Name}");
                throw;
            }
        }

        #endregion

        #region IMessagingService Implementation

        public async Task StartAsync()
        {
            if (IsStarted)
            {
                Logger.LogWarning("Framework de mensageria já está iniciado");
                return;
            }

            try
            {
                await StartFrameworkAsync();
                IsStarted = true;
                Logger.LogInformation($"Framework de mensageria {GetFrameworkName()} iniciado com sucesso");
            }
            catch (System.Exception ex)
            {
                Logger.LogError(ex, $"Erro ao iniciar framework de mensageria {GetFrameworkName()}");
                throw;
            }
        }

        public async Task StopAsync()
        {
            if (!IsStarted)
            {
                Logger.LogWarning("Framework de mensageria não está iniciado");
                return;
            }

            try
            {
                await StopFrameworkAsync();
                IsStarted = false;
                Logger.LogInformation($"Framework de mensageria {GetFrameworkName()} parado com sucesso");
            }
            catch (System.Exception ex)
            {
                Logger.LogError(ex, $"Erro ao parar framework de mensageria {GetFrameworkName()}");
                throw;
            }
        }

        #endregion

        #region Virtual Methods - Implementação padrão do RabbitMQ, pode ser sobrescrita

        /// <summary>
        /// Implementação padrão para RabbitMQ usando MassTransit.
        /// Sobrescreva este método para outros frameworks.
        /// </summary>
        protected virtual async Task PublishMessageInternalAsync<T>(T message) where T : class
        {
            if (_publishEndpoint == null)
            {
                throw new InvalidOperationException("IPublishEndpoint não foi configurado. Use o construtor específico do RabbitMQ.");
            }
            
            await _publishEndpoint.Publish(message);
        }

        /// <summary>
        /// Implementação padrão para RabbitMQ usando MassTransit.
        /// Sobrescreva este método para outros frameworks.
        /// </summary>
        protected virtual async Task StartFrameworkAsync()
        {
            if (_busControl == null)
            {
                throw new InvalidOperationException("IBusControl não foi configurado. Use o construtor específico do RabbitMQ.");
            }
            
            await _busControl.StartAsync();
        }

        /// <summary>
        /// Implementação padrão para RabbitMQ usando MassTransit.
        /// Sobrescreva este método para outros frameworks.
        /// </summary>
        protected virtual async Task StopFrameworkAsync()
        {
            if (_busControl == null)
            {
                throw new InvalidOperationException("IBusControl não foi configurado. Use o construtor específico do RabbitMQ.");
            }
            
            await _busControl.StopAsync();
        }

        /// <summary>
        /// Nome padrão do framework (RabbitMQ).
        /// Sobrescreva este método para outros frameworks.
        /// </summary>
        protected virtual string GetFrameworkName()
        {
            return "RabbitMQ (MassTransit)";
        }

        #endregion
    }
}