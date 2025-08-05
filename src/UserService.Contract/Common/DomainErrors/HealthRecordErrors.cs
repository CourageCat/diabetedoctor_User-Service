using UserService.Contract.Common.Messages;

namespace UserService.Contract.Common.DomainErrors;

public static class HealthRecordErrors
{
    public static readonly Error HealthRecordNotFound = Error.NotFound(HealthRecordMessages.HealthRecordNotFound.GetMessage().Code,
        HealthRecordMessages.HealthRecordNotFound.GetMessage().Message);
}