using CQRS.Application.Common.Exceptions;
using CQRS.Application.Common.Interface;
using MediatR;

namespace CQRS.Application.Futures.Todo.Queries.GetTodoById
{
    public class GetTodoByIdCommandHandler(ICQRSAppDbContext _dbContext) : IRequestHandler<GetTodoByIdCommand, Domain.Entities.ToDos.Todo?>
    {
        public async Task<Domain.Entities.ToDos.Todo?> Handle(GetTodoByIdCommand request, CancellationToken cancellationToken)
        {
            var todo =await _dbContext.Todos.FindAsync([request.id], cancellationToken);
            if (todo is null)
                throw new NotFoundException(nameof(Domain.Entities.ToDos.Todo),request.id);
            return todo;
        }
    }
}
