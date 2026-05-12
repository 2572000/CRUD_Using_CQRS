using CQRS.Application.Common.Interface;
using CQRS.Domain.Entities.ToDos;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace CQRS.Infrastructure.Data
{
    public class CQRSAppDbContext(DbContextOptions<CQRSAppDbContext> options) : DbContext(options) ,ICQRSAppDbContext
    {


        public DbSet<Todo> Todos { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
