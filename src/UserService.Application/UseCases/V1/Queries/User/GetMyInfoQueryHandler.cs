using UserService.Contract.Services.User.Queries;
using UserService.Contract.Services.User.Responses;

namespace UserService.Application.UseCases.V1.Queries.User;

public sealed class GetMyInfoQueryHandler
    : IQueryHandler<GetMyInfoQuery, Success<GetUserInfoResponse>>
{
    private readonly ApplicationDbContext _context;

    public GetMyInfoQueryHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Success<GetUserInfoResponse>>> Handle(GetMyInfoQuery query, CancellationToken cancellationToken)
    {
        var userDto = await ValidateUserExistAsync(query);

        var response = new GetUserInfoResponse(userDto);

        return Result.Success(new Success<GetUserInfoResponse>(UserMessages.GetUserSuccessfully.GetMessage().Code,
            UserMessages.GetUserSuccessfully.GetMessage().Message, response));
    }

    private async Task<UserDto> ValidateUserExistAsync(GetMyInfoQuery query)
    {
        var user = await _context.Users
        .AsNoTracking()
        .Where(x => x.Id == query.UserId)
        .Select(x => new
        {
            x.Id,
            x.FullName,
            x.Avatar.PublicUrl,
        })
        .FirstOrDefaultAsync();

        if (user == null) throw new UserExceptions.UserNotFoundException();

        var userDto = new UserDto
        (
            Id: user.Id,
            FullName: user.FullName,
            Avatar: new ImageDto(user.PublicUrl)
        );

        return userDto;
    }
}
