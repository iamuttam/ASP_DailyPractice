using System;
using System.ComponentModel.DataAnnotations;
namespace BusinessLayerDemo
{
    public class Employee

    {
        public int ID { get; set; }
        [StringLength(20, MinimumLength =5)]
        [Required]
        public string Name { get; set; }
        [Required]
        public string Gender { get; set; }
        [Required]
        public string City { get; set; }
        [Required]
        public DateTime ? DateOfBirth { get; set; }

    }
}
