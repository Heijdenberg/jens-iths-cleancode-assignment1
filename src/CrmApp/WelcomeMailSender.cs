namespace CrmApp;

public class WelcomeMailSender(TextWriter output)
{
    private readonly TextWriter _output = output;

    public void Send(Customer customer)
    {
        _output.WriteLine("Skickar mejl till " + customer.Email + ": Välkommen " + customer.Name);
    }
}
