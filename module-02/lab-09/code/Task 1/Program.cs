namespace Task1;

// 1. Create a simple .NET console app with two interacting classes.
public static class Program
{
    public static void Main()
    {
        Run(TimeOnly.FromDateTime(DateTime.Now), Console.Out);
    }

    public static void Run(TimeOnly time, TextWriter output)
    {
        var timeService = new TimeService();
        var greetingService = new GreetingService(timeService);
        output.WriteLine(greetingService.GetGreeting(time));
    }
}
