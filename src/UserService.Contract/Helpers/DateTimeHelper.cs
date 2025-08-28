namespace UserService.Contract.Helpers;

public static class DateTimeHelper
{
    private const string VietnamTimeZoneInfo = "SE Asia Standard Time"; 
    public static DateTime ToLocalTimeNow(NationEnum nation)
    {
        return nation switch
        {
            NationEnum.VietNam => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById(VietnamTimeZoneInfo)),
        };
    }
    
    public static DateTime ToLocalTime(NationEnum nation, DateTime utcTime)
    {
        return nation switch
        {
            NationEnum.VietNam => TimeZoneInfo.ConvertTimeFromUtc(utcTime, TimeZoneInfo.FindSystemTimeZoneById(VietnamTimeZoneInfo)),
        };
    }

    public static DateTime ToUtcTime(DateTime localTime)
    {
        return localTime.ToUniversalTime();
    }
    
}