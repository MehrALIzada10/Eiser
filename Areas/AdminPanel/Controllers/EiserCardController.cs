using eiser.Areas.AdminPanel.ViewModels;
using eiser.Data;
using eiser.Models;
using Microsoft.AspNetCore.Mvc;

namespace eiser.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    public class EiserCardController : Controller
    {
        private EiserDbContext _context { get; }
        public EiserCardController(EiserDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View(_context.eiserCards.Where(c=>!c.IsDeleted).ToList());
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EiserVM eiserVM)
        {
            if (!ModelState.IsValid)
            {
                return View(eiserVM);
            }
            if(_context.eiserCards.Any(c =>c.Name == eiserVM.Name))
            {
                ModelState.AddModelError("Name", "Name is already exsist");
                return View(eiserVM);
            }

            EiserCard eiserCard = new EiserCard
            {
                Name = eiserVM.Name,
                Price = eiserVM.Price,
                IsDeleted = false
            };
            
            if(eiserVM.ImageFile != null)
            {
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(eiserVM.ImageFile.FileName);
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot" , "assets" , "img" , fileName);
                using (FileStream stream = new FileStream(filePath, FileMode.Create))
                {
                    await eiserVM.ImageFile.CopyToAsync(stream);
                }
                eiserCard.ImageUrl = fileName;
            }

            _context.eiserCards.Add(eiserCard);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

    }
}
