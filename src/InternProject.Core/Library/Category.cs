using Abp.Domain.Entities.Auditing;
using System.Collections.Generic;

namespace InternProject.Library
{
    public class Category : FullAuditedEntity<int>
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public ICollection<BookCategory> BookCategories { get; set; }
    }
}