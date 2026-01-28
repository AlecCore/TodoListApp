using Microsoft.EntityFrameworkCore;
using TodoListApp.Core.Entities;
using TodoListApp.Core.Interfaces;
using TodoListApp.Infrastructure.Data;

namespace TodoListApp.Infrastructure.Repositories
{
    public class TodoListRepository : ITodoListRepository
    {
        private readonly ApplicationDbContext _context;

        public TodoListRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<TodoList?> GetByIdAsync(Guid id)
        {
            return await _context.TodoLists.FindAsync(id);
        }

        public async Task<(IEnumerable<TodoList>, int)> GetListsForUserAsync(Guid userId, int pageNumber, int pageSize)
        {
            var query = _context.TodoLists
                .Where(t => t.OwnerId == userId || t.SharedWithUsers.Any(s => s.UserId == userId))
                .OrderByDescending(t => t.CreatedAt);

            var totalItems = await query.CountAsync();
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalItems);
        }

        public async Task AddAsync(TodoList todoList)
        {
            await _context.TodoLists.AddAsync(todoList);
        }

        public void Update(TodoList todoList)
        {
            _context.TodoLists.Update(todoList);
        }

        public void Delete(TodoList todoList)
        {
            _context.TodoLists.Remove(todoList);
        }

        public async Task<bool> UserHasAccessAsync(Guid todoListId, Guid userId)
        {
            return await _context.TodoLists
                .AnyAsync(t => t.Id == todoListId && (t.OwnerId == userId || t.SharedWithUsers.Any(s => s.UserId == userId)));
        }

        public async Task<int> GetSharedUsersCountAsync(Guid todoListId)
        {
            return await _context.TodoListShares.CountAsync(s => s.TodoListId == todoListId);
        }

        public async Task<IEnumerable<TodoListShare>> GetSharesAsync(Guid todoListId)
        {
            return await _context.TodoListShares
                .Where(s => s.TodoListId == todoListId)
                .ToListAsync();
        }

        public async Task AddShareAsync(TodoListShare share)
        {
            await _context.TodoListShares.AddAsync(share);
        }

        public async Task<TodoListShare?> GetShareAsync(Guid todoListId, Guid userId)
        {
            return await _context.TodoListShares.FindAsync(todoListId, userId);
        }

        public void RemoveShare(TodoListShare share)
        {
            _context.TodoListShares.Remove(share);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
