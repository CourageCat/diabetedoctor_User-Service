namespace UserService.DependencyInjection.Extensions;

public static class MiddlewareExtensions
{
    public static void ConfigureMiddleware(this WebApplication app)
    {
        //if (app.Environment.IsDevelopment())
        //{
        //    app.ConfigureSwagger();
        //}

        app.ConfigureSwagger();

        app.UseHttpsRedirection();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapCarter();

        app.UseMiddleware<ExceptionHandlingMiddleware>();

        app.NewVersionedApi(UserEndpoint.ApiName)
            .MapUserApiV1();

        app.NewVersionedApi(HospitalEndpoint.ApiName)
            .MapHospitalApiV1();

        app.NewVersionedApi(DoctorEndpoint.ApiName)
            .MapDoctorApiV1();

        app.NewVersionedApi(PatientEndpoint.ApiName)
            .MapPatientApiV1();
    }
}
