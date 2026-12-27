namespace Task1;

// GreetingService uses TimeService to return a message like “Good morning”.
public class GreetingService(TimeService timeService)
{
    public string GetGreeting(TimeOnly time)
    {
        return $"Good {timeService.GetTimeOfDay(time)}";
    }
}
