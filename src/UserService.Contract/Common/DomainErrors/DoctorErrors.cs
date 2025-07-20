using UserService.Contract.Common.Messages;

namespace UserService.Contract.Common.DomainErrors;

public static class DoctorErrors
{
    public static readonly Error PhoneNumberAlreadyExists = Error.Conflict(DoctorMessages.PhoneNumberAlreadyExists.GetMessage().Code,
        DoctorMessages.PhoneNumberAlreadyExists.GetMessage().Message);
    public static readonly Error DoctorNotFoundException = Error.NotFound(DoctorMessages.DoctorNotFoundException.GetMessage().Code,
        DoctorMessages.DoctorNotFoundException.GetMessage().Message);
    
}