using CQRS.Api.Request;
using CQRS.Application.Futures.Todo.Commands.CreateTodoCommand;
using CQRS.Application.Futures.Todo.Commands.DeleteTodoCommand;
using CQRS.Application.Futures.Todo.Commands.UpdateTodoCommand;
using CQRS.Application.Futures.Todo.Queries.GetTodoById;
using CQRS.Application.Futures.Todo.Queries.GetTodos;
using CQRS.Domain.Entities.ToDos;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CQRS.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodosController(IMediator _mediator) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Todo>>> get()
        {
            var result = await _mediator.Send(new GetTodosCommand());
            return Ok(result);
        }

        [HttpGet("{id:int}", Name = "GetTodoById")]
        public async Task<ActionResult<Todo>> get(int id)
        {
            var result = await _mediator.Send(new GetTodoByIdCommand(id));
            if (result is null)
            {
                return NotFound();
            }
            return Ok(result);
        }


        [HttpPost]
        public async Task<IActionResult> Post(CreateTodoRequest request)
        {
            var result = await _mediator.Send(new CreateTodoCommand(request.Title));

            if (result == 0)
            {
                return BadRequest();
            }
            return CreatedAtRoute("GetTodoById", new { id = result }, null);
        }

        [HttpPut("{id:int}")]

        public async Task<IActionResult> Put(int id, UpdateTodoRequest request)
        {
            await _mediator.Send(new UpdateTodoCommand(id, request.Title, request.Completed));

            return NoContent();

        }

        [HttpDelete("{id:int}")]

        public async Task<IActionResult> Delete(int id)
        {
            await _mediator.Send(new DeleteTodoCommand(id));
            return NoContent();
        }
    }
}
