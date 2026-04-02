using Microsoft.AspNetCore.Mvc;
using MVC07.Models;
using MVC07.Repositories;
using MVC07.Services;
using Microsoft.AspNetCore.Authorization;


namespace MVC07.Controllers
{

    public class EmployeeController : Controller
    {
        #region Refactor Create Action

        private readonly IUnitOfWork _unit;
        private readonly Attachment_Service _attach;

        public EmployeeController(IUnitOfWork unit, Attachment_Service attach)
        {
            _unit = unit;
            _attach = attach;
        }

        public IActionResult Index()
        {
            return View(_unit.Employees);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(EmployeeSystem emp, IFormFile file)
        {
            if (!ModelState.IsValid)
                return View(emp);

            if (file != null)
            {
                emp.ImagePath = _attach.Upload(file);
            }

            _unit.Employees.Add(emp);
            _unit.Save();

            return RedirectToAction("Index");
        }
        #endregion

        #region Refactor Details Action

        public IActionResult Details(int id)
        {
            var emp = _unit.Employees.FirstOrDefault(e => e.Id == id);
            return View(emp);
        }
        #endregion

        #region Security Module

        [Authorize]
        public IActionResult Secure()
        {
            return View();
        }
        #endregion

    }
}
