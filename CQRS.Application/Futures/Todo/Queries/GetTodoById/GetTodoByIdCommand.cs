using MediatR;

namespace CQRS.Application.Futures.Todo.Queries.GetTodoById
{
    public sealed record GetTodoByIdCommand(int id):IRequest<Domain.Entities.ToDos.Todo?>;
    
}
