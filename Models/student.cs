using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace mvc.net_b.Models
{
    public class student
    {
        [Key]
        [Required]
        public int studentId { get; set; }

        [Required(ErrorMessage = "enter the name")]
        public string studentName { get; set; }

        public string studentcity { get; set; }
    }
}