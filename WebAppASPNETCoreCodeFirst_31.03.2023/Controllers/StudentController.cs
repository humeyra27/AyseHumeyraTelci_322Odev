using Microsoft.AspNetCore.Mvc;
using WebAppCoreMVCCodeFirst._24._03._2023_22.Models;

namespace WebAppASPNETCoreCodeFirst_31._03._2023.Controllers
{
    public class StudentController : Controller
    {
        Context c = new Context();

        public IActionResult Index()
        {
            var values = c.Students.ToList();

            return View(values);
        }
        [HttpGet]
        public IActionResult newStudent()
        {
            return View();
        }

        [HttpPost]
        public IActionResult newStudent(Student d)
        {
            c.Students.Add(d);
            c.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult removeStudent(int id)
        {
            var student = c.Students.Find(id);

            if (student == null)
            {
                return RedirectToAction("Index");
            }
            else
            {
                c.Students.Remove(student);
                c.SaveChanges();
                return RedirectToAction("Index");
            }
        }

        public IActionResult updateStudents(int id)
        {
            var dept = c.Students.Find(id);
            //c.Departments.Remove(dept);
            //c.SaveChanges();
            return View("updateStudents", dept);
        }

        public IActionResult updateSaveStudents(Student d)
        {
            var dept = c.Students.Find(d.StudentdsID);
            dept.StudentdsName = d.StudentdsName;
            c.SaveChanges();

            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult ViewStudent(int id)
        {
            var studentInfo = c.Students.Find(id);

            return View("ViewStudent", studentInfo);
        }
    }
}
