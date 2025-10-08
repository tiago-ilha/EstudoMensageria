# Estudo de Mensageria com RabbitMQ + MassTransit

Este projeto demonstra o uso de RabbitMQ com MassTransit para comunicação assíncrona entre aplicações .NET.

## Estrutura do Projeto

- **Models**: Contém as classes de modelo compartilhadas (`Mensagem`, `RabbitMQConfig`)
- **Produtor**: Aplicação que envia mensagens para o RabbitMQ
- **Consumidor**: Aplicação que recebe e processa mensagens do RabbitMQ

## Como Executar

### Pré-requisitos

- .NET 9.0
- RabbitMQ Server rodando localmente (porta 5672)

### Executar o Consumidor

```bash
cd Consumidor
dotnet run
```

### Executar o Produtor

```bash
cd Produtor
dotnet run
```

## Funcionamento

1. O **Consumidor** inicia e fica aguardando mensagens na fila
2. O **Produtor** envia mensagens do tipo `Mensagem` para o RabbitMQ
3. O **Consumidor** recebe e processa as mensagens automaticamente
4. As mensagens são logadas no console do consumidor

## Configuração

A configuração do RabbitMQ está no arquivo `appSettings.json` de cada projeto:

```json
{
  "RabbitMQ": {
    "Host": "localhost",
    "Port": 5672,
    "Username": "guest",
    "Password": "guest",
    "VirtualHost": "/"
  }
}
```

## Docker Compose

Para facilitar o desenvolvimento, você pode usar o Docker Compose para subir o RabbitMQ:

```bash
docker-compose up -d
```

Isso irá subir o RabbitMQ na porta 5672 com as credenciais padrão (guest/guest).
