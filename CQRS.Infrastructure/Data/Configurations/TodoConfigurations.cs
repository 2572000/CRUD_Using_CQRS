using CQRS.Domain.Entities.ToDos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CQRS.Infrastructure.Data.Configurations
{
    internal class TodoConfigurations : IEntityTypeConfiguration<Todo>
    {
        public void Configure(EntityTypeBuilder<Todo> builder)
        {
            
                builder.HasKey(t => t.Id);
                builder.Property(t => t.Title).IsRequired().HasMaxLength(200);
               
        }
    }
}
