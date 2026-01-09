using Microsoft.AspNetCore.Mvc;
using Pronia.DAL;

namespace Pronia
{
    public class HomeController : Controller
    {
        ProniaDb _context;
        public HomeController(ProniaDb context)
        {
            context = _context;

        }
        public IActionResult Index()
        {
            return View();
        }
        
    }
}
