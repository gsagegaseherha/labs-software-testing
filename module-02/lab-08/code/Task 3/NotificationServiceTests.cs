using Moq;
using NUnit.Framework;

namespace Task3;

public class NotificationServiceTests
{
    // Using Moq to verify that the email sender is called once
    [Test]
    public void Notify_ShouldSendMessageExactlyOnce()
    {
        // Arrange — передаємо сервісу імітацію поштового відправника
        var mailer = new Mock<IMailer>();
        var service = new NotificationService(mailer.Object);
        const string message = "Hello!";

        // Act — надсилаємо сповіщення
        service.Notify(message);

        // Assert — перевіряємо текст і виключаємо додаткові виклики
        mailer.Verify(m => m.Send(message), Times.Once());
        mailer.VerifyNoOtherCalls();
    }
}
