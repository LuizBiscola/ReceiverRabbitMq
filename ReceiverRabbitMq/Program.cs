using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

//abrindo conexão e canal com o servidor RabbitMQ
var factory = new ConnectionFactory() { HostName = "localhost" };
using var connecttion = await factory.CreateConnectionAsync();
using var channel = await connecttion.CreateChannelAsync();

await channel.QueueDeclareAsync(queue: "HelloWorld", durable: true, exclusive: false, autoDelete: false, arguments: null);

Console.WriteLine(" Aguardadndo por mensagens");

var consumer = new AsyncEventingBasicConsumer(channel);
consumer.ReceivedAsync += (model, ea) =>
{
    var body = ea.Body.ToArray();
    var message = Encoding.UTF8.GetString(body);
    Console.WriteLine(" Mensagem Recebida: {0}", message);
    return Task.CompletedTask;
};

await channel.BasicConsumeAsync(queue: "HelloWorld", autoAck: true, consumer: consumer);

Console.WriteLine(" Pressione qualquer tecla para sair.");
Console.ReadLine();


