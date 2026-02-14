using Microsoft.AspNetCore.Mvc;
using NavkarStudent.BussenesLayer.IServices;
using NavkarStudentModel.Models;
using NavkarStudentModel.ViewModels;

namespace NavkarStudent.PresentationLayer.Controllers
{
    public class StudentController : Controller
    {
        private readonly IService _service;

        public StudentController(IService service)
        {
            _service = service;
        }

        // LIST + FORM
        [HttpGet]
        public IActionResult Create()
        {
            var vm = new StudentPageViewModel()
            {
                Student = new Student(),
                GetStudents = _service.GetAll()
            };
            return View(vm);
        }

        // CREATE
        [HttpPost]
        public IActionResult Create(StudentPageViewModel vm)
        {
            if (vm.UploadFile != null)
            {
                if (vm.UploadFile.ContentType != "application/pdf")
                {
                    ModelState.AddModelError("", "Only PDF allowed");
                    vm.GetStudents = _service.GetAll();
                    return View(vm);
                }

                using (var ms = new MemoryStream())
                {
                    vm.UploadFile.CopyTo(ms);
                    vm.Student.FileData = ms.ToArray();
                }

                vm.Student.FileName = vm.UploadFile.FileName;
                vm.Student.ContentType = vm.UploadFile.ContentType;
            }

            _service.Create(vm.Student);

            return RedirectToAction("Create");
        }

        // GET BY ID (Edit)
        public IActionResult GetById(int id)
        {
            var vm = new StudentPageViewModel()
            {
                Student = _service.GetById(id),
                GetStudents = _service.GetAll()
            };

            return View("Create", vm);
        }

        // UPDATE
        [HttpPost]
        public IActionResult Update(StudentPageViewModel vm)
        {
            if (vm.UploadFile != null)
            {
                using (var ms = new MemoryStream())
                {
                    vm.UploadFile.CopyTo(ms);
                    vm.Student.FileData = ms.ToArray();
                }

                vm.Student.FileName = vm.UploadFile.FileName;
                vm.Student.ContentType = vm.UploadFile.ContentType;
            }

            _service.Update(vm.Student);

            return RedirectToAction("Create");
        }

        // DELETE
        public IActionResult Delete(int id)
        {
            _service.Delete(id);
            return RedirectToAction("Create");
        }

        // VIEW PDF
        public IActionResult ViewFile(int id)
        {
            var student = _service.GetById(id);

            if (student.FileData == null)
                return NotFound();

            return File(student.FileData, student.ContentType);
        }
    }
    
}
