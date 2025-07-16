using UserService.Contract.Common.Messages;

namespace UserService.Contract.Common.DomainErrors;

public static class HospitalStaffErrors
{
    public static readonly Error HospitalStaffNotFound = Error.NotFound(HospitalStaffMessage.HospitalStaffNotFound.GetMessage().Code,
        HospitalStaffMessage.HospitalStaffNotFound.GetMessage().Message);
}