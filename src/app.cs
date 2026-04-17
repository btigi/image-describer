#:package OllamaSharp@5.4.25
#:package Microsoft.Extensions.Configuration@*
#:package Microsoft.Extensions.Configuration.Json@*
#:package Microsoft.Extensions.Configuration.Binder@*
#:property PublishAot=false

using System.Configuration;
using Microsoft.Extensions.Configuration;
using OllamaSharp;

if (args.Length == 0 || string.IsNullOrWhiteSpace(args[0]))
{
    Console.Error.WriteLine("Usage: dotnet app.cs <path-to-image>");
    Environment.Exit(1);
}

var config = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

var url = config["OllamaUrl"] ?? throw new ArgumentNullException("OllamaUrl");
var model = config["Model"] ?? throw new ArgumentNullException("Model");
var prompt = config["Prompt"] ?? throw new ArgumentNullException("Prompt");

var imagePath = args[0];
var imageBytes = await File.ReadAllBytesAsync(imagePath);

var ollama = new OllamaApiClient(url, model);
var chat = new Chat(ollama);

await foreach (var token in chat.SendAsync(prompt, [imageBytes]))
{ 
    Console.Write(token);
}