namespace Task1;

// TimeService визначає частину доби за місцевим часом.
public class TimeService
{
    public string GetTimeOfDay(TimeOnly time)
    {
        return time.Hour switch
        {
            >= 5 and < 12 => "morning",
            >= 12 and < 18 => "afternoon",
            >= 18 and < 22 => "evening",
            _ => "night"
        };
    }
}
