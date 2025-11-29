using MediatR;
using Siga.Modules.AccessControl.Application.Commands;
using Siga.Modules.AccessControl.Domain.Entities;
using Siga.Shared.Kernel.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace Siga.Modules.AccessControl.Application.Handlers;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Unit>
{
    private readonly IRepository<User> _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateUserCommandHandler(IRepository<User> userRepository, IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var user = new User
        {
            Musuconst = request.Musuconst,
            Musuestado = "1", // Active by default
            Mgbcreauser = "APPLICATION", // Or a user from context
            Mgbcreadate = DateTime.UtcNow,
            Mgbsysuser = "APPLICATION",
            Mgbsysdate = DateTime.UtcNow
        };

        await _userRepository.AddAsync(user);
        await _unitOfWork.CommitAsync();

        return Unit.Value;
    }
}
