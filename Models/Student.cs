using System;
using System.Collections.Generic;
using System.Text;

namespace EduCenter.Models
{
    public class Student : IEntity
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string Phone { get; set; } = "";
        public int GroupId { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }

    }
}
