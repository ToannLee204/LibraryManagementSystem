using Abp.Domain.Entities;
using System;

namespace InternProject.Library
{
    public class Notification : Entity<int>
    {
        public int ReaderId { get; set; }
        public string Type { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public bool IsRead { get; set; } = false;
        public DateTime CreatedDate { get; set; }

        public Reader Reader { get; set; }
    }
}