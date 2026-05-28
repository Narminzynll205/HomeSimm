using HomeSim.DAL;
using HomeSim.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HomeSim.Areas.Admin.Controllers
{
    [Area ("Admin")]
    [Authorize(Roles = "Admin, Superadmin")]
    public class EmployeeController : Controller
    {
        private readonly AppDbContext _db;
        public EmployeeController(AppDbContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            var employees = await _db.Employees
           .Include(e => e.position)
           .ToListAsync();

            return View(employees);
        }
        public IActionResult Create()
        {
            ViewBag.Positions = _db.Positions.ToList();
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Create(Employee employee)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Positions = _db.Positions.ToList();
                return View(employee);
            }

            await _db.Employees.AddAsync(employee);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Update(int id)
        {
            var employee = await _db.Employees.FindAsync(id);

            if (employee == null) return NotFound();

            ViewBag.Positions = _db.Positions.ToList();

            return View(employee);
        }


        [HttpPost]
        public async Task<IActionResult> Update(Employee employee)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Positions = _db.Positions.ToList();
                return View(employee);
            }

            _db.Employees.Update(employee);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> Delete(int id)
        {
            var employee = await _db.Employees.FindAsync(id);

            if (employee == null) return NotFound();

            _db.Employees.Remove(employee);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }

}
