using UserService.Contract.Common.Messages;

namespace UserService.Contract.Exceptions.BussinessExceptions;

public static class HospitalException
{
    public sealed class HospitalNameExistException : BadRequestException
    {
        public HospitalNameExistException()
                : base(HospitalMessage.HospitalNameExistException.GetMessage().Message,
                    HospitalMessage.HospitalNameExistException.GetMessage().Code)
        { }
    }

    public sealed class HospitalNotFoundException : NotFoundException
    {
        public HospitalNotFoundException()
                : base(HospitalMessage.HospitalNameExistException.GetMessage().Message,
                    HospitalMessage.HospitalNameExistException.GetMessage().Code)
        { }
    }
}
