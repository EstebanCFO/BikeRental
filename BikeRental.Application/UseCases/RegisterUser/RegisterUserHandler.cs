using BikeRental.Application.DTOs;
using BikeRental.Domain.Entities;
using BikeRental.Domain.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace BikeRental.Application.UseCases.RegisterUser;

public class RegisterUserHandler
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher<User> _passwordHasher;

    public RegisterUserHandler(IUserRepository userRepository, IPasswordHasher<User> passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<RegisterUserResponse> HandleAsync(RegisterUserCommand command)
    {
        // Validar que el email no esté ya registrado
        var existing = await _userRepository.GetByEmailAsync(command.Email);
        if (existing != null)
            throw new InvalidOperationException("El email ya está registrado.");

        // Crear usuario y hashear password — nunca guardar en plain text
        var user = new User
        {
            Name = command.Name,
            Email = command.Email,
            Role = "Cliente",
            CreatedAt = DateTime.UtcNow
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, command.Password);

        var created = await _userRepository.CreateAsync(user);

        return new RegisterUserResponse
        {
            Id = created.Id,
            Name = created.Name,
            Email = created.Email
        };
    }
}
