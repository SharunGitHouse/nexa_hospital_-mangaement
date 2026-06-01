using Microsoft.OpenApi;

namespace HMS.Api.Infrastructure;

public static class SwaggerConfiguration
{
    public static IServiceCollection AddHospitalSwagger(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Nexa Hospital Management API",
                Version = "v1",
                Description = "Enterprise-grade Hospital Management System built with ASP.NET Core, EF Core, SQL Server, JWT, and Clean Architecture."
            });

            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Enter a valid JWT token. Example: Bearer eyJhbGciOi..."
            });

        });

        return services;
    }
}
