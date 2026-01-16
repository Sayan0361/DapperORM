using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Dapper.Models
{
    public class Employee
    {
        [Required(ErrorMessage = "This field is required")]
        public int EmployeeID { get; set; }
        public string Name { get; set; }
        [Required(ErrorMessage = "This field is required")]
        public string Position { get; set; }
        [Required(ErrorMessage = "This field is required")]
        public int Age { get; set; }
        [Required(ErrorMessage = "This field is required")]
        public int Salary { get; set; }
    }
}