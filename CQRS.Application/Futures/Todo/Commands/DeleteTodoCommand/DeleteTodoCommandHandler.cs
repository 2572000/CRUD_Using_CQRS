using CQRS.Application.Common.Exceptions;
using CQRS.Application.Common.Interface;
using MediatR;

namespace CQRS.Application.Futures.Todo.Commands.DeleteTodoCommand
{
    public class DeleteTodoCommandHandler(ICQRSAppDbContext _dbContext) : IRequestHandler<DeleteTodoCommand>
    {
        public async Task Handle(DeleteTodoCommand request, CancellationToken cancellationToken)
        {
            var todo=await _dbContext.Todos.FindAsync(request.id,cancellationToken);

            if (todo is null)
                throw new NotFoundException(nameof(Domain.Entities.ToDos.Todo), request.id);
            _dbContext.Todos.Remove(todo);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
