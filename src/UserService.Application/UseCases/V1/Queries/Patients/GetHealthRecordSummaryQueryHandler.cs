using UserService.Contract.Common.DomainErrors;
using UserService.Contract.DTOs.Doctor;
using UserService.Contract.Services.Patients.Queries;
using UserService.Contract.Services.Patients.Responses;

namespace UserService.Application.UseCases.V1.Queries.Patients;

public sealed class GetHealthRecordSummaryQueryHandler
    : IQueryHandler<GetHealthRecordSummaryQuery, Success<HealthRecordSummaryResponse?>>
{
    private readonly ApplicationDbContext _context;

    public GetHealthRecordSummaryQueryHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Success<HealthRecordSummaryResponse?>>> Handle(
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
        var fromDate = query.Date.HasValue ? DateTime.SpecifyKind(query.Date.Value.Date, DateTimeKind.Utc) : today.Date;
        var toDate = DateTime.SpecifyKind(
            fromDate.Add(new TimeOnly(20, 00).ToTimeSpan()), // cộng giờ vào ngày
            DateTimeKind.Utc
        );        
        var rawInstance = await _context.HealthRecordSummaries
            .Where(x =>
                x.PatientProfileId == patientId &&
                x.CreatedDate!.Value.AddHours(7).Date >= fromDate &&
                x.CreatedDate!.Value.AddHours(7).Date <= toDate)
            .Select(x => new {
                x.Id,
                x.BloodPressureLevel,
                x.MeanBloodPressureValue,
                x.BloodGlucoseLevel,
                x.BmiLevel,
                x.BmiValue,
                x.AssistantNote,
                x.CreatedDate
            })
            .OrderByDescending(x => x.CreatedDate)
            .FirstOrDefaultAsync(cancellationToken);
        HealthRecordSummaryResponse? result;
        if (rawInstance is null)
        {
            result = null;
        }
        else
        {
            result =  new HealthRecordSummaryResponse{
                Id = rawInstance.Id.ToString(),
                BloodPressureLevel = rawInstance.BloodPressureLevel.ToEnum<BloodPressureLevelType, BloodPressureLevelEnum>(),
                MeanBloodPressureValue = rawInstance.MeanBloodPressureValue,
                BloodGlucoseLevel = rawInstance.BloodGlucoseLevel.ToEnum<BloodGlucoseLevelType, BloodGlucoseLevelEnum>(),
                BmiLevel = rawInstance.BmiLevel.ToEnum<BmiLevelType, BmiLevelEnum>(),
                BmiValue = rawInstance.BmiValue,
                AssistantNote = rawInstance.AssistantNote.Split("- ", StringSplitOptions.RemoveEmptyEntries).ToList(),
                CreatedDate = rawInstance.CreatedDate!.Value
            };
        }
        return Result.Success(new Success<HealthRecordSummaryResponse?>("", "", result));
    }

    private static Result<Success<HealthRecordSummaryResponse?>> FailureFromMessage(Error error)
    {
        return Result.Failure<Success<HealthRecordSummaryResponse?>>(error);
    }
}