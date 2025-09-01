using System.Text.Json;
using System.Text.Json.Serialization;
using UserService.Application.Helper;
using UserService.Contract.DTOs.HealthRecord;
using UserService.Contract.Infrastructure;
using UserService.Contract.Services.Patients.Commands;

namespace UserService.Application.UseCases.V1.Commands.Patients;

public class TestSummaryHealthRecordCommandHandler : ICommandHandler<TestSummaryHealthRecordCommand, Success>
{
    private readonly IRepositoryBase<HealthRecord, Guid> _healthRecordRepository;
    private readonly IRepositoryBase<HealthRecordSummary, Guid> _healthRecordSummaryRepository;
    private readonly IAiService _aiService;

    public TestSummaryHealthRecordCommandHandler(IRepositoryBase<HealthRecord, Guid> healthRecordRepository,
        IRepositoryBase<HealthRecordSummary, Guid> healthRecordSummaryRepository, IAiService aiService)
    {
        _healthRecordRepository = healthRecordRepository;
        _healthRecordSummaryRepository = healthRecordSummaryRepository;
        _aiService = aiService;
    }

    public async Task<Result<Success>> Handle(TestSummaryHealthRecordCommand command,
        CancellationToken cancellationToken)
    {
        var patientId = Guid.Parse("0198b2d9-1783-73a6-8141-e86d95e5cbeb");
        var from = DateTimeHelper.ToLocalTimeNow(NationEnum.VietNam).Date.AddDays(-1);
        var to = DateTime.SpecifyKind(
            from.Add(new TimeOnly(20, 00).ToTimeSpan()), // cộng giờ vào ngày
            DateTimeKind.Utc
        );
        var healthRecords = (await _healthRecordRepository.FindAllAsync(
            hr => hr.PatientProfileId == patientId &&
                  hr.MeasuredAt.AddHours(7) <= to && hr.MeasuredAt.AddHours(7) >= from, cancellationToken)).ToList();
        BmiLevelEnum bmiLevel;
        BloodPressureLevelEnum bloodPressureLevel;

        // Bmi
        double bmiValue;
        var recentBmi = healthRecords.OrderByDescending(hr => hr.MeasuredAt)
            .FirstOrDefault(hr => hr.RecordType == RecordType.Bmi);
        if (recentBmi is null)
        {
            var previousDayBmi = (await _healthRecordRepository.FindAllAsync(
                    hr => hr.PatientProfileId == patientId && hr.RecordType == RecordType.Bmi, cancellationToken))
                .OrderByDescending(hr => hr.MeasuredAt).FirstOrDefault();
            bmiValue = Math.Round(((BmiValue)previousDayBmi!.RecordValue).Bmi * 10.0) / 10.0;
            bmiLevel = DetermineBmiLevel(((BmiValue)previousDayBmi!.RecordValue).Bmi);
        }
        else
        {
            bmiValue = Math.Round(((BmiValue)recentBmi.RecordValue).Bmi * 10.0) / 10.0;
            bmiLevel = DetermineBmiLevel(((BmiValue)recentBmi.RecordValue).Bmi);
        }

        // BloodPressures
        double? meanBloodPressure;
        var meanBloodPressures = healthRecords.Where(hr => hr.RecordType == RecordType.BloodPressure).Select(hr =>
                ((BloodPressureValue)hr.RecordValue).Diastolic + (((BloodPressureValue)hr.RecordValue).Systolic -
                                                                  ((BloodPressureValue)hr.RecordValue).Diastolic) / 3)
            .ToList();
        if (meanBloodPressures.Count != 0)
        {
            meanBloodPressure = Math.Round(meanBloodPressures.Average() * 10.0) / 10.0;
            bloodPressureLevel = DetermineBloodPressureLevel(meanBloodPressure);
        }
        else
        {
            meanBloodPressure = null;
            bloodPressureLevel = BloodPressureLevelEnum.NoInformation;
        }

        // BloodGlucoses
        var bloodGlucoses = healthRecords.Where(hr => hr.RecordType == RecordType.BloodGlucose).Select(hr =>
            new BloodGlucoseDto
            {
                Value = ((BloodGlucoseValue)hr.RecordValue).Value,
                Context = ((BloodGlucoseValue)hr.RecordValue).MeasureTimeType.GetDescription(),
                Time = TimeOnly.FromDateTime(hr.MeasuredAt).AddHours(7),
            }).ToList();
        var glucoseString = bloodGlucoses.Count == 0
            ? "null"
            : string.Join(", ", bloodGlucoses.Select(x => $"{{Value:{x.Value}, Time:{x.Time}, Context:{x.Context}}}"));

        var request = new RequestForAiSummaryDto()
        {
            Bmi = bmiLevel.GetDescription(),
            BloodPressure = bloodPressureLevel.GetDescription(),
            BloodGlucoseList = glucoseString
        };
        var prompt = AiPromptExtension.BuildPromptAiSummary(request);

        var aiNote = await _aiService.GenerateContentAsync(prompt, cancellationToken);
        var healthRecordSummaryDto = ConvertAiResponseToHealthRecord(aiNote);
        var aiSummary = healthRecordSummaryDto!.AiSummary;
        var bloodPressureLevelType = bloodPressureLevel.ToEnum<BloodPressureLevelEnum, BloodPressureLevelType>();
        var bmiLevelType = bmiLevel.ToEnum<BmiLevelEnum, BmiLevelType>();

        var bloodGlucoseLevelType = MapToBloodGlucoseLeve(healthRecordSummaryDto!.BloodGlucoseLevel);
        var healthRecordSummaryId = new UuidV7().Value;
        var healthRecordSummary = HealthRecordSummary.Create(healthRecordSummaryId, patientId, bloodPressureLevelType,
            meanBloodPressure,
            bloodGlucoseLevelType, bmiLevelType, bmiValue, aiSummary);
        _healthRecordSummaryRepository.Add(healthRecordSummary);

        return Result.Success(new Success("", ""));
    }

