using Abp.Domain.Entities.Auditing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InternProject.Library
{
    public class Book : FullAuditedEntity<int>
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string ISBN { get; set; }
        public int AuthorId { get; set; }
        public int PublisherId { get; set; }
        public int PublishYear { get; set; }
        public int TotalBooks { get; set; }
        public string CoverImage { get; set; }

        // ForeignKey
        public Author Author { get; set; }
        public Publisher Publisher { get; set; }
        public ICollection<BookCategory> BookCategories { get; set; }
    }
}
