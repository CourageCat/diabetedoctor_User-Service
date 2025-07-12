namespace UserService.Api.DependencyInjection.Extensions;

public static class MiddlewareExtensions
{
    public static void ConfigureMiddleware(this WebApplication app)
    {
        app.ConfigureSwagger();

        app.UseHttpsRedirection();

        app.MapCarter();

        app.UseMiddleware<ExceptionHandlingMiddleware>()
         .UseMiddleware<RequireRoleMiddleware>();

        app.NewVersionedApi(PatientEndpoint.ApiName)
           .MapPatientApiV1();
        
        app.NewVersionedApi(DoctorEndpoint.ApiName)
            .MapDoctorApiV1();
    }
}
