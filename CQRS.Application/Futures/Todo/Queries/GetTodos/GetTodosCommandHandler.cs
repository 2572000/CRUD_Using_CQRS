using CQRS.Application.Common.Interface;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CQRS.Application.Futures.Todo.Queries.GetTodos
{
    public class GetTodosCommandHandler(ICQRSAppDbContext _dbContext) : IRequestHandler<GetTodosCommand, List<Domain.Entities.ToDos.Todo>>
    {
        public async Task<List<Domain.Entities.ToDos.Todo>> Handle(GetTodosCommand request, CancellationToken cancellationToken)
        {
            return await _dbContext.Todos.ToListAsync(cancellationToken);
        }
    }
}
