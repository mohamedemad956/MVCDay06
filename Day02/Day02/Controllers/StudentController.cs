using Day02.Models;
using Day02.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Day02.Controllers
{
    public class StudentController : Controller
    {
            StudentBL studentBL = new StudentBL();
        DepartmentBL departmentBL = new DepartmentBL();
        StuCrsResBL resultBL = new StuCrsResBL();

        public IActionResult ShowAll()
        {
            List<Student> StudList = studentBL.GetAll();
            return View("ShowAll",StudList);    
        }
        [HttpGet]
        public IActionResult Add()
        {

            List<Department> DeptList = departmentBL.GetAll();
            StudDeptViewModel SDVM = new StudDeptViewModel()
            {
                DeptList = DeptList
            };
            return View("Add", SDVM);
        }
        [HttpPost]
        public IActionResult SaveAdd(Student student)
        {
            if(student.Name!=null&&student.DepartmentId!=0)
            {
                studentBL.AddStud(student);
                return RedirectToAction(nameof(ShowAll));
               
                var vm = new StudDeptViewModel
                {
                    Id = student.Id,
                    Name = student.Name,
                    Age=student.Age,
                    DepartmentId = student.DepartmentId,
                    DeptList = departmentBL.GetAll()
                };
            }
            return View("Add",student);
        }

        public IActionResult Edit(int id)
        {
            Student student=studentBL.GetById(id);
            List<Department> DeptList = departmentBL.GetAll();
            StudDeptViewModel SDVM = new StudDeptViewModel()
            {
                Id=student.Id,
                Name=student.Name,
                Age=student.Age,
                DepartmentId=student.DepartmentId,
                DeptList=DeptList
                
            };
            return View("Edit",SDVM);
        }
        [HttpPost]
        public IActionResult SaveEdit(Student student, int id)
        {
            if (student.Name != null)
            {
                Student oldstud = studentBL.GetById(id);
                oldstud.Name = student.Name;
                oldstud.Age = student.Age;
                oldstud.DepartmentId = student.DepartmentId;
                studentBL.SaveInDB();
                return RedirectToAction(nameof(ShowAll));
            }
            return View("Edit", student);
        }
        public IActionResult Delete(int id)
        {
            return View("Delete",studentBL.GetById(id));
        }
        [HttpPost]
        public IActionResult ConfirmDelete(Student student,int id)
        {
            Student student1 = studentBL.GetById(id);
            if(student1!=null)
            {
                studentBL.Delete(student1);
                return RedirectToAction(nameof(ShowAll));
            }
            return NotFound();
        }
        public IActionResult ShowDetails(int id)
        {
            Student student = studentBL.GetById(id);
            return View("ShowDetails", student);
        }
        public IActionResult ShowDegree(int studentId, int courseId)
        {
            var result = resultBL.GetStudentCourseResult(studentId, courseId);
            if (result == null)
                return NotFound();

            var vm = new StudentCourseDegreeViewModel
            {
                StudentName = result.Student.Name,
                CourseName = result.Course.Name,
                Degree = result.Grade,
                DegreeColor = result.Grade >= result.Course.MinDegree ? "green" : "red"
            };

            return View("ShowDegree", vm);
        }

    }
}
