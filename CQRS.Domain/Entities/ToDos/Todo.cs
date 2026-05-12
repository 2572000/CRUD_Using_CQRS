namespace CQRS.Domain.Entities.ToDos
{
    public class Todo
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public bool Completed { get; set; }
    }
}
