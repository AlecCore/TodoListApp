using Microsoft.AspNetCore.Mvc;
using TodoListApp.Api.Dtos;
using TodoListApp.Core.Interfaces;

namespace TodoListApp.Api.Controllers
{
    [ApiController]
    [Route("api/todolists")]
    public class TodoListsController : ControllerBase
    {
        private readonly ITodoListService _todoListService;
        private readonly ILogger<TodoListsController> _logger;

        public TodoListsController(ITodoListService todoListService, ILogger<TodoListsController> logger)
        {
            _todoListService = todoListService;
            _logger = logger;
        }

        private Guid GetCurrentUserId()
        {
            if (Request.Headers.TryGetValue("X-User-Id", out var userIdHeader) && Guid.TryParse(userIdHeader, out var userId))
            {
                return userId;
            }
            throw new InvalidOperationException("Заголовок X-User-Id не знайдено або має невірний формат.");
        }

        [HttpPost]
        public async Task<IActionResult> CreateTodoList([FromBody] CreateTodoListDto createDto)
        {
            var ownerId = GetCurrentUserId();
            var todoList = await _todoListService.CreateTodoListAsync(createDto.Name, ownerId);
            
            _logger.LogInformation("New TodoList created with ID {TodoListId} by user {UserId}", todoList.Id, ownerId);

            var resultDto = new TodoListDetailsDto { Id = todoList.Id, Name = todoList.Name, OwnerId = todoList.OwnerId, CreatedAt = todoList.CreatedAt };
            return CreatedAtAction(nameof(GetTodoListById), new { id = todoList.Id }, resultDto);
        }
        
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTodoList(Guid id, [FromBody] UpdateTodoListDto updateDto)
        {
            var currentUserId = GetCurrentUserId();
            await _todoListService.UpdateTodoListAsync(id, updateDto.Name, currentUserId);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTodoList(Guid id)
        {
            var currentUserId = GetCurrentUserId();
            await _todoListService.DeleteTodoListAsync(id, currentUserId);
            return NoContent();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTodoListById(Guid id)
        {
            var currentUserId = GetCurrentUserId();
            var todoList = await _todoListService.GetTodoListByIdAsync(id, currentUserId);
            var dto = new TodoListDetailsDto { Id = todoList.Id, Name = todoList.Name, OwnerId = todoList.OwnerId, CreatedAt = todoList.CreatedAt };
            return Ok(dto);
        }

        [HttpGet]
        public async Task<IActionResult> GetTodoLists([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var userId = GetCurrentUserId();
            var (lists, totalItems) = await _todoListService.GetTodoListsForUserAsync(userId, pageNumber, pageSize);
            
            var dtos = lists.Select(l => new TodoListSummaryDto { Id = l.Id, Name = l.Name }).ToList();
            
            return Ok(new { Items = dtos, TotalItems = totalItems, PageNumber = pageNumber, PageSize = pageSize });
        }

        [HttpPost("{id}/shares")]
        public async Task<IActionResult> ShareTodoList(Guid id, [FromBody] ShareWithUserDto shareDto)
        {
            var currentUserId = GetCurrentUserId();
            await _todoListService.AddShareAsync(id, shareDto.UserId, currentUserId);
            return Ok();
        }

        [HttpGet("{id}/shares")]
        public async Task<IActionResult> GetTodoListShares(Guid id)
        {
            var currentUserId = GetCurrentUserId();
            var shares = await _todoListService.GetSharesAsync(id, currentUserId);
            var dtos = shares.Select(s => new TodoListShareDto { TodoListId = s.TodoListId, UserId = s.UserId });
            return Ok(dtos);
        }
        
        [HttpDelete("{id}/shares/{userId}")]
        public async Task<IActionResult> RemoveTodoListShare(Guid id, Guid userId)
        {
            var currentUserId = GetCurrentUserId();
            await _todoListService.RemoveShareAsync(id, userId, currentUserId);
            return NoContent();
        }
    }
}
