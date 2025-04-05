namespace UserService.ProtoServices;

public class UserProtoServices
    (ISender sender)
    : Web.Protos.cs.UserProtoService.UserProtoServiceBase
{
    public override async Task<User> CreateMember(CreateMemberRequest request, ServerCallContext context)
    {
        //var result = await sender.Send(new CreateUserCommand(request.Email, request.FullName, request.Gender));

        //var response = new User
        //{
        //    Id = result.Value.Data.User.Id.ToString(),
        //    Email = result.Value.Data.User.Email,
        //    FullName = result.Value.Data.User.FullName,
        //    AvatarUri = "",
        //};

        //return response;

        throw new Exception("");
    }
}
