using UserService.Contract.Common.Messages;

namespace UserService.Contract.Exceptions.BussinessExceptions;

public static class HospitalExceptions
{
    public sealed class HospitalNameExistException : BadRequestException
    {
        public HospitalNameExistException()
                : base(HospitalMessages.HospitalNameExistException.GetMessage().Message,
                    HospitalMessages.HospitalNameExistException.GetMessage().Code)
        { }
    }

    public sealed class HospitalNotFoundException : NotFoundException
    {
        public HospitalNotFoundException()
                : base(HospitalMessages.HospitalNotFoundException.GetMessage().Message,
                    HospitalMessages.HospitalNotFoundException.GetMessage().Code)
        { }
    }
}
