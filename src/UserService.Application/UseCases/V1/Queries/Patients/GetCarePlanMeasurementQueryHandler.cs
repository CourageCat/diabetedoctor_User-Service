using UserService.Contract.Common.DomainErrors;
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

        var from = (query.FromDate ?? DateTimeOffset.UtcNow).UtcDateTime.Date;
        var to = (query.ToDate ?? DateTimeOffset.UtcNow).UtcDateTime.Date;

        var rawInstances = await _context.CarePlanMeasurementInstances
            .Where(x => x.PatientProfileId == patientId &&
                        x.ScheduledAt.Date >= from &&
                        x.ScheduledAt.Date <= to)
            .Select(x => new {
                x.RecordType,
                x.Period,
                x.Subtype,
                x.Reason,
                x.ScheduledAt,
                x.MeasuredAt,
                x.IsCompleted
            })
            .ToListAsync(cancellationToken);

        var instances = rawInstances
            .Select(x => new CarePlanInstanceResponse{
                RecordType = x.RecordType.ToEnum<RecordType, RecordEnum>(),
                Period = x.Period.ToEnum<HealthCarePlanPeriodType, HealthCarePlanPeriodEnum>(),
                Subtype = x.Subtype.ToEnumNullable<HealthCarePlanSubTypeType, HealthCarePlanSubTypeEnum>(),
                Reason = x.Reason,
                ScheduledAt = x.ScheduledAt,
                MeasuredAt = x.MeasuredAt,
                IsCompleted = x.IsCompleted
            })
            .ToList();

        return Result.Success(new Success<List<CarePlanInstanceResponse>>("", "", instances));
    }

    private static Result<Success<List<CarePlanInstanceResponse>>> FailureFromMessage(Error error)
    {
        return Result.Failure<Success<List<CarePlanInstanceResponse>>>(error);
    }
}