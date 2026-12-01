using CodeFirstDemo.Data;
using CodeFirstDemo.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.Eventing.Reader;
using System.Linq;

namespace CodeFirstDemo.Controllers
{
    public class CourseController : Controller
    {
        private readonly ApplicationDbContext context;
        public CourseController(ApplicationDbContext context)
        {
            this.context = context;
        }
        public IActionResult Index()
        {
            var course = context.Course.ToList();
            return View(course);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult create(Course course)
        {
            if (ModelState.IsValid)
            {
                context.Course.Add(course);
                context.SaveChanges();
                TempData["Message"] = "course successfullay add";
                return RedirectToAction("Index");
            }
            return View(course);
        }
        public IActionResult Details(int? id)
        {
            if (id != null)
            {
                var course = context.Course.FirstOrDefault(X => X.Id == id);
                if (course != null)
                {
                    return View(course);
                }
                else
                {
                    TempData["Message"] = "Invalide course Id...";
                }
            }
            TempData["Message"] = "please provide Id To View Details...";
            return RedirectToAction("Index");
        }
        public IActionResult Edit(int? id)
        {
            if (id != null)
            {
                var course = context.Course.FirstOrDefault(x => x.Id == id);
                if (course != null)
                {
                    return View(course);
                }
                else
                {
                    TempData["Message"] = "Invalid course Id...";
                }
            }
            else
            {
                TempData["Message"] = "Plese Provide Id To Edit Details...";
            }
            return RedirectToAction("Index");
            
        }
        [HttpPost]
        public IActionResult Edit(Course course)
        {
            if(ModelState.IsValid)
            {
                context.Course.Update(course);
                context.SaveChanges();
                TempData["Message"] = "course successfullay Update...";
                return RedirectToAction("Index");
            }
            return View(course);
        }
        public IActionResult Delete(int? id)
        {
            if (id != null)
            {
                var course = context.Course.FirstOrDefault(x => x.Id == id);
                if (course != null)
                {
                    return View(course);
                }
                else
                {
                    TempData["Message"] = "Invalid course Id...";
                }
            }
            else
            {
                TempData["Message"] = "Plese Provide Id To Delete Details...";
            }
            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult Delete(Course course)
        {
            if(course!=null)
            {
                context.Course.Remove(course);
                context.SaveChanges();
                TempData["Message"] = "Succesfully Delete...";
                return RedirectToAction("Index");

            }
                TempData["Message"] = "Someting Went Wrong...";
            return RedirectToAction("Index");
        }

    }
    
}
