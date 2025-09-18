using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MovieCaptain.Identity.API.Models;
using MovieCaptain.Identity.Application.Commands;
using MovieCaptain.Identity.Domain;

using ForgotPasswordRequest = MovieCaptain.Identity.API.Models.ForgotPasswordRequest;
using ResetPasswordRequest = MovieCaptain.Identity.API.Models.ResetPasswordRequest;

namespace MovieCaptain.Identity.API;

[ApiController]
[Route("api/identity/account")]
public class AccountController : ControllerBase
{
    private readonly UserManager<Participant> _userManager;
    private readonly ISender _sender;

    public AccountController(UserManager<Participant> userManager, ISender sender)
    {
        _userManager = userManager;
        _sender = sender;
    }

    /// <summary>
    /// Gets the account info for the authenticated user.
    /// </summary>
    [HttpGet("info")]
    [Authorize]
    public async Task<IActionResult> GetAccountInfo()
    {
        string? userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        Participant? user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            return NotFound("User not found.");
        string role = (await _userManager.GetRolesAsync(user)).Single();

        return Ok(new AccountInfo(user, role));
    }



    /// <summary>
    /// Sends a reset password link to the user's email.
    /// </summary>
    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
    {
        Participant? user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null)
            return BadRequest("No account associated with this email.");

        string resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);

        await _sender.Send(new RequestPasswordRecoveryEmailCommand(request.Email, resetToken));

        // TODO: Send the token via email.
        return Ok();
    }

    /// <summary>
    /// Resets the user's password.
    /// </summary>
    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
    {
        Participant? user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null)
            return BadRequest("Invalid email or user does not exist.");

        // Resetting the password with the token
        IdentityResult result = await _userManager.ResetPasswordAsync(user, request.Token, request.NewPassword);
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return Ok("Password has been reset successfully.");
    }
}