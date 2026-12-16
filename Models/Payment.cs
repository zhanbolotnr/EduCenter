using System;
using System.Collections.Generic;
using System.Text;

namespace EduCenter.Models
{
    public class Payment : IEntity
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public decimal Amount { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public DateTime PaidAt { get; set; }
        public string? Comment { get; set; }

    }
}
