using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace StudentMgmtSystem.Models.Entities
{
    public class Student
    {
        [Key]
        public int Id { get; set; }
        public required string FristName { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public int Age { get; set; }
    }
}