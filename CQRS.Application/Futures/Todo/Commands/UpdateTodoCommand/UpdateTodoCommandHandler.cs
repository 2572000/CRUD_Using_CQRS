using CQRS.Application.Common.Exceptions;
using CQRS.Application.Common.Interface;
using MediatR;

namespace CQRS.Application.Futures.Todo.Commands.UpdateTodoCommand
{
    public class UpdateTodoCommandHandler(ICQRSAppDbContext _dbContext) : IRequestHandler<UpdateTodoCommand>
    {
        public async Task Handle(UpdateTodoCommand request, CancellationToken cancellationToken)
        {
            var todo =await _dbContext.Todos.FindAsync(request.id, cancellationToken);

            if(todo is null)
                throw new NotFoundException(nameof(Domain.Entities.ToDos.Todo), request.id);
            todo.Title = request.title;
            todo.Completed = request.completed;

            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
