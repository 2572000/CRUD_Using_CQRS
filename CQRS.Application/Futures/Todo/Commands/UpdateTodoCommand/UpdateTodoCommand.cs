using MediatR;

namespace CQRS.Application.Futures.Todo.Commands.UpdateTodoCommand
{
    public  sealed record UpdateTodoCommand(int id,string title,bool completed):IRequest;
    
}
