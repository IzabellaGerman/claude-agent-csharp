using Anthropic;
using Anthropic.Models.Messages;
public class Program
{
  public static async Task Main(string[] args)
  {
    string? anthropicKey = Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY");

    if (string.IsNullOrWhiteSpace(anthropicKey))
    {
      Console.WriteLine("Set ANTHROPIC_API_KEY and run again");
      Environment.Exit(1);
    }

    Console.WriteLine("Key found");

    AnthropicClient client = new();

    MessageCreateParams parameters = new()
    {
      MaxTokens = 1024,
      Messages = [new UserMessageParam { Content = "In one sentence: what is an AI agent?" }],
      Model = Model.ClaudeHaiku5_5,
    };

    var response = await client.Messages.Create(parameters);
    foreach (var block in response.Content)
    {
      if (block.TryPickText(out var textBlock))
      {
        Console.WriteLine($"Text: {textBlock.Text}");
      }
      Console.WriteLine($"Stop reason: {response.StopReason}");
      Console.WriteLine($"Tokens: in {response.Usage.InputTokens}, out {response.Usage.OutputTokens}");
    }
    Console.WriteLine("-----------");

    string currentFolder = ".";
    Console.WriteLine($"{GetStringOfFiles(currentFolder)}");

    currentFolder = @"C:\nope";
    Console.WriteLine($"{GetStringOfFiles(currentFolder)}");

    currentFolder = @"C:\!files\Test folder";
    Console.WriteLine($"{GetStringOfFiles(currentFolder)}");
  }

  public static string GetStringOfFiles(string path)
  {
    if (!Directory.Exists(path))
    {
      return "Wrong path";
    }

    string[] filesPath = Directory.GetFiles(path);

    if (filesPath.Length == 0)
    {
      return "Folder is empty";
    }

    return string.Join(", ", filesPath.Select(n => Path.GetFileName(n)));

  }
}