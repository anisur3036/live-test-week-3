using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentMgmtSystem.Data;
using StudentMgmtSystem.Models.Entities;
using StudentMgmtSystem.Models.ViewModels;

namespace StudentMgmtSystem.Controllers
{
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string searchName)
        {
            ViewBag.SearchName = searchName;

            var query = from s in _context.Students
                        where s.Age > 18
                        select s;

            if (!string.IsNullOrEmpty(searchName))
            {
                query = from s in query
                        where s.FristName.Contains(searchName) || s.LastName.Contains(searchName)
                        select s;
            }

            int studentCount = query.Count();

            var model = new StudentIndexVM
            {
                Students = await query.ToListAsync(),
                TotalCount = studentCount
            };

            return View(model);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateStudentVM student)
        {
            if (!ModelState.IsValid)
                return View(student);

            var newStudent = new Student
            {
                FristName = student.FirstName,
                LastName = student.LastName,
                Email = student.Email,
                Age = student.Age
            };

            await _context.Students.AddAsync(newStudent);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}