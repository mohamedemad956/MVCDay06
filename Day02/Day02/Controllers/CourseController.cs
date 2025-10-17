using Day02.Models;
using Day02.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Day02.Controllers
{
    public class CourseController : Controller
    {
        CourseBL courseBL = new CourseBL();
        DepartmentBL departmentBL = new DepartmentBL();
        public IActionResult Index()
        {
            var courses = courseBL.GetAll();

            var vmList = courses.Select(c => new CourseDeptViewModel
            {
                Id = c.Id,
                Name = c.Name,
                Degree = c.Degree,
                MinDegree = c.MinDegree,
                DepartmentName = c.Department?.Name
            }).ToList();

            return View(vmList);
        }

        // 🟢 Add (GET)
        [HttpGet]
        public IActionResult Add()
        {
            var vm = new CourseDeptViewModel
            {
                DeptList = new SelectList(departmentBL.GetAll(), "Id", "Name")
            };
            return View(vm);
        }

        // 🟢 Add (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(CourseDeptViewModel model)
        {
            if (ModelState.IsValid)
            {
                var course = new Course
                {
                    Name = model.Name,
                    Degree = model.Degree,
                    MinDegree = model.MinDegree,
                    DepartmentId = model.DepartmentId
                };

                courseBL.Add(course);
                return RedirectToAction(nameof(Index));
            }

            model.DeptList = new SelectList(departmentBL.GetAll(), "Id", "Name");
            return View(model);
        }

        // 🟡 Edit (GET)
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var course = courseBL.GetById(id);
            if (course == null)
                return NotFound();

            var vm = new CourseDeptViewModel
            {
                Id = course.Id,
                Name = course.Name,
                Degree = course.Degree,
                MinDegree = course.MinDegree,
                DepartmentId = course.DepartmentId,
                DeptList = new SelectList(departmentBL.GetAll(), "Id", "Name", course.DepartmentId)
            };

            return View(vm);
        }

        // 🟡 Edit (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(CourseDeptViewModel model)
        {
            if (ModelState.IsValid)
            {
                var course = courseBL.GetById(model.Id);
                if (course == null)
                    return NotFound();

                course.Name = model.Name;
                course.Degree = model.Degree;
                course.MinDegree = model.MinDegree;
                course.DepartmentId = model.DepartmentId;

                courseBL.Update(course);
                return RedirectToAction(nameof(Index));
            }

            model.DeptList = new SelectList(departmentBL.GetAll(), "Id", "Name", model.DepartmentId);
            return View(model);
        }

        // GET: Course/Delete/5
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var course = courseBL.GetById(id);
            if (course == null)
                return NotFound();

            var vm = new CourseDeptViewModel
            {
                Id = course.Id,
                Name = course.Name,
                Degree = course.Degree,
                MinDegree = course.MinDegree,
                DepartmentName = course.Department?.Name
            };

            return View(vm); // Views/Course/Delete.cshtml
        }

        // POST: Course/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            // Optional: check if exists
            var course = courseBL.GetById(id);
            if (course == null)
                return NotFound();

            courseBL.Delete(id);
            return RedirectToAction(nameof(Index));
        }


        // 🔍 Details
        public IActionResult Details(int id)
        {
            var course = courseBL.GetById(id);
            if (course == null)
                return NotFound();

            var vm = new CourseDeptViewModel
            {
                Id = course.Id,
                Name = course.Name,
                Degree = course.Degree,
                MinDegree = course.MinDegree,
                DepartmentName = course.Department?.Name
            };

            return View(vm);
        }
    }
}
