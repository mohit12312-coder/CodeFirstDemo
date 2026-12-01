using CodeFirstDemo.Data;
using Microsoft.AspNetCore.Mvc;
using CodeFirstDemo.Models;
using System.Linq;

namespace CodeFirstDemo.Controllers
{
    public class StudentController : Controller
    {
        public readonly ApplicationDbContext Context;
        public StudentController(ApplicationDbContext context)
        {
            this.Context = context;
        }
        // GET: StudentController
        public ActionResult Index()
        {
            var studemts = Context.Student.ToList();
            return View(studemts);
        }

        // GET: StudentController/Details/5
        public ActionResult Details(int? rollno)
        {
            if (rollno == null)
                return NotFound();
            {
                var student = Context.Student.Find(rollno);
                if (student == null)
                    return NotFound();
                {
                    return View(student);
                }
            }
        }
        // GET: StudentController/Create
        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        // POST: StudentController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Student student)
        { 
             if(ModelState.IsValid)
            {
                Context.Student.Add(student);
                Context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        // GET: StudentController/Edit/5
        [HttpGet]
        public ActionResult Edit(int? rollno)
        {
            if (rollno == null)
                return NotFound();
            var student = Context.Student.Find(rollno);
            if (student == null)
                return NotFound();
            return View(student);
        }

        // POST: StudentController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int rollno, Student student)
        {
            if (rollno != student.rollno)
                return NotFound();
            if (ModelState.IsValid)
            {
                Context.Student.Update(student);
                Context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        // GET: StudentController/Delete/5
        [HttpGet]
        public ActionResult Delete(int? rollno)
        {
            if (rollno == null)
                return NotFound();
            var student = Context.Student.Find(rollno);
            if (student == null)
                return NotFound();
          return View(student);
        }

        // POST: StudentController/Delete/5
        [HttpPost,ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int rollno)
        {
            var student = Context.Student.Find(rollno);
            if (student != null)
            {
                Context.Student.Remove(student);
                Context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
