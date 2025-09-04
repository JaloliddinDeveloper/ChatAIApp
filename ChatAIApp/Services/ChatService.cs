using ChatAIApp.Brokers.Storages;
using ChatAIApp.Models;
using Microsoft.EntityFrameworkCore;
using OpenAI;
using OpenAI.Chat;
using System.Linq;
using System.Threading.Tasks;

namespace ChatAIApp.Services
{
    public class ChatService : IChatService
    {
        private readonly StorageBroker storageBroker;
        private readonly OpenAIClient openAI;

        public ChatService(StorageBroker storageBroker, OpenAIClient openAI)
        {
            this.storageBroker = storageBroker;
            this.openAI = openAI;
        }

        //public async Task<string> GetResponseAsync(string userId, string message)
        //{
        //    // Foydalanuvchining so‘nggi 20 xabarini olish
        //    var history = await storageBroker.ChatMessages
        //        .Where(m => m.UserId == userId)
        //        .OrderBy(m => m.CreatedAt)
        //        .Select(m => $"User: {m.Message}\nAI: {m.Response}")
        //        .ToListAsync();

        //    var contextText = string.Join("\n", history.TakeLast(20));
        //    var prompt = contextText + $"\nUser: {message}\nAI:";

        //    // AI javobi olish (rasmiy SDK bilan)
        //    var chatResponse = await openAI.ChatCompletions.CreateCompletionAsync(new ChatCompletionCreateRequest
        //    {
        //        Model = Models.Gpt3_5Turbo, // GPT-3.5 modelini ishlatamiz
        //        Messages =
        //        {
        //            new ChatMessage("system", "Siz foydalanuvchi bilan doimiy suhbat qiladigan AI botsiz."),
        //            new ChatMessage("user", prompt)
        //        },
        //        MaxTokens = 300
        //    });

        //    string aiResponse = chatResponse.Choices.First().Message.Content.Trim();

        //    // Bazaga saqlash
        //    var chatMessage = new ChatMessage
        //    {
        //        UserId = userId,
        //        Message = message,
        //        Response = aiResponse
        //    };

        //    storageBroker.ChatMessages.Add(chatMessage);
        //    await storageBroker.SaveChangesAsync();

        //    return aiResponse;
        //}
    }
}
