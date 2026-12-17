using ConsoleDungeon.Application.Game;
using ConsoleDungeon.Application.Interfaces;
using ConsoleDungeon.Domain.Models;
using ConsoleDungeon.Infrastructure.Services;
using ConsoleDungeon.Presentation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

// Build the host and configure services container
var host = Host.CreateDefaultBuilder(args)
            .ConfigureServices((context, services) =>
            {
                // Register services to be available throughout the application
                services.AddSingleton<Player>();
                services.AddSingleton<IGameUI, ConsoleGameUI>();
                services.AddSingleton<IDungeonLoader, DungeonLoader>();
                services.AddTransient<ISaveService, SaveService>();
                services.AddTransient<Introduction>();
                services.AddTransient<Encounters>();
                services.AddTransient<GameEngine>();
            })
            .Build();

// Resolve the GameEngine from the container and start the game
try
{
    var gameEngine = host.Services.GetRequiredService<GameEngine>();
    gameEngine.Run();
}
catch (Exception ex) when (ex is FileNotFoundException or InvalidDataException or System.Text.Json.JsonException)
{
    // Missing or broken files in the Data folder
    Console.WriteLine($"Could not load the game data: {ex.Message}");
    Console.WriteLine("Make sure the Data folder sits next to the game executable.");
}
