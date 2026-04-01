using Microsoft.AspNetCore.Mvc;
using TechChallengeBackEnd.Contracts.Requests;
using TechChallengeBackEnd.Security;

namespace TechChallengeBackEnd.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        var user = DemoUserStore.FindByCredentials(request.Username, request.Password);
        if (user is null)
        {
            return Unauthorized();
        }

        return Ok(user.ToSessionResponse());
    }
}
