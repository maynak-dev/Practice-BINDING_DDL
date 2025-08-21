using System.Diagnostics;
using BINDING_DDL.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BINDING_DDL.Controllers
{
    public class HomeController : Controller
    {
        private readonly MyStudentDbContext context;

        public HomeController(MyStudentDbContext context)
        {
            this.context = context;
        }

        private StudentModel BindDDL()
        {
            StudentModel stdModel = new StudentModel();
            stdModel.StudentsList = new List<SelectListItem>();
            var data = context.Students.ToList();
            foreach (var item in data)
            {
                stdModel.StudentsList.Add(new SelectListItem
                {
                    Text = item.StudentName,
                    Value = item.Id.ToString()
                });
            }
            return stdModel;
        }

        public IActionResult Index()
        {
            var std = BindDDL();
            return View(std);
        }

        [HttpPost]
        public IActionResult Index(StudentModel std)
        {
            var student = context.Students.Where(x => x.Id == std.Id).FirstOrDefault();
            if (student != null)
            {
                ViewBag.StudentName = student.StudentName;
                ViewBag.StudentGender = student.StudentGender;
                ViewBag.Age = student.Age;
                ViewBag.Standard = student.Standard;
            }
            else
            {
                ViewBag.ErrorMessage = "Student not found.";
            }
            var myStd = BindDDL();
            return View(myStd);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
