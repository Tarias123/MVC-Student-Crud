using Microsoft.AspNetCore.Mvc;
using Mvc_Ejemplo.Domain.Entities;
using Mvc_Ejemplo.Infrastructure.Contex;

namespace MVC_Ejemplo.web.Controllers
{
    public class StudentController : Controller
    {
        private readonly AppDbContext _db;

        public StudentController(AppDbContext db)
        {
            _db = db;
        }

        //Procedimiento para mostrar la vista de estudiantes
        public IActionResult Index()
        {
            var students = _db.Students.ToList();
            return View(students);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Store(Student student)
        {
            if (ModelState.IsValid)
            {
                _db.Students.Add(student);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View("Create");

        }

        public IActionResult Edit(int id)
        {
            Student? Students = _db.Students.SingleOrDefault(s => s.Id == id);
            if(Students == null)
            {
                return NotFound();
            }
            return View(Students);
        }

        [HttpPost]
        public IActionResult Update(Student student)
        {
            if (!ModelState.IsValid && student.Id <0 )
            {
                return View("Edit", student);
            }

            _db.Students.Update(student);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }


        public IActionResult Delete(int id)
        {
            Student? Students = _db.Students.SingleOrDefault(s => s.Id == id);
            if(Students == null)
            {
                return NotFound();
            }
            return View(Students);
         }

        [HttpPost]
        public IActionResult Destroy(Student student)
        {
            if(ModelState.IsValid)
            {
                _db.Students.Remove(student);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View("Delete", student);
        }

    }
}
