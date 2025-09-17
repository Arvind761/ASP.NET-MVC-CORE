using ASPCOREPRACTICE.Models;
using ASPCOREPRACTICE.Repository;
using Microsoft.AspNetCore.Mvc;

namespace ASPCOREPRACTICE.Controllers
{
    public class HomeController : Controller
    {
        public readonly ILogger<HomeController> _logger;
        public readonly StudentRepository _studentRepository;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
            _studentRepository = new StudentRepository();
        }
        public List<StudentModel> getAllStudents()
        {
            return _studentRepository.getAllStudents();
        }

        public StudentModel getById(int id)
        {
            return _studentRepository.getStudentById(id);
        }
                                                               
        public IActionResult Index()
        {
            //List<StudentModel> students = new List<StudentModel>
            //{
            //    new StudentModel{ Sid=101,Name="Arvind",Gender="Male",Age=23},
            //    new StudentModel{ Sid=102,Name="Rahul",Gender="Male",Age=23},
            //    new StudentModel{ Sid=103,Name="Piyush",Gender="Male",Age=43},
            //    new StudentModel{ Sid=104,Name="Radha",Gender="FeMale",Age=16},
            //    new StudentModel{ Sid=105,Name="Rajni",Gender="FeMale",Age=22},
            //};
            //ViewData["MyStudent"]=students;

            return View();
        }
    }
}
