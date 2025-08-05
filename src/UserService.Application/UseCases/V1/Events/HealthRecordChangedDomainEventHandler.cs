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
        var existingHealthRecord =
            await healthRecordRepo.FindSingleAsync(p => p.Id == healthRecord.Id, cancellationToken);

        if (existingHealthRecord == null)
            throw new Exception("Health Record not existing");
        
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
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}