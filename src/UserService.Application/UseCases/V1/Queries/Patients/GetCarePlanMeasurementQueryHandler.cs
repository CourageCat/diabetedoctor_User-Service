using UserService.Contract.Common.DomainErrors;
using UserService.Contract.DTOs.Doctor;
using UserService.Contract.Services.Patients.Queries;
using UserService.Contract.Services.Patients.Responses;

namespace UserService.Application.UseCases.V1.Queries.Patients;

public sealed class GetCarePlanMeasurementQueryHandler
    : IQueryHandler<GetCarePlanMeasurementQuery, Success<List<CarePlanInstanceResponse>>>
{
    private readonly ApplicationDbContext _context;

    public GetCarePlanMeasurementQueryHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Success<List<CarePlanInstanceResponse>>>> Handle(
        GetCarePlanMeasurementQuery query,
        CancellationToken cancellationToken)
    {
        var patientId = await _context.PatientProfiles
            .Where(p => p.UserId == query.UserId)
            .Select(p => p.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (patientId == Guid.Empty)
            return FailureFromMessage(PatientErrors.ProfileNotExist);

        var today = DateTimeHelper.ToLocalTimeNow(NationEnum.VietNam);
        var fromDate = query.FromDate.HasValue ? DateTime.SpecifyKind(query.FromDate.Value.Date, DateTimeKind.Utc) : today.Date;
        var toDate = query.ToDate.HasValue ? DateTime.SpecifyKind(query.ToDate.Value.Date, DateTimeKind.Utc) : today.AddDays(1).Date;
        DoctorProfile? doctorFound = null;
        if (query.DoctorId != null)
        {
            doctorFound = await _context.DoctorProfiles.FirstOrDefaultAsync(x => x.UserId == query.DoctorId.Value, cancellationToken);
        }
        var rawInstances = await _context.CarePlanMeasurementInstances
            .Include(x => x.CarePlanMeasurementTemplate)
            .ThenInclude(x => x!.DoctorProfile)
            .ThenInclude(x => x!.User)
            .Where(x =>
                x.PatientProfileId == patientId &&
                (doctorFound != null ? 
                    (x.CarePlanMeasurementTemplate != null && x.CarePlanMeasurementTemplate.DoctorProfileId == doctorFound.Id) 
                    : x.CarePlanMeasurementTemplate != null && x.CarePlanMeasurementTemplate.DoctorProfile != null ? x.CarePlanMeasurementTemplate.DoctorProfile == null : true ) && // <- no filter when doctorFound == null
                x.ScheduledAt.AddHours(7).Date >= fromDate &&
                x.ScheduledAt.AddHours(7).Date <= toDate)

            .Select(x => new {
                x.Id,
                x.RecordType,
                x.Period,
                x.Subtype,
                x.Reason,
                x.ScheduledAt,
                x.MeasuredAt,
                x.IsCompleted,
                x.CarePlanMeasurementTemplate,
            })
            .ToListAsync(cancellationToken);

        var instances = rawInstances
            .Select(x => new CarePlanInstanceResponse{
                Id = x.Id.ToString(),
                RecordType = x.RecordType.ToEnum<RecordType, RecordEnum>(),
                Period = x.Period.ToEnumNullable<HealthCarePlanPeriodType, HealthCarePlanPeriodEnum>(),
                Subtype = x.Subtype.ToEnumNullable<HealthCarePlanSubTypeType, HealthCarePlanSubTypeEnum>(),
                Reason = x.Reason,
                ScheduledAt = x.ScheduledAt,
                MeasuredAt = x.MeasuredAt,
                IsCompleted = x.IsCompleted,
                Doctor = x.CarePlanMeasurementTemplate != null && x.CarePlanMeasurementTemplate.DoctorProfile != null ? new DoctorDto()
                {
                    Id = x.CarePlanMeasurementTemplate!.DoctorProfile.Id.ToString(),
                    Name = x.CarePlanMeasurementTemplate!.DoctorProfile.User.DisplayName,
                    Avatar = x.CarePlanMeasurementTemplate!.DoctorProfile.User.Avatar.Url
                } : null
            })
            .ToList();

        return Result.Success(new Success<List<CarePlanInstanceResponse>>("", "", instances));
    }

    private static Result<Success<List<CarePlanInstanceResponse>>> FailureFromMessage(Error error)
    {
        return Result.Failure<Success<List<CarePlanInstanceResponse>>>(error);
    }
}