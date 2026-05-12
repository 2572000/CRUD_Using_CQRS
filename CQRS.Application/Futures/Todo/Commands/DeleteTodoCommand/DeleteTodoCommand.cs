using MediatR;

namespace CQRS.Application.Futures.Todo.Commands.DeleteTodoCommand
{
    public sealed record DeleteTodoCommand(int id):IRequest;
    
}
