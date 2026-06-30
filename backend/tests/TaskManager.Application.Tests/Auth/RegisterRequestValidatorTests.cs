using FluentAssertions;
using TaskManager.Application.Auth.Dtos;
using TaskManager.Application.Auth.Validators;

namespace TaskManager.Application.Tests.Auth;

public class RegisterRequestValidatorTests
{
    private readonly RegisterRequestValidator _validator = new();

    [Theory]
    [InlineData("short1A")]      // < 8 chars
    [InlineData("alllowercase1")] // no uppercase
    [InlineData("ALLUPPERCASE1")] // no lowercase
    [InlineData("NoDigitsHere")]  // no digit
    public void Fails_for_weak_passwords(string password)
    {
        var result = _validator.Validate(new RegisterRequest("a@b.com", "Name", password));
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Passes_for_a_strong_password()
    {
        var result = _validator.Validate(new RegisterRequest("a@b.com", "Name", "Password1"));
        result.IsValid.Should().BeTrue();
    }
}
