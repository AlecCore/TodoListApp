using TodoListApp.Core.Entities;

namespace TodoListApp.Core.Interfaces
{
    public interface ITodoListRepository
    {
        Task<TodoList?> GetByIdAsync(Guid id);
        Task<(IEnumerable<TodoList>, int)> GetListsForUserAsync(Guid userId, int pageNumber, int pageSize);
        Task AddAsync(TodoList todoList);
        void Update(TodoList todoList);
        void Delete(TodoList todoList);
        Task<bool> UserHasAccessAsync(Guid todoListId, Guid userId);
        Task<int> GetSharedUsersCountAsync(Guid todoListId);
        Task<IEnumerable<TodoListShare>> GetSharesAsync(Guid todoListId);
        Task AddShareAsync(TodoListShare share);
        Task<TodoListShare?> GetShareAsync(Guid todoListId, Guid userId);
        void RemoveShare(TodoListShare share);
        Task SaveChangesAsync();
    }
}
