using System.ComponentModel.DataAnnotations;

namespace TodoListApp.Api.Dtos
{
    public class ShareWithUserDto
    {
        [Required(ErrorMessage = "Ідентифікатор користувача є обов'язковим")]
        public Guid UserId { get; set; }
    }
}
