using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using Models.Login;

[ApiController]
[Route("login")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration configuration;
    private readonly AuthService authService;

    public AuthController(IConfiguration configuration, AuthService authService)
    {
        this.configuration = configuration;
        this.authService = authService;
    }

    [HttpPost]
    [AllowAnonymous]
    public ActionResult<object> Login([FromBody] LoginDto login)
    {
        var res = authService.TokenGenerate(login, configuration);
        return res;
    }
}
