using System;
using System.Collections.Generic;
using System.Text;

namespace EduCenter.Models
{
     public class StudyGroup : IEntity
    {
        public string Name { get; set; } = "";
        public int Id { get; set; }
        public string Teacher { get; set; } = "";
        public  decimal MonthlyFee { get; set; }
        public DateOnly StartDate { get; set; }

    }
}
