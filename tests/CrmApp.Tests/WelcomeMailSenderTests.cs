namespace CrmApp.Tests;

public class WelcomeMailSenderTests
{
    [Fact]
    public void Send_writes_welcome_message_for_customer()
    {
        var output = new StringWriter();
        var sender = new WelcomeMailSender(output);
        var customer = new Customer { Name = "Anna", Email = "anna@example.test" };

        sender.Send(customer);

        Assert.Equal(
            "Skickar mejl till anna@example.test: Välkommen Anna" + Environment.NewLine,
            output.ToString());
    }
}
