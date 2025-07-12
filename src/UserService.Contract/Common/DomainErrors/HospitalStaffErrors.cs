using UserService.Contract.Common.Messages;

namespace UserService.Contract.Common.DomainErrors;

public static class HospitalStaffErrors
{
    public static readonly Error HospitalStaffNotFoundException = Error.NotFound(HospitalStaffMessage.HospitalStaffNotFoundException.GetMessage().Code,
        HospitalStaffMessage.HospitalStaffNotFoundException.GetMessage().Message);
}