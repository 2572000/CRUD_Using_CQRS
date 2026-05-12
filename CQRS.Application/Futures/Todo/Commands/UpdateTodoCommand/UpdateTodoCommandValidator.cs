using FluentValidation;

namespace CQRS.Application.Futures.Todo.Commands.UpdateTodoCommand
{
    public class UpdateTodoCommandValidator: AbstractValidator<UpdateTodoCommand>
    {
        public UpdateTodoCommandValidator()
        {
            RuleFor(x => x.title).NotEmpty().WithMessage("Title is required");
        }
    }
}
