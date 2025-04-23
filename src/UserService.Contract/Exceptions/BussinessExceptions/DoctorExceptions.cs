using UserService.Contract.Common.Messages;

namespace UserService.Contract.Exceptions.BussinessExceptions;

public static class DoctorExceptions
{
    public sealed class DoctorNotFoundException : NotFoundException
    {
        public DoctorNotFoundException()
                : base(DoctorMessages.DoctorNotFoundException.GetMessage().Message,
                    DoctorMessages.DoctorNotFoundException.GetMessage().Code)
        { }
    }
}