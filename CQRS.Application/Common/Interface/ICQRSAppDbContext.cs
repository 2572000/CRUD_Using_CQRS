using CQRS.Domain.Entities.ToDos;
using Microsoft.EntityFrameworkCore;


namespace CQRS.Application.Common.Interface
{
    public interface ICQRSAppDbContext
    {
        DbSet<Todo> Todos { get; set; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
