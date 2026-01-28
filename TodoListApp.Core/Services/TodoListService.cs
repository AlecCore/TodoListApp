using TodoListApp.Core.Entities;
using TodoListApp.Core.Exceptions;
using TodoListApp.Core.Interfaces;

namespace TodoListApp.Core.Services
{
    public class TodoListService : ITodoListService
    {
        private readonly ITodoListRepository _repository;
        private const int MaxSharedUsers = 3;

        public TodoListService(ITodoListRepository repository)
        {
            _repository = repository;
        }

        public async Task<TodoList> CreateTodoListAsync(string name, Guid ownerId)
        {
            var todoList = new TodoList
            {
                Id = Guid.NewGuid(),
                Name = name,
                OwnerId = ownerId,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(todoList);
            await _repository.SaveChangesAsync();
            return todoList;
        }

        public async Task UpdateTodoListAsync(Guid todoListId, string newName, Guid currentUserId)
        {
            var todoList = await GetAndVerifyAccessAsync(todoListId, currentUserId);
            todoList.Name = newName;
            _repository.Update(todoList);
            await _repository.SaveChangesAsync();
        }

        public async Task DeleteTodoListAsync(Guid todoListId, Guid currentUserId)
        {
            var todoList = await _repository.GetByIdAsync(todoListId);
            if (todoList == null) throw new NotFoundException("Список задач не знайдено.");
            if (todoList.OwnerId != currentUserId) throw new AccessDeniedException("Тільки власник може видалити список.");

            _repository.Delete(todoList);
            await _repository.SaveChangesAsync();
        }

        public async Task<TodoList> GetTodoListByIdAsync(Guid todoListId, Guid currentUserId)
        {
            return await GetAndVerifyAccessAsync(todoListId, currentUserId);
        }

        public async Task<(IEnumerable<TodoList>, int)> GetTodoListsForUserAsync(Guid userId, int pageNumber, int pageSize)
        {
            return await _repository.GetListsForUserAsync(userId, pageNumber, pageSize);
        }

        public async Task AddShareAsync(Guid todoListId, Guid userToShareWithId, Guid currentUserId)
        {
            var todoList = await GetAndVerifyAccessAsync(todoListId, currentUserId);

            if (todoList.OwnerId == userToShareWithId)
                throw new DomainValidationException("Ви не можете поділитися списком з його власником.");

            var existingShare = await _repository.GetShareAsync(todoListId, userToShareWithId);
            if (existingShare != null)
                throw new DomainValidationException("Цей список вже доступний для даного користувача.");

            var sharedCount = await _repository.GetSharedUsersCountAsync(todoListId);
            if (sharedCount >= MaxSharedUsers)
                throw new DomainValidationException($"Список не може бути доступний для більш ніж {MaxSharedUsers} користувачів.");

            var newShare = new TodoListShare { TodoListId = todoListId, UserId = userToShareWithId };
            await _repository.AddShareAsync(newShare);
            await _repository.SaveChangesAsync();
        }

        public async Task<IEnumerable<TodoListShare>> GetSharesAsync(Guid todoListId, Guid currentUserId)
        {
            await GetAndVerifyAccessAsync(todoListId, currentUserId);
            return await _repository.GetSharesAsync(todoListId);
        }

        public async Task RemoveShareAsync(Guid todoListId, Guid userToRemoveId, Guid currentUserId)
        {
            await GetAndVerifyAccessAsync(todoListId, currentUserId);
            var share = await _repository.GetShareAsync(todoListId, userToRemoveId);
            if (share == null) throw new NotFoundException("Зв'язок не знайдено.");

            _repository.RemoveShare(share);
            await _repository.SaveChangesAsync();
        }

        private async Task<TodoList> GetAndVerifyAccessAsync(Guid todoListId, Guid currentUserId)
        {
            var todoList = await _repository.GetByIdAsync(todoListId);
            if (todoList == null) throw new NotFoundException("Список задач не знайдено.");

            var hasAccess = await _repository.UserHasAccessAsync(todoListId, currentUserId);
            if (!hasAccess) throw new AccessDeniedException("Доступ до списку заборонено.");

            return todoList;
        }
    }
}