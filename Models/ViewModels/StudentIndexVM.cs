using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StudentMgmtSystem.Models.Entities;

namespace StudentMgmtSystem.Models.ViewModels
{
    public class StudentIndexVM
    {
        public List<Student> Students { get; set; } = null!;
        public int TotalCount { get; set; }
    }
}