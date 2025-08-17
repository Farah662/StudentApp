using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentApp.Models;

namespace StudentApp.Controllers
{
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext db;

        public StudentController(ApplicationDbContext context)
        {
            db = context;
        }

      
        public IActionResult Index()
        {
            var data = db.Students.ToList(); 
            return View(data);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        
        [HttpPost]
        public IActionResult Create(Student s)
        {
            db.Students.Add(s);   
            db.SaveChanges();       
            ViewBag.Message = "Student Added Successfully!";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var data = db.Students.Find(id);
            return View(data);
        }

        
        [HttpPost]
        public IActionResult Edit(Student s)
        {
            db.Students.Update(s);   
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var data = db.Students.Find(id);
            return View(data);
        }

        
        [HttpPost]
        public IActionResult DeleteConfirm(int id)
        {
            var data = db.Students.Find(id);
            db.Students.Remove(data);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

     
        public IActionResult Details(int id)
        {
            var data = db.Students.Find(id);
            return View(data);
        }
    }
}

