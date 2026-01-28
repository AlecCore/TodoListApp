namespace TodoListApp.Core.Entities
{
    public class TodoListShare
    {
        public Guid TodoListId { get; set; }
        public TodoList TodoList { get; set; } = null!;

        public Guid UserId { get; set; }
    }
}
