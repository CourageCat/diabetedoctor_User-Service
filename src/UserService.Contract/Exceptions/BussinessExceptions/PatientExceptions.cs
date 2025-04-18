using UserService.Contract.Common.Messages;

namespace UserService.Contract.Exceptions.BussinessExceptions;

public static class PatientExceptions
{
    public sealed class PatientNotFoundException : NotFoundException
    {
        public PatientNotFoundException()
                : base(PatientMessages.PatientNotFoundException.GetMessage().Message,
                    PatientMessages.PatientNotFoundException.GetMessage().Code)
        { }
    }
}