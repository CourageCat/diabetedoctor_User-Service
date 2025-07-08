using UserService.Contract.Common.Messages;

namespace MediaService.Contract.Common.DomainErrors;

public static class PatientErrors
{
    public static readonly Error ProfileExist = Error.Conflict(PatientMessages.ProfileExist.GetMessage().Code,
        PatientMessages.ProfileExist.GetMessage().Message);
    public static readonly Error ProfileNotExist = Error.NotFound(PatientMessages.ProfileNotExist.GetMessage().Code,
        PatientMessages.ProfileNotExist.GetMessage().Message);
    public static readonly Error HealthRecordExist = Error.Conflict(PatientMessages.HealthRecordExist.GetMessage().Code,
        PatientMessages.HealthRecordExist.GetMessage().Message);
    
}