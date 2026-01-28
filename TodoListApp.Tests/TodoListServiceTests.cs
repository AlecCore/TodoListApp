using Moq;
using FluentAssertions;
using TodoListApp.Core.Interfaces;
using TodoListApp.Core.Services;
using TodoListApp.Core.Entities;
using TodoListApp.Core.Exceptions;
using Xunit;

namespace TodoListApp.Tests
{
    public class TodoListServiceTests
    {
        private readonly Mock<ITodoListRepository> _repositoryMock;
        private readonly TodoListService _sut; // System Under Test

        public TodoListServiceTests()
        {
            _repositoryMock = new Mock<ITodoListRepository>();
            _sut = new TodoListService(_repositoryMock.Object);
        }

        [Fact]
        public async Task DeleteTodoListAsync_ShouldThrowAccessDeniedException_WhenUserIsNotOwner()
        {
            var ownerId = Guid.NewGuid();
            var nonOwnerId = Guid.NewGuid();
            var todoListId = Guid.NewGuid();
            var todoList = new TodoList { Id = todoListId, OwnerId = ownerId, Name = "Test List" };

            _repositoryMock.Setup(r => r.GetByIdAsync(todoListId)).ReturnsAsync(todoList);
            Func<Task> act = async () => await _sut.DeleteTodoListAsync(todoListId, nonOwnerId);
            await act.Should().ThrowAsync<AccessDeniedException>()
                .WithMessage("Тільки власник може видалити список.");
        }

        [Fact]
        public async Task AddShareAsync_ShouldThrowDomainValidationException_WhenShareLimitIsExceeded()
        {
            var ownerId = Guid.NewGuid();
            var todoListId = Guid.NewGuid();
            var userToShareWithId = Guid.NewGuid();
            var todoList = new TodoList { Id = todoListId, OwnerId = ownerId, Name = "Test List" };

            _repositoryMock.Setup(r => r.GetByIdAsync(todoListId)).ReturnsAsync(todoList);
            _repositoryMock.Setup(r => r.UserHasAccessAsync(todoListId, ownerId)).ReturnsAsync(true);
            _repositoryMock.Setup(r => r.GetSharedUsersCountAsync(todoListId)).ReturnsAsync(3); // Limit is 3

            Func<Task> act = async () => await _sut.AddShareAsync(todoListId, userToShareWithId, ownerId);
            await act.Should().ThrowAsync<DomainValidationException>()
                .WithMessage("Список не може бути доступний для більш ніж 3 користувачів.");
        }
    }
}