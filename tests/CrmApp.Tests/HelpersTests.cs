namespace CrmApp.Tests;

public class HelpersTests
{
    [Fact]
    public void Normal_email_is_valid()
    {
        Assert.True(Helpers.IsValidEmail("anna@example.test"));
    }

    [Fact]
    public void Email_with_only_at_sign_is_invalid()
    {
        Assert.False(Helpers.IsValidEmail("@"));
    }

    [Fact]
    public void Email_without_local_part_is_invalid()
    {
        Assert.False(Helpers.IsValidEmail("@example.test"));
    }

    [Fact]
    public void Email_without_domain_is_invalid()
    {
        Assert.False(Helpers.IsValidEmail("anna@"));
    }

    [Fact]
    public void Email_without_dot_in_domain_is_invalid()
    {
        Assert.False(Helpers.IsValidEmail("anna@example"));
    }
}
