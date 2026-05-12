using MediatR;

namespace CQRS.Application.Futures.Todo.Commands.CreateTodoCommand
{
    public sealed record CreateTodoCommand(string Title) : IRequest<int>;
    
}
