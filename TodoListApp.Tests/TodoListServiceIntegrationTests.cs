using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using TodoListApp.Core.Entities;
using TodoListApp.Core.Exceptions;
using TodoListApp.Core.Interfaces;
using TodoListApp.Core.Services;
using TodoListApp.Infrastructure.Data;
using TodoListApp.Infrastructure.Repositories;


namespace TodoListApp.Tests
{
    public class TodoListServiceIntegrationTests
    {
        private readonly ApplicationDbContext _context;
        private readonly ITodoListRepository _repository;
        private readonly ITodoListService _sut; 
        public TodoListServiceIntegrationTests()
        {

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);
            _repository = new TodoListRepository(_context);
            _sut = new TodoListService(_repository);
        }

        [Fact]
        public async Task CreateTodoListAsync_ShouldCreateAndSaveListInDatabase()
        {
            var ownerId = Guid.NewGuid();
            var listName = "My Real List";
            var createdList = await _sut.CreateTodoListAsync(listName, ownerId);
            var listInDb = await _context.TodoLists.FindAsync(createdList.Id);
            listInDb.Should().NotBeNull();
            listInDb.Name.Should().Be(listName);
            listInDb.OwnerId.Should().Be(ownerId);
        }

        [Fact]
        public async Task DeleteTodoListAsync_ShouldThrowAccessDeniedException_WhenUserIsNotOwner()
        {
            var ownerId = Guid.NewGuid();
            var nonOwnerId = Guid.NewGuid();
            var todoList = new TodoList { Id = Guid.NewGuid(), Name = "Protected List", OwnerId = ownerId };
            _context.TodoLists.Add(todoList);
            await _context.SaveChangesAsync();
            Func<Task> act = async () => await _sut.DeleteTodoListAsync(todoList.Id, nonOwnerId);

            await act.Should().ThrowAsync<AccessDeniedException>()
                .WithMessage("Тільки власник може видалити список.");
            (await _context.TodoLists.CountAsync()).Should().Be(1);
        }

        [Fact]
        public async Task DeleteTodoListAsync_ShouldDeleteList_WhenUserIsOwner()
        {
            var ownerId = Guid.NewGuid();
            var todoList = new TodoList { Id = Guid.NewGuid(), Name = "List to Delete", OwnerId = ownerId };
            _context.TodoLists.Add(todoList);
            await _context.SaveChangesAsync();
            await _sut.DeleteTodoListAsync(todoList.Id, ownerId);
            var listInDb = await _context.TodoLists.FindAsync(todoList.Id);
            listInDb.Should().BeNull();
        }

        [Fact]
        public async Task AddShareAsync_ShouldThrowDomainValidationException_WhenShareLimitIsExceeded()
        {
            var ownerId = Guid.NewGuid();
            var todoList = new TodoList { Id = Guid.NewGuid(), Name = "Shared List", OwnerId = ownerId };
            todoList.SharedWithUsers.Add(new TodoListShare { UserId = Guid.NewGuid() });
            todoList.SharedWithUsers.Add(new TodoListShare { UserId = Guid.NewGuid() });
            todoList.SharedWithUsers.Add(new TodoListShare { UserId = Guid.NewGuid() });

            _context.TodoLists.Add(todoList);
            await _context.SaveChangesAsync();

            var fourthUserId = Guid.NewGuid();
            Func<Task> act = async () => await _sut.AddShareAsync(todoList.Id, fourthUserId, ownerId);

            // Assert
            await act.Should().ThrowAsync<DomainValidationException>()
                .WithMessage("Список не може бути доступний для більш ніж 3 користувачів.");
        }

        [Fact]
        public async Task GetTodoListsForUserAsync_ShouldReturnOnlyAccessibleLists()
        {
            // Arrange
            var user1Id = Guid.NewGuid();
            var user2Id = Guid.NewGuid();
            _context.TodoLists.Add(new TodoList { Id = Guid.NewGuid(), Name = "User1 Own List", OwnerId = user1Id, CreatedAt = DateTime.UtcNow.AddMinutes(-1) });

            var sharedList = new TodoList { Id = Guid.NewGuid(), Name = "Shared With User1 List", OwnerId = user2Id, CreatedAt = DateTime.UtcNow.AddMinutes(-2) };
            sharedList.SharedWithUsers.Add(new TodoListShare { UserId = user1Id });
            _context.TodoLists.Add(sharedList);
            _context.TodoLists.Add(new TodoList { Id = Guid.NewGuid(), Name = "User2 Private List", OwnerId = user2Id, CreatedAt = DateTime.UtcNow.AddMinutes(-3) });
            await _context.SaveChangesAsync();
            var (resultLists, totalCount) = await _sut.GetTodoListsForUserAsync(user1Id, 1, 10);
            totalCount.Should().Be(2);
            resultLists.Should().HaveCount(2);
            resultLists.Should().Contain(l => l.Name == "User1 Own List");
            resultLists.Should().Contain(l => l.Name == "Shared With User1 List");
            resultLists.Should().NotContain(l => l.Name == "User2 Private List");
        }
    }
}