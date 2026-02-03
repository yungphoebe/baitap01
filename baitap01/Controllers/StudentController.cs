using baitap01.Models;
using Microsoft.AspNetCore.Mvc;

namespace baitap01.Controllers
{
    public class StudentController : Controller
    {
        // Static list to store registered students across requests
        private static List<Student> registeredStudents = new List<Student>();

        // GET: Student/Index - Display registration form
        public IActionResult Index()
        {
            return View();
        }

        // POST: Student/ShowKQ - Process registration and show results
        [HttpPost]
        public IActionResult ShowKQ(Student student)
        {
            if (ModelState.IsValid)
            {
                // Add student to the list
                registeredStudents.Add(student);

                // Calculate statistics by major
                var majorStats = registeredStudents
                    .GroupBy(s => s.Chuyennganh)
                    .Select(g => new { Major = g.Key, Count = g.Count() })
                    .ToList();

                // Pass data to view
                ViewBag.Student = student;
                ViewBag.MajorStats = majorStats;

                return View();
            }

            return View("Index", student);
        }
    }
}
