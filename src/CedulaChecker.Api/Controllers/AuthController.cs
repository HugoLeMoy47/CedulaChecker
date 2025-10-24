using CedulaChecker.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CedulaChecker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly JwtTokenService _tokens;

    public AuthController(JwtTokenService tokens)
    {
        _tokens = tokens;
    }

    public record LoginRequest(string Username, string Password);

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest req)
    {
        // Very simple stub: accept any username/password for dev. In production validate against identity store.
        if (string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrWhiteSpace(req.Password))
            return BadRequest("username/password required");

        var userId = req.Username; // in real world, user id from DB
        var token = _tokens.GenerateToken(userId, role: "User");
        return Ok(new { access_token = token });
    }
}
