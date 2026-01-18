using eiser.Data;
using eiser.Models;
using Microsoft.AspNetCore.Mvc;

namespace eiser.Controllers
{
    public class HomeController : Controller
    {
        private EiserDbContext _context { get; }
        public HomeController(EiserDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            List<EiserCard> eiserCards = _context.eiserCards.Where(p => !p.IsDeleted).ToList(); 
            return View();
        }
    }
}
