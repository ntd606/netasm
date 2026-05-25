using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using netasm.Data;
using netasm.ViewModels;

namespace netasm.Controllers
{
    public class CourseController : Controller
    {
        private readonly AppDbContext _context;
        public CourseController(AppDbContext context)
        {
            _context = context;
        }
        
        public async Task<IActionResult> Index(string? searchString, int? categoryId)
        {
            var courses = _context.Courses.Include(c => c.Category).AsQueryable();
            if (!string.IsNullOrEmpty(searchString))
                courses = courses.Where(c => c.Title.Contains(searchString));
            if (categoryId.HasValue)
                courses = courses.Where(c => c.CategoryId == categoryId);
            ViewBag.Categories = await _context.Categories.ToListAsync();
            return View(await courses.ToListAsync());
        }

        public IActionResult Create()
        {
            var viewModel = new CourseViewModel
            {
                Categories = _context.Categories.Select(c => new SelectListItem 
                { 
                    Value = c.Id.ToString(), 
                    Text = c.Name 
                })
            };
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CourseViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(viewModel.Course);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            
            viewModel.Categories = _context.Categories.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name });
            return View(viewModel);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var course = await _context.Courses
                .Include(c => c.Category)
                .FirstOrDefaultAsync(m => m.Id == id);
            return course == null ? NotFound() : View(course);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course != null)
            {
                course.Status = 0;
                await _context.SaveChangesAsync();
            }
            return Ok();
        }
    }
}