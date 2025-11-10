using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using QAndAPortal.DAL; // your DbContext is in DAL
using QAndAPortal.BLL.Interfaces.UserService;
using QAndAPortal.BLL.Interfaces.QuestionService;
using QAndAPortal.BLL.Interfaces.AnswerService;
using AutoMapper;

namespace QAndAPortal.BLL;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddBllServices(this IServiceCollection services, IConfiguration config)
    {
        // Register EF DbContext (DAL)
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(config.GetConnectionString("DefaultConnection")));

        // Register services (BLL)
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IQuestionService, QuestionService>();
        services.AddScoped<IAnswerService, AnswerService>();
        services.AddScoped<AuthService>();

        // Register AutoMapper profiles from BLL assembly
        services.AddAutoMapper(typeof(ServiceCollectionExtensions).Assembly);

        return services;
    }
}

