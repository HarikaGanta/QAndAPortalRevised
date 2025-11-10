using Microsoft.EntityFrameworkCore;
using QAndAPortal.BLL;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using QAndAPortal.DAL.Enums.Status;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(opt =>
    {
        opt.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
    });

var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"];

// Register MVC controllers with the application.
// Also, configure JSON options to keep property names as defined in the C# models.
builder.Services.AddControllers();

////corss
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy =>
        {
            policy.WithOrigins("http://localhost:5173") // frontend origin
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

// .AddJsonOptions(options =>
// {
//     // Disable camelCase in JSON output, preserve property names as defined in C# classes
//     options.JsonSerializerOptions.PropertyNamingPolicy = null;
// });
//swagger will automatically put the bearer token as header for all the requests
builder.Services.AddSwaggerGen(c =>
    {
        // Add JWT Authentication definition
        c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
            Scheme = "Bearer",
            BearerFormat = "JWT",
            In = Microsoft.OpenApi.Models.ParameterLocation.Header,
            Description = "Enter 'Bearer {your JWT token}'"
        });

        // Make sure all endpoints require the JWT (globally) or optional
        c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
            {
                new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                {
                    Reference = new Microsoft.OpenApi.Models.OpenApiReference
                    {
                        Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
    });
    });


// Register Authentication with JWT Bearer scheme
builder.Services.AddAuthentication(options =>
{
    // These two options set JWT Bearer as the default scheme for authentication and challenge.
    // This means the middleware will look for JWT tokens in incoming requests by default.

    // Set the default scheme used for authentication — this means how the app will try to authenticate incoming requests
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;

    // Set the default challenge scheme — this is how the app will challenge unauthorized requests
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    // Configure parameters for validating incoming JWT tokens
    options.TokenValidationParameters = new TokenValidationParameters
    {
        // Do NOT validate the issuer (the token's "iss" claim)
        ValidateIssuer = false,

        // Do NOT validate the audience (the token's "aud" claim)
        ValidateAudience = false,

        // Ensure the token's signature matches the signing key (to verify token integrity)
        ValidateIssuerSigningKey = true,

        // The key used to sign tokens — must match the key used to generate tokens
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)) // Use a symmetric key from configuration for token validation.
    };
});


// //Define a policy
builder.Services.AddAuthorization(options =>
{
    // options.AddPolicy("ApprovedOnly", policy =>
    //     policy.RequireClaim("Privilege", Status.Approved.ToString()));
    options.AddPolicy("ApprovedOnly", policy =>
    policy.RequireAssertion(context =>
    {
        // Check if the user has Privilege = Approved
        var hasApprovedPrivilege = context.User.HasClaim(c =>
            c.Type == "Privilege" && c.Value == Status.Approved.ToString());

        // Check if the user has Role = Admin
        var isAdmin = context.User.IsInRole("Admin"); // or check claim "Role"

        return hasApprovedPrivilege || isAdmin;
    }));
});
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddEndpointsApiExplorer();
// builder.Services.AddSwaggerGen();

var config = builder.Configuration;
builder.Services.AddBllServices(config);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowFrontend");
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
