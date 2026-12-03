public class Program
{
  public static void Main(string[] args)
  {
    string? anthropicKey = Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY");

    if (string.IsNullOrWhiteSpace(anthropicKey))
    {
      Console.WriteLine("Set ANTHROPIC_API_KEY and run again");
      Environment.Exit(1);
    }

    Console.WriteLine("Key found");



  }
}