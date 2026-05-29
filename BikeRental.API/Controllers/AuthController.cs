using BikeRental.Application.DTOs;
using BikeRental.Application.UseCases.RegisterUser;
using Microsoft.AspNetCore.Mvc;

namespace BikeRental.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly RegisterUserHandler _registerUserHandler;

    public AuthController(RegisterUserHandler registerUserHandler)
    {
        _registerUserHandler = registerUserHandler;
    }

    /// <summary>
    /// Registra un nuevo cliente en BikeRental.
    /// POST /api/auth/register
    /// Auth: público (no requiere JWT)
    /// </summary>
    [HttpPost("register")]
    [ProducesResponseType(typeof(RegisterUserResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register([FromBody] RegisterUserRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name) ||
            string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new { error = "Nombre, email y password son obligatorios." });
        }

        if (!request.Email.Contains("@"))
        {
            return BadRequest(new { error = "El email no tiene un formato válido." });
        }

        try
        {
            var command = new RegisterUserCommand
            {
                Name = request.Name,
                Email = request.Email,
                Password = request.Password
            };

            var response = await _registerUserHandler.HandleAsync(command);
            return CreatedAtAction(nameof(Register), new { id = response.Id }, response);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }
}
