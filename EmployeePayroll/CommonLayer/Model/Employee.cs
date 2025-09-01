using System;
using System.ComponentModel.DataAnnotations;

namespace CommonLayer.Model
{
    public class Employee
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; }

        [Required, StringLength(10)]
        public string Gender { get; set; }

        [Required, StringLength(100)]
        public string Department { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Salary { get; set; }

        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        public string? ProfileImage { get; set; }
        public string? Notes { get; set; }
    }
}
