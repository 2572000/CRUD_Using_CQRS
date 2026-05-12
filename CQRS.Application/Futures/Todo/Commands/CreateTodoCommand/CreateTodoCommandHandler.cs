using CQRS.Application.Common.Interface;
using MediatR;

namespace CQRS.Application.Futures.Todo.Commands.CreateTodoCommand
{
    public class CreateTodoCommandHandler(ICQRSAppDbContext _dbContext) : IRequestHandler<CreateTodoCommand, int>
    {
        public async Task<int> Handle(CreateTodoCommand request, CancellationToken ct)
        {
            var todo=new Domain.Entities.ToDos.Todo
            {
                Title=request.Title
            };

            _dbContext.Todos.Add(todo);
            await _dbContext.SaveChangesAsync(ct);
            return todo.Id;
        }
    }
}
