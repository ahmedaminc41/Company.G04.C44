using Company.G04.BLL.Interfaces;
using Company.G04.BLL.Repositories;
using Company.G04.DAL.Models;
using Company.G04.PL.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace Company.G04.PL.Controllers
{
    // Mvc Controller
    // Departments/Index
    // CLR
    public class DepartmentsController : Controller
    {
        private readonly IDepartmentRepository _departmentRepository; // Null
        public DepartmentsController(IDepartmentRepository departmentRepository) // ASK From CLR Object From Type DepartmentRepository
        {
            _departmentRepository = departmentRepository;
        }


        [HttpGet]
        public IActionResult Index()
        {
            //DepartmentRepository departmentRepository = new DepartmentRepository();
            var result = _departmentRepository.GetAll();
            return View(result);
        }



        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Create(CreateDepartmentDto dto)
        {
            // ModelState
            if (ModelState.IsValid) 
            {
                // Add Data To Database

                // Mapping 

                var department = new Department()
                {
                    Code = dto.Code,
                    Name = dto.Name,
                    CreateAt = dto.CreateAt,
                };
                var count = _departmentRepository.Add(department);
                if (count > 0) 
                {
                    return RedirectToAction("Index", "Departments");
                }

            }
            return View(dto);
        }

    }
}
