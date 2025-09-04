using ChatAIApp.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using OpenAI;
internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllersWithViews();

        var openAiKey = builder.Configuration["OpenAI:ApiKey"];
        var openAiClient = new OpenAIClient(new OpenAIAuthentication(openAiKey));
        builder.Services.AddSingleton(openAiClient);
        builder.Services.AddScoped<IChatService, ChatService>();
        var app = builder.Build();

        app.MapControllerRoute(
            name: "def",
            pattern: "{controller=Home}/{action=Index}/{id?}");

        app.Run();
    }
}