using MediatR;

namespace Siga.Modules.AccessControl.Application.Commands;

public record CreateUserCommand(string Musuconst) : IRequest<Unit>;
