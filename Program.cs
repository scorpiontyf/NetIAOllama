using Microsoft.Extensions.AI;
using OllamaSharp;

IChatClient clientChat = new OllamaApiClient(new Uri("http://localhost:11434/"), "phi3:mini");

List<ChatMessage> historicoChat = new();

Console.WriteLine("Digite 'sair' para encerrar");
Console.WriteLine();

while (true)
{
    Console.WriteLine("Você: ");
    var entradaUsuario = Console.ReadLine();

    if (entradaUsuario?.ToLower() == "sair")
        break;

    if (string.IsNullOrEmpty(entradaUsuario))
        continue;

    historicoChat.Add(new ChatMessage(ChatRole.User, entradaUsuario));

    Console.WriteLine("Assistente: ");
    string respostaAssistente = "";

    await foreach(var atualizacao in clientChat.GetStreamingResponseAsync(historicoChat))
    {
        respostaAssistente += atualizacao.Text;
    }

    Console.WriteLine(respostaAssistente);

    historicoChat.Add(new ChatMessage(ChatRole.Assistant, respostaAssistente));
    Console.WriteLine();
    Console.WriteLine();
}

