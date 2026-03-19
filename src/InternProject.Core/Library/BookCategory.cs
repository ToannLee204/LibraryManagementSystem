using Abp.Domain.Entities;

namespace InternProject.Library
{
    public class BookCategory : Entity<int>
    {
        public int BookId { get; set; }
        public int CategoryId { get; set; }

        public Book Book { get; set; }
        public Category Category { get; set; }
    }
}