using UserService.Contract.Common.DomainErrors;
using UserService.Contract.DTOs.Doctor;
using UserService.Contract.Services.Patients.Queries;
using UserService.Contract.Services.Patients.Responses;

namespace UserService.Application.UseCases.V1.Queries.Patients;

public sealed class GetHealthRecordSummaryQueryHandler
    : IQueryHandler<GetHealthRecordSummaryQuery, Success<List<HealthRecordSummaryResponse>>>
{
    private readonly ApplicationDbContext _context;

    public GetHealthRecordSummaryQueryHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Success<List<HealthRecordSummaryResponse>>>> Handle(
        GetHealthRecordSummaryQuery query,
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
        var rawInstances = await _context.HealthRecordSummaries
            .Where(x =>
                x.PatientProfileId == patientId &&
                x.CreatedDate!.Value.AddHours(7).Date >= fromDate &&
                x.CreatedDate!.Value.AddHours(7).Date <= toDate)
            .Select(x => new {
                x.Id,
                x.BloodPressureLevel,
                x.BloodGlucoseLevel,
                x.BmiLevel,
                x.AssistantNote,
                x.CreatedDate
            })
            .OrderByDescending(x => x.CreatedDate)
            .ToListAsync(cancellationToken);

        var summaries = rawInstances
            .Select(x => new HealthRecordSummaryResponse{
                Id = x.Id.ToString(),
                BloodPressureLevel = x.BloodPressureLevel.ToEnum<BloodPressureLevelType, BloodPressureLevelEnum>(),
                BloodGlucoseLevel = x.BloodGlucoseLevel.ToEnum<BloodGlucoseLevelType, BloodGlucoseLevelEnum>(),
                BmiLevel = x.BmiLevel.ToEnum<BmiLevelType, BmiLevelEnum>(),
                AssistantNote = x.AssistantNote.Split("- ", StringSplitOptions.RemoveEmptyEntries).ToList(),
                CreatedDate = x.CreatedDate!.Value
            })
            .ToList();

        return Result.Success(new Success<List<HealthRecordSummaryResponse>>("", "", summaries));
    }

    private static Result<Success<List<HealthRecordSummaryResponse>>> FailureFromMessage(Error error)
    {
        return Result.Failure<Success<List<HealthRecordSummaryResponse>>>(error);
    }
}