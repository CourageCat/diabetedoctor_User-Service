using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using UserService.Contract.Infrastructure;

namespace UserService.Application.UseCases.V1.Events;

public sealed class HealthRecordChangedDomainEventHandler
    : IDomainEventHandler<HealthRecordCreatedDomainEvent>
{
    private readonly IBackgroundTaskQueue _taskQueue;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<HealthRecordChangedDomainEventHandler> _logger;

    public HealthRecordChangedDomainEventHandler(
        IBackgroundTaskQueue taskQueue,
        IServiceScopeFactory scopeFactory,
        ILogger<HealthRecordChangedDomainEventHandler> logger)
    {
        _taskQueue = taskQueue;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public Task Handle(HealthRecordCreatedDomainEvent @event, CancellationToken cancellationToken)
    {
        var healthRecord = @event.Record;

        _taskQueue.QueueBackgroundWorkItem(async token =>
        {
            using var scope = _scopeFactory.CreateScope();

            try
            {
                var httpClientFactory = scope.ServiceProvider.GetRequiredService<IHttpClientFactory>();
                var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                var healthRecordRepo = scope.ServiceProvider.GetRequiredService<IRepositoryBase<HealthRecord, Guid>>();
                var carePlanInstanceRepo = scope.ServiceProvider
                    .GetRequiredService<IRepositoryBase<CarePlanMeasurementInstance, Guid>>();

                var patientRepo = scope.ServiceProvider.GetRequiredService<IRepositoryBase<PatientProfile, Guid>>();

                await HandleUpdateCarePlaneMark(httpClientFactory, healthRecord, unitOfWork, healthRecordRepo,
                    carePlanInstanceRepo, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update careplan");
            }
        });

        return Task.CompletedTask;
    }

    private async Task HandleUpdateCarePlaneMark(
        IHttpClientFactory httpClientFactory,
        HealthRecord healthRecord,
        IUnitOfWork unitOfWork,
        IRepositoryBase<HealthRecord, Guid> healthRecordRepo,
        IRepositoryBase<CarePlanMeasurementInstance, Guid> carePlanRepo,
        CancellationToken cancellationToken)
    {
        var existingHealthRecord = await RetryUntilExistsAsync(
            () => healthRecordRepo.FindSingleAsync(p => p.Id == healthRecord.Id, cancellationToken),
            maxRetries: 5,
            delayMs: 200,
            cancellationToken: cancellationToken);

        if (existingHealthRecord == null)
            throw new Exception("Health Record not existing");

        //var request = HandleGenerateAINote(healthRecord);

        //var json = JsonSerializer.Serialize(request, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        //var content = new StringContent(json, Encoding.UTF8, "application/json");

        // var httpClient = httpClientFactory.CreateClient("AiService");
        // var response = await httpClient.PostAsync("analyze/analyze-measurement-note", content, cancellationToken);
        // response.EnsureSuccessStatusCode();
        // var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
        //
        // var measurementNoteDto = JsonSerializer.Deserialize<MeasurementNoteResponseDto>(responseContent, new JsonSerializerOptions
        // {
        //     PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        //     PropertyNameCaseInsensitive = true,
        //     Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
        // });

        //existingHealthRecord.UpdateAiNote(measurementNoteDto.FeedBack);
        //healthRecordRepo.Update(existingHealthRecord);

        if (healthRecord.RecordType == RecordType.BloodPressure || healthRecord.RecordType == RecordType.BloodGlucose)
        {
            var measuredAtUtc = healthRecord.MeasuredAt.Kind == DateTimeKind.Utc
                ? healthRecord.MeasuredAt
                : DateTime.SpecifyKind(healthRecord.MeasuredAt, DateTimeKind.Utc);

            var from = measuredAtUtc.AddHours(-1);
            var to = measuredAtUtc.AddHours(1);

            var carePlanInstance = await carePlanRepo.FindSingleAsync(x =>
                x.PatientProfileId == healthRecord.PatientProfileId &&
                x.RecordType == healthRecord.RecordType &&
                x.ScheduledAt >= from &&
                x.ScheduledAt <= to &&
                !x.IsCompleted, cancellationToken);

            if (carePlanInstance != null)
            {
                carePlanInstance.MarkCompleted(healthRecord.MeasuredAt, healthRecord.Id);
                carePlanRepo.Update(carePlanInstance);
            }
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private object HandleGenerateAINote(HealthRecord healthRecord)
    {
        var recordValue = healthRecord.RecordValue;
        string measurementType = "";
        string value = "";
        string context = "";
        string time = healthRecord.MeasuredAt.Hour.ToString();
        string note = healthRecord.PersonNote ?? "";

        if (recordValue is BloodGlucoseValue bg)
        {
            measurementType = "Blood Glucose";
            value = $"{bg.Value} {bg.Unit}";
            context = bg.MeasureTimeType.ToString(); // ví dụ: Fasting, BeforeMeal,...
        }
        else if (recordValue is BloodPressureValue bp)
        {
            measurementType = "Blood Pressure";
            value = $"{bp.Systolic}/{bp.Diastolic} {bp.Unit}";
        }
        else if (recordValue is HeightValue h)
        {
            measurementType = "Height";
            value = $"{h.Value} {h.Unit}";
        }
        else if (recordValue is WeightValue w)
        {
            measurementType = "Weight";
            value = $"{w.Value} {w.Unit}";
        }
        else if (recordValue is HbA1cValue hba1c)
        {
            measurementType = "HbA1c";
            value = $"{hba1c.Value} {hba1c.Unit}";
        }

        var request = new
        {
            patientId = healthRecord.Id,
            measurementType,
            value,
            time,
            context,
            note
        };

        return request;
    }
    
    private async Task<T?> RetryUntilExistsAsync<T>(
        Func<Task<T?>> fetchFunc,
        int maxRetries = 5,
        int delayMs = 200,
        CancellationToken cancellationToken = default) where T : class
    {
        for (int attempt = 1; attempt <= maxRetries; attempt++)
        {
            var result = await fetchFunc();

            if (result != null)
                return result;

            if (attempt < maxRetries)
            {
                await Task.Delay(delayMs, cancellationToken);
            }
        }

        return null;
    }

}