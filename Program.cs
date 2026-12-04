using Anthropic;
using Anthropic.Models.Messages;
using System.Text.Json;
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

    List<MessageParam> messages =
        [
           new UserMessageParam { Content = "What files are in the current folder?" }
        ];


    const int maxIterations = 10;

    for (int i = 1; i <= maxIterations; i++)
    {
      MessageCreateParams parameters = new()
      {
        MaxTokens = 1024,
        Messages = messages,
        Model = Model.ClaudeHaiku5_5,
        Tools =
            [
              new Tool
      {
        Name = "list_files",
      Description = "Lists the files in a directory on the local machine. Returns only file names (not their contents), separated by commas. Does not include subdirectories. Use this when the user asks what files are in a folder.",
      InputSchema = new InputSchema
      {
        Properties = new Dictionary<string, JsonElement>
        {
            ["path"] = JsonSerializer.SerializeToElement(new
             {
               type = "string",
               description = "Absolute or relative path to the directory, for example \"C:\\Projects\" or \".\"."
              })
          },
          Required = ["path"]
         }
        }
            ]
      };

      var response = await client.Messages.Create(parameters);
      Console.WriteLine($"--- Step {i}: stop reason = {response.StopReason}");

      var assistantContent = new List<ContentBlockParam>(); // what the model said
      var toolResults = new List<ContentBlockParam>();      // what the tools returned

      foreach (var block in response.Content)
      {
        if (block.TryPickText(out var textBlock))
        {
          Console.WriteLine($"Text: {textBlock.Text}");
          assistantContent.Add(new TextBlockParam { Text = textBlock.Text });
        }
        else if (block.TryPickToolUse(out var toolUse))
        {
          JsonElement pathElement = toolUse.Input["path"];
          string? path = pathElement.GetString();
          Console.WriteLine($"Model wants: {toolUse.Name}(\"{path}\")");

          var toolResult = GetStringOfFiles(path!);
          Console.WriteLine($"Tool result: {toolResult}");

          assistantContent.Add(new ToolUseBlockParam { ID = toolUse.ID, Name = toolUse.Name, Input = toolUse.Input });
          toolResults.Add(new ToolResultBlockParam { ToolUseID = toolUse.ID, Content = toolResult });
        }
      }

      // always add the model's reply to the history
      messages.Add(new AssistantMessageParam { Content = assistantContent });

      // the model answered with text → the agent is done
      if (response.StopReason?.Value() != StopReason.ToolUse)
      {
        break;
      }

      // otherwise send tool results back and loop again
      messages.Add(new UserMessageParam { Content = toolResults });
    }

    Console.WriteLine("-----------");

    //string currentFolder = ".";
    //Console.WriteLine($"{GetStringOfFiles(currentFolder)}");

    //currentFolder = @"C:\nope";
    //Console.WriteLine($"{GetStringOfFiles(currentFolder)}");

    //currentFolder = @"C:\!files\Test folder";
    //Console.WriteLine($"{GetStringOfFiles(currentFolder)}");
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