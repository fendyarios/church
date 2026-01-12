using church.Service.Config;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;

namespace Church.Api;

public class Startup(IConfiguration configuration, IWebHostEnvironment env)
{
    public void ConfigureServices(IServiceCollection services)
    {
        ConfigureScopedServices(services);
        ConfigureApiBehaviourOptions(services);
        ConfigureSwagger(services);
        services.AddHealthChecks()
            .AddCheck("api-liveness", () => HealthCheckResult.Healthy("API is running"));
        ConfigureDb(services);
    }

    private void ConfigureScopedServices(IServiceCollection services)
    {
        // services.Configure<AppSettings>(configuration);
        // services.AddScoped(context => context.GetRequiredService<IOptionsSnapshot<AppSettings>>().Value);
        services.AddMemoryCache();
    }

    private static void ConfigureApiBehaviourOptions(IServiceCollection services)
    {
        services.AddControllers();
        services.PostConfigure<ApiBehaviorOptions>(options =>
        {
            var builtInFactory = options.InvalidModelStateResponseFactory;
            options.InvalidModelStateResponseFactory = context =>
            {
                var errors = context.ModelState.Select(
                    state =>
                    {
                        var modelStateErrors = string.Join(", ",
                            state.Value?.Errors.Select(error => error.ErrorMessage) ?? Array.Empty<string>());
                        return $"Property: {state.Key} - Error(s): {modelStateErrors}";
                    });
                InitLogger.Logger.LogInformation(
                    """
                    ModelStateError occurred at path "{ActionPath}"
                    List of errors: {PropertyList}
                    The frontend probably misses some matching form validations
                    """, context.ActionDescriptor.DisplayName, string.Join(Environment.NewLine, errors));
                return builtInFactory(context);
            };
        });
    }
    
    private static void ConfigureSwagger(IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(swaggerOption =>
        {
            swaggerOption.SupportNonNullableReferenceTypes();
            swaggerOption.SwaggerDoc("frontend", new OpenApiInfo { Title = "Church.Api" });
            swaggerOption.EnableAnnotations();
            swaggerOption.UseInlineDefinitionsForEnums();
            swaggerOption.DescribeAllParametersInCamelCase();
        });
    }
    
    private void ConfigureDb(IServiceCollection services)
    {
        var dbConnection = DbSettings.ConfigureDbContexts(services, configuration);
        services.AddHealthChecks().AddNpgSql(dbConnection, name: "postgresql");
    }
}