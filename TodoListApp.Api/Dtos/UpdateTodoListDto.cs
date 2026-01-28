using System.ComponentModel.DataAnnotations;

namespace TodoListApp.Api.Dtos
{
    public class UpdateTodoListDto
    {
        [Required(ErrorMessage = "Назва списку є обов'язковою")]
        [StringLength(255, MinimumLength = 1, ErrorMessage = "Довжина назви має бути від 1 до 255 символів")]
        public string Name { get; set; } = string.Empty;
    }
}
