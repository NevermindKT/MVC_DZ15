using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace MVC_Identity_Notes.Models
{
    public class Note
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите заголовок")]
        public string Title { get; set; }

        public string Content { get; set; }

        [BindNever]
        public string? UserId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
