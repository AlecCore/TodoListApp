using TodoListApp.Core.Entities;

namespace TodoListApp.Core.Interfaces
{
    public interface ITodoListService
    {
        Task<TodoList> CreateTodoListAsync(string name, Guid ownerId);
        Task UpdateTodoListAsync(Guid todoListId, string newName, Guid currentUserId);
        Task DeleteTodoListAsync(Guid todoListId, Guid currentUserId);
        Task<TodoList> GetTodoListByIdAsync(Guid todoListId, Guid currentUserId);
        Task<(IEnumerable<TodoList>, int)> GetTodoListsForUserAsync(Guid userId, int pageNumber, int pageSize);
        Task AddShareAsync(Guid todoListId, Guid userToShareWithId, Guid currentUserId);
        Task<IEnumerable<TodoListShare>> GetSharesAsync(Guid todoListId, Guid currentUserId);
        Task RemoveShareAsync(Guid todoListId, Guid userToRemoveId, Guid currentUserId);
    }
}
