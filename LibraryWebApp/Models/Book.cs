using System.ComponentModel.DataAnnotations;

namespace LibraryWebApp.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Назва книги обов'язкова")]
        [StringLength(200, ErrorMessage = "Назва не може перевищувати 200 символів")]
        [Display(Name = "Назва книги")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "ISBN обов'язковий")]
        [StringLength(13, MinimumLength = 10, ErrorMessage = "ISBN має бути від 10 до 13 символів")]
        [Display(Name = "ISBN")]
        public string ISBN { get; set; } = string.Empty;

        [Range(1000, 2026, ErrorMessage = "Рік публікації має бути від 1000 до 2026")]
        [Display(Name = "Рік публікації")]
        public int PublicationYear { get; set; }

        [Range(0, 10000, ErrorMessage = "Кількість сторінок має бути від 0 до 10000")]
        [Display(Name = "Кількість сторінок")]
        public int Pages { get; set; }

        [Display(Name = "Автор")]
        public int AuthorId { get; set; }

        public Author? Author { get; set; }
    }
}