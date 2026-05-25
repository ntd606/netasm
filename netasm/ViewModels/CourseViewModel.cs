using Microsoft.AspNetCore.Mvc.Rendering;
using netasm.Models;

namespace netasm.ViewModels
{
    public class CourseViewModel
    {
        public Course Course { get; set; } = new Course();
        public IEnumerable<SelectListItem>? Categories { get; set; }
    }
}