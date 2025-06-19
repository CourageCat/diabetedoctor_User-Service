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
            return Result.Failure<Success<List<HealthRecordDto>>>(new Error("NOT_FOUND", "Patient not found"));

        List<RecordType>? recordTypes = null;
        if (query.RecordTypes is { Count: > 0 })
            recordTypes = query.RecordTypes.Select(r => r.ToEnum<RecordEnum, RecordType>()).ToList();

        var healthRecordsQuery = _context.HealthRecords
            .Where(hr => hr.PatientId == patientId);

        if (recordTypes is not null)
            healthRecordsQuery = healthRecordsQuery.Where(hr => recordTypes.Contains(hr.RecordType));

        if (query.FromDate.HasValue)
            healthRecordsQuery = healthRecordsQuery.Where(hr => hr.MeasuredAt >= query.FromDate.Value);

        if (query.ToDate.HasValue)
            healthRecordsQuery = healthRecordsQuery.Where(hr => hr.MeasuredAt <= query.ToDate.Value);

        if (query.Newest)
        {
            healthRecordsQuery = healthRecordsQuery
                .GroupBy(hr => hr.RecordType)
                .Select(g => g.OrderByDescending(hr => hr.MeasuredAt).First());
        }

        var healthRecords = await healthRecordsQuery.AsNoTracking().ToListAsync(cancellationToken);

        var dtos = healthRecords.Select(hr => new HealthRecordDto(
            hr.PatientId,
            hr.RecordType.ToEnum<RecordType, RecordEnum>(),
            MapHealthRecordValueToDto(hr.RecordType, hr.RecordValue),
            hr.MeasuredAt,
            hr.Note
        )).ToList();

        return Result.Success(new Success<List<HealthRecordDto>>("", "", dtos));
    }

    private static HealthRecordValueDto? MapHealthRecordValueToDto(RecordType recordType, HealthRecordValue value)
    {
        if ((recordType == RecordType.Weight ||
         recordType == RecordType.BMI ||
         recordType == RecordType.BloodGlucose ||
         recordType == RecordType.HbA1c) && value is SingleValue single)
            return new SingleValueDto("single", single.Value, single.Unit, single.Note);

        if (recordType == RecordType.Note && value is NoteValue note)
            return new NoteValueDto("note", note.Description, note.Note);

        if (recordType == RecordType.BloodPressure && value is BloodPressureValue bp)
            return new BloodPressureValueDto("blood_pressure", bp.Systolic, bp.Diastolic, bp.Note);
        
        return null;
    }
}