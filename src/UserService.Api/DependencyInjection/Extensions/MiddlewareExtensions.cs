namespace UserService.Api.DependencyInjection.Extensions;

public static class MiddlewareExtensions
{
    public static void ConfigureMiddleware(this WebApplication app)
    {
        app.ConfigureSwagger();

        app.UseHttpsRedirection();

        // app.MapCarter();
        
        // app.UseAuthentication();
        //
        // app.UseAuthorization();

        app.UseMiddleware<ExceptionHandlingMiddleware>()
         .UseMiddleware<RequireRoleMiddleware>();

        app.NewVersionedApi(PatientEndpoint.ApiName)
           .MapPatientApiV1();
        
        app.NewVersionedApi(DoctorEndpoint.ApiName)
            .MapDoctorApiV1();
        
        app.NewVersionedApi(HospitalEndpoint.ApiName)
            .MapHospitalApiV1();
        
        app.NewVersionedApi(AdminEndpoint.ApiName)
            .MapAdminApiV1();
        
        app.NewVersionedApi(HospitalStaffEndpoint.ApiName)
            .MapHospitalStaffApiV1();
        
        app.NewVersionedApi(ModeratorEndpoint.ApiName)
            .MapModeratorApiV1();
    }
}
