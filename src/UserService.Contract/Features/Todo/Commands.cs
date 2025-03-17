
namespace UserService.Contract.Features.Todo;

public record TodoCommand(Guid Id, string Example) : ICommand;