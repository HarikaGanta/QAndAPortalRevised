
using AutoMapper;
using Models.Login;
using QAndAPortal.DAL;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using QAndAPortal.BLL.ApiResponse;

public class AuthService
{
    private readonly IMapper mapper;
    private readonly AppDbContext dbContext;
    public AuthService(IMapper mapper, AppDbContext dbContext)
    {
        this.mapper = mapper;
        this.dbContext = dbContext;
    }

    public ApiResponse<object> TokenGenerate(LoginDto login, IConfiguration configuration)
    {
        var user = dbContext.User.FirstOrDefault(u =>
           login.Email.ToLower() == u.Email.ToLower() && u.Password == login.Password);

        if (user == null)
        {
            // return Unauthorized("Invalid username or password");
            return ApiResponse<object>.SuccessResponse(null);
        }

        // Claims
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.Email),
            new Claim("UserId", user.UserId.ToString()),
            new Claim(ClaimTypes.Role, user.Role.ToString()) // Role is Admin or User
        };

        // Security key
#pragma warning disable CS8602 // Dereference of a possibly null reference.
        var secretKey = configuration["JwtSettings:SecretKey"].ToString();
#pragma warning restore CS8602 // Dereference of a possibly null reference.
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // Token
        var token = new JwtSecurityToken(
            issuer: configuration["JwtSettings:Issuer"],
            audience: configuration["JwtSettings:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(30),
            signingCredentials: creds);

        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

        return ApiResponse<object>.SuccessResponse(new
        {
            User =user,
            Token = tokenString,
            Role = user.Role.ToString()
        });
    }

}