    public static BloodPressureLevelEnum DetermineBloodPressureLevel(double? map)
    {
        return map switch
        {
            < 70 => BloodPressureLevelEnum.Low,
            >= 70 and < 95 => BloodPressureLevelEnum.Normal,
            >= 95 and < 105 => BloodPressureLevelEnum.HighNormal,
            >= 105 and < 120 => BloodPressureLevelEnum.HypertensionStage1,
            >= 120 and < 133 => BloodPressureLevelEnum.HypertensionStage2,
            _ => BloodPressureLevelEnum.HypertensionStage3
        };
    }


    private static BmiLevelEnum DetermineBmiLevel(double bmi)
    {
        return bmi switch
        {
            < 18.5 => BmiLevelEnum.Underweight,
            < 25 => BmiLevelEnum.Normal,
            < 30 => BmiLevelEnum.Overweight,
            < 35 => BmiLevelEnum.ObeseClass1,
            < 40 => BmiLevelEnum.ObeseClass2,
            _ => BmiLevelEnum.ObeseClass3
        };
    }

    private BloodGlucoseLevelType MapToBloodGlucoseLeve(string description)
    {
        if (description.Equals(BloodGlucoseLevelEnum.Normal.GetDescription()))
        {
            return BloodGlucoseLevelType.Normal;
        }

        if (description.Equals(BloodGlucoseLevelEnum.Low.GetDescription()))
        {
            return BloodGlucoseLevelType.Low;
        }

        if (description.Equals(BloodGlucoseLevelEnum.VeryLow.GetDescription()))
        {
            return BloodGlucoseLevelType.VeryLow;
        }

        if (description.Equals(BloodGlucoseLevelEnum.High.GetDescription()))
        {
            return BloodGlucoseLevelType.High;
        }

        if (description.Equals(BloodGlucoseLevelEnum.VeryHigh.GetDescription()))
        {
            return BloodGlucoseLevelType.VeryHigh;
        }

        return BloodGlucoseLevelType.NoInformation;
    }

    private HealthRecordSummaryDto? ConvertAiResponseToHealthRecord(string? aiResponse)
    {
        var cleanedJson = aiResponse!.Trim();
        if (cleanedJson.StartsWith("```"))
        {
            var start = cleanedJson.IndexOf('{');
            var end = cleanedJson.LastIndexOf('}');
            if (start >= 0 && end >= start)
                cleanedJson = cleanedJson.Substring(start, end - start + 1);
        }

        var options = new JsonSerializerOptions
        {
            Converters =
            {
                new JsonStringEnumConverter(),
                new NullableStringEnumConverter<HealthCarePlanSubTypeEnum>()
            }
        };
        return JsonSerializer.Deserialize<HealthRecordSummaryDto>(cleanedJson, options);
    }
}