using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase {
    private readonly UserManager<User> _userManager;

    public AuthController(UserManager<User> userManager) => _userManager = userManager;

    [HttpPost("register")]
    public async Task<IActionResult> Register(string email, string password) {
        var user = new User { UserName = email, Email = email };
        var result = await _userManager.CreateAsync(user, password);
        return result.Succeeded ? Ok("Zarejestrowano!") : BadRequest(result.Errors);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(string email, string password) {
        var user = await _userManager.FindByEmailAsync(email);
        if (user != null && await _userManager.CheckPasswordAsync(user, password)) {
            var key = new SymmetricSecurityKey(Encoding.ASCII.GetBytes("TWOJ_BARDZO_DLUGI_I_TAJNY_KLUCZ_1234567890"));
            var tokenDescriptor = new SecurityTokenDescriptor {
                Subject = new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, user.Id) }),
                Expires = DateTime.UtcNow.AddDays(7),
                SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256Signature)
            };
            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return Ok(new { Token = tokenHandler.WriteToken(token) });
        }
        return Unauthorized();
    }
}
