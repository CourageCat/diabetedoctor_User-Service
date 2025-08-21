using Microsoft.Extensions.Logging;

namespace UserService.Application.Workers;

public class GenerateCareplanJob : IJob
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<GenerateCareplanJob> _logger;

    public GenerateCareplanJob(IServiceProvider serviceProvider, ILogger<GenerateCareplanJob> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        _logger.LogInformation("GenerateCareplanJob chạy lúc: {Time}", DateTime.Now);

        using var scope = _serviceProvider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        // Lấy tất cả template
        var templates = await db.CarePlanMeasurements
            .Include(x => x.CarePlanMeasurementInstances)
            .ToListAsync();

        // Sinh instance hợp lệ
        var instances = GenerateMeasurementInstancesForPatient(templates);

        if (instances.Any())
        {
            db.AddRange(instances);
            await db.SaveChangesAsync();
            _logger.LogInformation("Tạo {Count} CarePlanMeasurementInstance", instances.Count);
        }
        else
        {
            _logger.LogInformation("Không có instance nào cần tạo hôm nay");
        }
    }

    private static List<CarePlanMeasurementInstance> GenerateMeasurementInstancesForPatient(
        List<CarePlanMeasurementTemplate> templates)
    {
        var scheduledDate = DateTimeHelper.ToLocalTimeNow(NationEnum.VietNam).Date;
        var now = DateTime.UtcNow;

        var instances = new List<CarePlanMeasurementInstance>();

        foreach (var measurement in templates)
        {
            TimeOnly time;
            if (measurement.Period != null)
            {
                time = MapPeriodToTime(measurement.Period);
            }
            else
            {
                time = measurement.ScheduledAt!.Value;
            }

            var scheduledDateTime = DateTime.SpecifyKind(
                scheduledDate.Add(time.ToTimeSpan()),
                DateTimeKind.Utc
            );
            var scheduledDateTimeUtc = DateTimeHelper.ToUtcTime(NationEnum.VietNam, scheduledDateTime);

            if (scheduledDateTimeUtc <= now || scheduledDateTimeUtc - now <= TimeSpan.FromMinutes(30))
                continue;

            var instanceId = new UuidV7().Value;
            instances.Add(CarePlanMeasurementInstance.CreateFromTemplate(
                instanceId,
                template: measurement,
                patientProfileId: measurement.PatientProfileId,
                scheduledAt: scheduledDateTimeUtc
            ));
        }

        return instances;
    }

    private static TimeOnly MapPeriodToTime(HealthCarePlanPeriodType? period)
    {
        return period switch
        {
            HealthCarePlanPeriodType.Morning => new TimeOnly(5, 30),
            HealthCarePlanPeriodType.Noon => new TimeOnly(11, 30),
            HealthCarePlanPeriodType.Evening => new TimeOnly(17, 0),
            HealthCarePlanPeriodType.BeforeBreakfast => new TimeOnly(7, 0),
            HealthCarePlanPeriodType.AfterBreakfast => new TimeOnly(8, 30),
            HealthCarePlanPeriodType.BeforeLunch => new TimeOnly(11, 30),
            HealthCarePlanPeriodType.AfterLunch => new TimeOnly(13, 30),
            HealthCarePlanPeriodType.Afternoon => new TimeOnly(15, 0),
            HealthCarePlanPeriodType.BeforeDinner => new TimeOnly(17, 30),
            HealthCarePlanPeriodType.AfterDinner => new TimeOnly(20, 0),
            HealthCarePlanPeriodType.BeforeSleep => new TimeOnly(22, 30),
            _ => new TimeOnly(8, 0),
        };
    }
}