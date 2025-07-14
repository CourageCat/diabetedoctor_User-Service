using UserService.Contract.Common.DomainErrors;
using UserService.Contract.Services.Patients.Queries;

namespace UserService.Application.UseCases.V1.Queries.Patients;

public sealed class GetHealthRecordValuesQueryHandler
    : IQueryHandler<GetHealthRecordValuesQuery, Success<List<HealthRecordDto>>>
{
    private readonly ApplicationDbContext _context;

    public GetHealthRecordValuesQueryHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Success<List<HealthRecordDto>>>> Handle(
        GetHealthRecordValuesQuery query,
        CancellationToken cancellationToken)
    {
        var patientId = await _context.PatientProfiles
            .Where(p => p.UserId == query.UserId)
            .Select(p => p.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (patientId == Guid.Empty)
            return FailureFromMessage(PatientErrors.ProfileNotExist);

        List<RecordType>? recordTypes = null;
        if (query.RecordTypes is { Count: > 0 })
            recordTypes = query.RecordTypes.Select(r => r.ToEnum<RecordEnum, RecordType>()).ToList();

        var healthRecordsQuery = _context.HealthRecords
            .Where(hr => hr.PatientProfileId == patientId);

        if (recordTypes is not null)
            healthRecordsQuery = healthRecordsQuery.Where(hr => recordTypes.Contains(hr.RecordType));

        if (query.FromDate.HasValue)
            healthRecordsQuery = healthRecordsQuery.Where(hr => hr.MeasuredAt >= query.FromDate.Value);

        if (query.ToDate.HasValue)
            healthRecordsQuery = healthRecordsQuery.Where(hr => hr.MeasuredAt <= query.ToDate.Value);

        if (query.Newest)
        {
            if (query.OnePerType)
            {
                healthRecordsQuery = healthRecordsQuery
                    .GroupBy(hr => hr.RecordType)
                    .Select(g => g.OrderByDescending(hr => hr.MeasuredAt).First());
            }
            else
            {
                healthRecordsQuery = healthRecordsQuery
                    .OrderByDescending(hr => hr.MeasuredAt);
            }
        }

        var healthRecords = await healthRecordsQuery.AsNoTracking().ToListAsync(cancellationToken);

        var dtos = healthRecords.Select(hr => new HealthRecordDto(
            hr.PatientProfileId,
            hr.RecordType.ToEnum<RecordType, RecordEnum>(),
            MapHealthRecordValueToDto(hr.RecordType, hr.RecordValue),
            hr.MeasuredAt,
            hr.PersonNote,
            hr.AssistantNote
        )).ToList();
        // Generate Response with null value for not found Record Type
        AddNotFoundRecordTypeInHealthRecords(dtos);
        return Result.Success(new Success<List<HealthRecordDto>>("", "", dtos));
    }

    private void AddNotFoundRecordTypeInHealthRecords(List<HealthRecordDto> healthRecords)
    {
        var listRecordTypes = new List<RecordEnum>()
        {
            RecordEnum.BloodGlucose,
            RecordEnum.BloodPressure,
            RecordEnum.HbA1c,
            RecordEnum.Height,
            RecordEnum.Weight
        };
        var listRecordTypesNotFoundFromHealthRecords = listRecordTypes.Where(record => !healthRecords.Select(hr => hr.RecordType).ToList().Contains(record)).ToList();
        listRecordTypesNotFoundFromHealthRecords.ForEach(record =>
        {
            healthRecords.Add(new HealthRecordDto(null, record));
        });
    }

    private static HealthRecordValueDto? MapHealthRecordValueToDto(RecordType recordType, HealthRecordValue value)
    {
        return recordType switch
        {
            RecordType.Weight when value is WeightValue weight =>
                new WeightValueDto("weight", weight.Value, weight.Unit),

            RecordType.Height when value is HeightValue height =>
                new HeightValueDto("height", height.Value, height.Unit),

            RecordType.BloodGlucose when value is BloodGlucoseValue glucose =>
                new BloodGlucoseValueDto("blood_glucose", glucose.Value, glucose.Unit,
                    glucose.Level.ToEnum<BloodGlucoseLevelType, BloodGlucoseLevelEnum>(),
                    glucose.MeasureTimeType.ToEnum<BloodGlucoseMeasureTimeType, BloodGlucoseMeasureTimeEnum>()),

            RecordType.BloodPressure when value is BloodPressureValue bp =>
                new BloodPressureValueDto("blood_pressure", bp.Systolic, bp.Diastolic, bp.Unit),

            RecordType.HbA1c when value is HbA1cValue hba1c =>
                new HbA1cValueDto("hba1c", hba1c.Value, hba1c.Unit),

            _ => null
        };
    }

    private static Result<Success<List<HealthRecordDto>>> FailureFromMessage(Error error)
    {
        return Result.Failure<Success<List<HealthRecordDto>>>(error);
    }
}
