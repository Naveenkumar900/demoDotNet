using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using myMvcApp.Models;
namespace myMvcApp.Controllers;
public class StudentController:Controller
{
    private readonly ILogger<HomeController> _logger;
    public StudentController(ILogger<HomeController>logger){
        _logger=logger;
    }
    [Route("Student/GetStudents/{id}/{isStudentExist}")]
    [ActionName("Student")]
    public IActionResult Index(int ID, bool isStudentExist){
        ViewBag.Id=ID;
        ViewBag.StudentExist=isStudentExist;
        Console.WriteLine(ViewData["Exist"]);
        return View();
    }
    [Route("Student/Create")]
    public IActionResult Create(){
        return View("StudentEdit");
    }
    [Route("Student/Submit")]
    [HttpPost]
    public IActionResult Submit(StudentModel student){
        return View("Success",student);
    }

}

