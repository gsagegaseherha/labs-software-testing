namespace Task3;

public class NotificationService
{
    private readonly IMailer _mailer;

    // 2. Class NotificationService with a dependency on IMailer
    public NotificationService(IMailer mailer)
    {
        _mailer = mailer;
    }

    public void Notify(string message)
    {
        _mailer.Send(message);
    }
}
