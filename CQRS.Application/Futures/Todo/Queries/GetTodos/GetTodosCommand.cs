using MediatR;

namespace CQRS.Application.Futures.Todo.Queries.GetTodos
{
    public sealed record GetTodosCommand:IRequest<List<Domain.Entities.ToDos.Todo>>;
    
}
