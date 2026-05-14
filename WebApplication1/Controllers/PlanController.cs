using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Dbcontext;

namespace WebApplication1.Controllers
{
    public class PlanController(GYMDbContext _context) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var Plans = await _context.plans.ToListAsync();
            return View(Plans);
        }
    

    public async Task<IActionResult> Details(int id)
        {
            var Plan = await _context.plans.FirstOrDefaultAsync(x => x.Id == id);
            if (Plan == null)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(Plan);
        }
    }
}
