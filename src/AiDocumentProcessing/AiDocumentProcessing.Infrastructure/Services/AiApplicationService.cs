using System.ClientModel;
using AiDocumentProcessing.Application.Services;
using AiDocumentProcessing.Application.Services.Interfaces;
using OpenAI;
using OpenAI.Chat;
using OpenAI.Embeddings;

namespace AiDocumentProcessing.Infrastructure.Services;

public class AiApplicationService(AiConfiguration aiConfiguration) : IAiApplicationService
{
    public async Task<string> GetResponseAsync(string prompt)
    {
        var chatClient = GetChatClient();

        var message = new UserChatMessage(prompt);
        var chatResult = await chatClient.CompleteChatAsync([message]);
        return chatResult.Value.Content.First().Text!;
    }

    public async Task<string> GetResponseAsync(PromptDto dto)
    {
        var chatClient = GetChatClient();

        ChatMessage[] messages =
        [
            new SystemChatMessage(dto.SystemPrompt),
            new UserChatMessage(dto.UserPrompt)
        ];

        var chatResult = await chatClient.CompleteChatAsync(messages);
        return string.Concat(chatResult.Value.Content.Select(part => part.Text));
    }

    public async Task<float[]> GetEmbeddingsAsync(string input)
    {
        var options = new OpenAIClientOptions { Endpoint = new Uri(aiConfiguration.BaseUrl) };
        var embeddingClient = new EmbeddingClient(
            model: aiConfiguration.EmbeddingModel,
            credential: new ApiKeyCredential(aiConfiguration.ApiKey),
            options: options
        );

        var referenceChatResult = await embeddingClient.GenerateEmbeddingAsync(input);
        return referenceChatResult.Value.ToFloats().ToArray();
    }


    private ChatClient GetChatClient()
    {
        var options = new OpenAIClientOptions { Endpoint = new Uri(aiConfiguration.BaseUrl) };
        var chatClient = new ChatClient(
            model: aiConfiguration.ChatModel,
            credential: new ApiKeyCredential(aiConfiguration.ApiKey),
            options: options
        );
        return chatClient;
    }
}