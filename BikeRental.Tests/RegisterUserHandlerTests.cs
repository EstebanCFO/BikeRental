using BikeRental.Application.UseCases.RegisterUser;
using BikeRental.Domain.Entities;
using BikeRental.Domain.Interfaces;
using Microsoft.AspNetCore.Identity;
using Moq;
using NUnit.Framework;

namespace BikeRental.Tests;

[TestFixture]
public class RegisterUserHandlerTests
{
    private Mock<IUserRepository> _userRepositoryMock = null!;
    private Mock<IPasswordHasher<User>> _passwordHasherMock = null!;
    private RegisterUserHandler _handler = null!;

    [SetUp]
    public void SetUp()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _passwordHasherMock = new Mock<IPasswordHasher<User>>();
        _handler = new RegisterUserHandler(_userRepositoryMock.Object, _passwordHasherMock.Object);
    }

    [Test]
    public async Task Handle_ValidCommand_ReturnsRegisteredUser()
    {
        // Arrange
        var command = new RegisterUserCommand
        {
            Name = "Juan Pérez",
            Email = "juan@bikerental.com",
            Password = "SecurePass123"
        };

        _userRepositoryMock
            .Setup(r => r.GetByEmailAsync(command.Email))
            .ReturnsAsync((User?)null);

        _passwordHasherMock
            .Setup(h => h.HashPassword(It.IsAny<User>(), command.Password))
            .Returns("hashed_password");

        _userRepositoryMock
            .Setup(r => r.CreateAsync(It.IsAny<User>()))
            .ReturnsAsync((User u) => { u.Id = 1; return u; });

        // Act
        var result = await _handler.HandleAsync(command);

        // Assert
        Assert.That(result.Id, Is.EqualTo(1));
        Assert.That(result.Name, Is.EqualTo("Juan Pérez"));
        Assert.That(result.Email, Is.EqualTo("juan@bikerental.com"));
    }

    [Test]
    public async Task Handle_DuplicateEmail_ThrowsInvalidOperationException()
    {
        // Arrange
        var command = new RegisterUserCommand
        {
            Name = "Ana García",
            Email = "duplicado@bikerental.com",
            Password = "Pass123"
        };

        _userRepositoryMock
            .Setup(r => r.GetByEmailAsync(command.Email))
            .ReturnsAsync(new User { Email = command.Email });

        // Act & Assert
        var ex = Assert.ThrowsAsync<InvalidOperationException>(
            () => _handler.HandleAsync(command));

        Assert.That(ex!.Message, Is.EqualTo("El email ya está registrado."));
    }

    [Test]
    public async Task Handle_PasswordIsNeverStoredAsPlainText()
    {
        // Arrange
        var command = new RegisterUserCommand
        {
            Name = "Test User",
            Email = "test@bikerental.com",
            Password = "PlainTextPassword"
        };

        _userRepositoryMock
            .Setup(r => r.GetByEmailAsync(command.Email))
            .ReturnsAsync((User?)null);

        _passwordHasherMock
            .Setup(h => h.HashPassword(It.IsAny<User>(), command.Password))
            .Returns("$2a$11$hashedvalue");

        User? capturedUser = null;
        _userRepositoryMock
            .Setup(r => r.CreateAsync(It.IsAny<User>()))
            .Callback<User>(u => capturedUser = u)
            .ReturnsAsync((User u) => { u.Id = 2; return u; });

        // Act
        await _handler.HandleAsync(command);

        // Assert — PasswordHash nunca debe ser igual al password original
        Assert.That(capturedUser, Is.Not.Null);
        Assert.That(capturedUser!.PasswordHash, Is.Not.EqualTo("PlainTextPassword"));
        Assert.That(capturedUser.PasswordHash, Is.EqualTo("$2a$11$hashedvalue"));
    }

    [Test]
    public async Task Handle_NewUser_HasRoleCliente()
    {
        // Arrange
        var command = new RegisterUserCommand
        {
            Name = "Cliente Test",
            Email = "cliente@bikerental.com",
            Password = "Pass123"
        };

        _userRepositoryMock
            .Setup(r => r.GetByEmailAsync(command.Email))
            .ReturnsAsync((User?)null);

        _passwordHasherMock
            .Setup(h => h.HashPassword(It.IsAny<User>(), command.Password))
            .Returns("hashed");

        User? capturedUser = null;
        _userRepositoryMock
            .Setup(r => r.CreateAsync(It.IsAny<User>()))
            .Callback<User>(u => capturedUser = u)
            .ReturnsAsync((User u) => { u.Id = 3; return u; });

        // Act
        await _handler.HandleAsync(command);

        // Assert — rol siempre "Cliente" en el registro
        Assert.That(capturedUser!.Role, Is.EqualTo("Cliente"));
    }
}
