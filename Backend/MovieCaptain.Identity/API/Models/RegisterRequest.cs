namespace MovieCaptain.Identity.API.Models;

public record RegisterRequest(string Email, string Password, string Name, string Surname);