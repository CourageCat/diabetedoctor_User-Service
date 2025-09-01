using UserService.Application.Workers;

namespace UserService.Application.DependencyInjection.Extensions;

public static class QuartzExtensions
{
    public static IServiceCollection AddQuartzJobs(this IServiceCollection services)
    {
        services.AddQuartz(q =>
        {
            // Đăng ký job
            var carePlanJobKey = new JobKey("GenerateCarePlanJob");
            q.AddJob<GenerateCareplanJob>(opts => opts.WithIdentity(carePlanJobKey));

            // Trigger chạy mỗi ngày lúc 12h đêm (giờ VN)
            q.AddTrigger(opts => opts
                .ForJob(carePlanJobKey)
                .WithIdentity("GenerateCarePlanJob-trigger")
                .WithSchedule(CronScheduleBuilder
                    .DailyAtHourAndMinute(0, 0) // 0 giờ 0 phút = 12h đêm
                    .InTimeZone(TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time"))
                )
            );
            
            // Đăng ký job
            var healthRecordSummaryJobKey = new JobKey("GenerateHealthRecordSummaryJob");
            q.AddJob<GenerateHealthRecordSummaryJob>(opts => opts.WithIdentity(healthRecordSummaryJobKey));

            // Trigger chạy mỗi ngày lúc 8h đêm (giờ VN)
            q.AddTrigger(opts => opts
                .ForJob(healthRecordSummaryJobKey)
                .WithIdentity("GenerateHealthRecordSummaryJob-trigger")
                .WithSchedule(CronScheduleBuilder
                    .DailyAtHourAndMinute(20, 0) // 20 giờ 0 phút
                    .InTimeZone(TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time"))
                )
            );
        });

        services.AddQuartzHostedService(opt =>
        {
            opt.WaitForJobsToComplete = true;
        });

        return services;
    }
}
