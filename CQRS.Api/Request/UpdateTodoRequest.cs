namespace CQRS.Api.Request
{
    public class UpdateTodoRequest
    {
        public string Title { get; set; }
        public bool Completed { get; set; }
    }
}
