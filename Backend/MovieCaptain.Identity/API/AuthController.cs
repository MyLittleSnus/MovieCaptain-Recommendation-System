using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieCaptain.Identity.API.Models;
using MovieCaptain.Identity.Application.Commands;
using MovieCaptain.Identity.Domain;
using MovieCaptain.Identity.Domain.Security;
using MovieCaptain.Identity.Exchange;
using MovieCaptain.Identity.Exchange.Messages;

namespace MovieCaptain.Identity.API;

[ApiController]
[Route("api/identity/auth")]
public class AuthController : ControllerBase
{
    private readonly UserManager<Participant> _userManager;
    private readonly ITokenService _tokenService;
    private readonly ISender _sender;

    public AuthController(
        UserManager<Participant> userManager,
        ITokenService tokenService,
        ISender sender)
    {
        _userManager = userManager;
        _tokenService = tokenService;
        _sender = sender;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        try
        {
            IdentityResult result = await _sender.Send(new RegisterParticipantCommand(request.Email, request.Password,
                request.Name, request.Surname));
            return result.Succeeded ? Ok() : BadRequest(result.Errors);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        Participant? user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null)
            return NotFound("User with this email does not exist. Please register first.");

        if (!await _userManager.CheckPasswordAsync(user, request.Password))
            return BadRequest("Incorrect password");

        string refreshToken = _tokenService.GenerateRefreshToken();
        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
        await _userManager.UpdateAsync(user);
        string? role = (await _userManager.GetRolesAsync(user)).SingleOrDefault();
        if (role is not null)
            return Ok(new AuthResponse(_tokenService.GenerateAccessToken(user, role), refreshToken));

        role = KnownIdentityRoles.Casual;
        await _userManager.AddToRoleAsync(user, KnownIdentityRoles.Casual);


        return Ok(new AuthResponse(_tokenService.GenerateAccessToken(user, role), refreshToken));
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshRequest request)
    {
        Participant? user = await _userManager.Users.FirstOrDefaultAsync(u => u.RefreshToken == request.RefreshToken);
        if (user == null || user.RefreshTokenExpiryTime < DateTime.UtcNow)
            return BadRequest("You have an invalid or expired refresh token, please re login to obtain a new one");

        string refreshToken = _tokenService.GenerateRefreshToken();
        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);

        await _userManager.UpdateAsync(user);
        string role = (await _userManager.GetRolesAsync(user)).Single();

        return Ok(new AuthResponse(_tokenService.GenerateAccessToken(user, role), refreshToken));
    }
}