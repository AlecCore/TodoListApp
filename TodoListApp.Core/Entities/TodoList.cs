using System.ComponentModel.DataAnnotations;

namespace TodoListApp.Core.Entities
{
    public class TodoList
    {
        public Guid Id { get; set; }

        [Required]
        [StringLength(255, MinimumLength = 1)]
        public string Name { get; set; } = string.Empty;

        public Guid OwnerId { get; set; }

        public DateTime CreatedAt { get; set; }

        public ICollection<TodoListShare> SharedWithUsers { get; set; } = new List<TodoListShare>();
    }
}
