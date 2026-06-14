using System.ComponentModel.DataAnnotations;

namespace LibraryWebApp.Models
{
    public class Author
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ім'я автора обов'язкове")]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Прізвище автора обов'язкове")]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        public DateTime BirthDate { get; set; }

        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}