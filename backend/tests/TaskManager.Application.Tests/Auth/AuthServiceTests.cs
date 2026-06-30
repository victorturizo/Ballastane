using FluentAssertions;
using Moq;
using TaskManager.Application.Auth.Dtos;
using TaskManager.Application.Auth.Services;
using TaskManager.Application.Common;
using TaskManager.Application.Common.Interfaces;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Tests.Auth;

public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IPasswordHasher> _hasher = new();
    private readonly Mock<IJwtTokenGenerator> _tokens = new();
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly AuthService _sut;

    public AuthServiceTests()
    {
        _sut = new AuthService(_users.Object, _hasher.Object, _tokens.Object, _uow.Object);
        _tokens.Setup(t => t.Generate(It.IsAny<User>()))
               .Returns(("jwt-token", DateTime.UtcNow.AddHours(1)));
    }

    [Fact]
    public async Task RegisterAsync_creates_user_and_returns_token()
    {
        _users.Setup(u => u.EmailExistsAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
              .ReturnsAsync(false);
        _hasher.Setup(h => h.Hash("Password1")).Returns("hashed");

        var result = await _sut.RegisterAsync(new RegisterRequest("USER@Mail.com ", "Jane", "Password1"));

        result.Email.Should().Be("user@mail.com");       // normalised
        result.Token.Should().Be("jwt-token");
        _users.Verify(u => u.AddAsync(
            It.Is<User>(x => x.Email == "user@mail.com" && x.PasswordHash == "hashed"),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_throws_when_email_already_exists()
    {
        _users.Setup(u => u.EmailExistsAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
              .ReturnsAsync(true);

        var act = () => _sut.RegisterAsync(new RegisterRequest("a@b.com", "A", "Password1"));

        await act.Should().ThrowAsync<AppValidationException>();
    }

    [Fact]
    public async Task LoginAsync_returns_token_on_valid_credentials()
    {
        var user = new User { Email = "a@b.com", PasswordHash = "hashed", DisplayName = "A" };
        _users.Setup(u => u.GetByEmailAsync("a@b.com", It.IsAny<CancellationToken>())).ReturnsAsync(user);
        _hasher.Setup(h => h.Verify("Password1", "hashed")).Returns(true);

        var result = await _sut.LoginAsync(new LoginRequest("a@b.com", "Password1"));

        result.Token.Should().Be("jwt-token");
    }

    [Fact]
    public async Task LoginAsync_throws_on_wrong_password()
    {
        var user = new User { Email = "a@b.com", PasswordHash = "hashed" };
        _users.Setup(u => u.GetByEmailAsync("a@b.com", It.IsAny<CancellationToken>())).ReturnsAsync(user);
        _hasher.Setup(h => h.Verify(It.IsAny<string>(), It.IsAny<string>())).Returns(false);

        var act = () => _sut.LoginAsync(new LoginRequest("a@b.com", "wrong"));

        await act.Should().ThrowAsync<AppValidationException>();
    }

    [Fact]
    public async Task LoginAsync_throws_when_user_not_found()
    {
        _users.Setup(u => u.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
              .ReturnsAsync((User?)null);

        var act = () => _sut.LoginAsync(new LoginRequest("missing@b.com", "x"));

        await act.Should().ThrowAsync<AppValidationException>();
    }
}
