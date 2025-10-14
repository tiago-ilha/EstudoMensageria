# 🐰 **Implementação RabbitMQ Nativo**

## 📋 **Visão Geral**

Esta implementação utiliza a biblioteca oficial `RabbitMQ.Client` diretamente, oferecendo controle total sobre a configuração e comportamento do RabbitMQ, além da implementação MassTransit já existente.

## 🔧 **Componentes da Implementação RabbitMQ Nativo**

### **1. Classes Principais**

- **`RabbitMQMessagePublisher`**: Publisher usando RabbitMQ.Client
- **`RabbitMQMessagingService`**: Serviço de mensageria RabbitMQ nativo
- **`RabbitMQMessageConsumer<T>`**: Consumer base para RabbitMQ nativo
- **`RabbitMQMensagemConsumer`**: Consumer específico para Mensagem
- **`RabbitMQRespostaConsumer`**: Consumer específico para MensagemResposta

### **2. Configuração**

- **`RabbitMQConfiguration`**: Configuração específica do RabbitMQ
- **`RabbitMQServiceCollectionExtensions`**: Extensões para DI

## 🚀 **Como Usar RabbitMQ Nativo**

### **Passo 1: Configurar Dependências**

```csharp
// No Program.cs
services.AddRabbitMQNative(configuration);
```

### **Passo 2: Registrar Consumers**

```csharp
// Registrar consumers específicos
services.AddScoped<RabbitMQMensagemConsumer>();
services.AddScoped<RabbitMQRespostaConsumer>();
```

### **Passo 3: Iniciar Serviços**

```csharp
var messagingService = serviceProvider.GetRequiredService<RabbitMQMessagingService>();
var mensagemConsumer = serviceProvider.GetRequiredService<RabbitMQMensagemConsumer>();

await messagingService.StartAsync();
mensagemConsumer.StartConsuming();
```

## ⚙️ **Configuração Avançada**

### **Configuração via appsettings.json**

```json
{
  "RabbitMQ": {
    "Host": "localhost",
    "Port": 5672,
    "Username": "guest",
    "Password": "guest",
    "VirtualHost": "/",
    "ConnectionTimeout": 30000,
    "RequestedHeartbeat": 60,
    "AutomaticRecoveryEnabled": true,
    "NetworkRecoveryInterval": 5000
  }
}
```

### **Configuração Programática**

```csharp
services.AddRabbitMQNative(config =>
{
    config.Host = "rabbitmq-server";
    config.Port = 5672;
    config.Username = "admin";
    config.Password = "password";
    config.VirtualHost = "/production";
    config.AutomaticRecoveryEnabled = true;
});
```

## 🔄 **Comparação: MassTransit vs RabbitMQ Nativo**

| Aspecto | MassTransit | RabbitMQ Nativo |
|---------|-------------|-----------------|
| **Complexidade** | Alta abstração | Controle direto |
| **Configuração** | Automática | Manual |
| **Performance** | Boa | Excelente |
| **Flexibilidade** | Limitada | Total |
| **Manutenção** | Fácil | Complexa |
| **Recursos** | Muitos | Básicos |

## 🎯 **Vantagens do RabbitMQ Nativo**

### **1. Controle Total**
- Configuração granular de conexões
- Controle preciso de QoS
- Gerenciamento manual de acknowledgments
- Configuração customizada de exchanges e queues

### **2. Performance Superior**
- Menos overhead de abstração
- Controle direto sobre serialização
- Otimizações específicas do RabbitMQ
- Menor uso de memória

### **3. Flexibilidade**
- Suporte a todos os recursos do RabbitMQ
- Configuração customizada de routing
- Implementação de padrões específicos
- Integração com ferramentas de monitoramento

## 🔧 **Recursos Avançados**

### **1. QoS (Quality of Service)**
```csharp
// Configurar QoS para processar uma mensagem por vez
channel.BasicQos(prefetchSize: 0, prefetchCount: 1, global: false);
```

### **2. Persistência de Mensagens**
```csharp
var properties = _channel.CreateBasicProperties();
properties.Persistent = true; // Garantir persistência
```

### **3. Recuperação Automática**
```csharp
var factory = new ConnectionFactory
{
    AutomaticRecoveryEnabled = true,
    NetworkRecoveryInterval = TimeSpan.FromSeconds(5)
};
```

### **4. Dead Letter Queues**
```csharp
var args = new Dictionary<string, object>
{
    { "x-dead-letter-exchange", "dlx" },
    { "x-dead-letter-routing-key", "error" }
};
channel.QueueDeclare("main-queue", durable: true, exclusive: false, autoDelete: false, arguments: args);
```

## 📊 **Monitoramento e Métricas**

### **1. Logs Detalhados**
```csharp
Logger.LogInformation($"Mensagem processada via RabbitMQ nativo: {threadId} {mensagem.Texto}");
```

### **2. Métricas Customizadas**
```csharp
MetricasCustomizadas = new Dictionary<string, object>
{
    { "Framework", "RabbitMQ.Client" },
    { "VersaoConsumer", "2.0.0" },
    { "TipoProcessamento", "RabbitMQ Nativo" }
}
```

## 🚀 **Exemplos de Uso**

### **Consumidor RabbitMQ Nativo**
```csharp
// Ver arquivo: Consumidor/ProgramRabbitMQNative.cs
var mensagemConsumer = serviceProvider.GetRequiredService<RabbitMQMensagemConsumer>();
mensagemConsumer.StartConsuming();
```

### **Produtor RabbitMQ Nativo**
```csharp
// Ver arquivo: Produtor/ProgramRabbitMQNative.cs
var producerService = serviceProvider.GetRequiredService<ProducerMessagingService>();
await producerService.PublishMessageAsync(mensagem);
```

## 🔄 **Troca Entre Implementações**

### **Para usar RabbitMQ Nativo:**
```csharp
// Trocar de:
services.AddScoped<IMessagePublisher, MassTransitMessagePublisher>();

// Para:
services.AddRabbitMQNative(configuration);
// Isso automaticamente registra RabbitMQMessagePublisher
```

### **Para usar MassTransit:**
```csharp
// Trocar de:
services.AddRabbitMQNative(configuration);

// Para:
services.AddScoped<IMessagePublisher, MassTransitMessagePublisher>();
services.AddScoped<IMessagingService, MassTransitMessagingService>();
```

## 📚 **Arquivos de Exemplo**

- **`Consumidor/ProgramRabbitMQNative.cs`**: Exemplo completo do consumidor
- **`Produtor/ProgramRabbitMQNative.cs`**: Exemplo completo do produtor
- **`appSettingsRabbitMQNative.json`**: Configuração específica

## 🎯 **Quando Usar Cada Implementação**

### **Use MassTransit quando:**
- Precisar de abstração alta
- Quiser configuração automática
- Desenvolver rapidamente
- Usar recursos avançados do MassTransit

### **Use RabbitMQ Nativo quando:**
- Precisar de controle total
- Otimizar performance
- Implementar recursos específicos do RabbitMQ
- Ter configuração granular

## 🔧 **Próximos Passos**

1. **Implementar Dead Letter Queues**
2. **Adicionar métricas detalhadas**
3. **Implementar retry policies**
4. **Adicionar health checks**
5. **Criar testes de performance**

Esta implementação oferece o melhor dos dois mundos: a flexibilidade do RabbitMQ nativo com a abstração da nossa arquitetura, permitindo escolher a melhor abordagem para cada cenário.
