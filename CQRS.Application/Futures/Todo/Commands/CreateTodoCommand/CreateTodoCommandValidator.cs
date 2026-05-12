using FluentValidation;

namespace CQRS.Application.Futures.Todo.Commands.CreateTodoCommand
{
    public class CreateTodoCommandValidator:AbstractValidator<CreateTodoCommand>
    {
        public CreateTodoCommandValidator()
        {
            RuleFor(x => x.Title).NotEmpty().WithMessage("Title is required.");
        }
    }
}
