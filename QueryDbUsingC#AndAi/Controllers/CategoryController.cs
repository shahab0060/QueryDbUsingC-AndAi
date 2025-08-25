using Microsoft.AspNetCore.Mvc;
using QueryDbUsingC_AndAi.Context;

namespace QueryDbUsingC_AndAi.Controllers
{
    public class CategoryController : Controller
    {
        #region ctor
        private readonly AppDbContext _context;
        public CategoryController(AppDbContext context)
        {
            this._context = context;
        }

        #endregion


        #region index

        //[HttpGet]
        //public async Task<IActionResult> Index()
        //{
        //    return View(await _context.Categories.Include(a=>a.Products).ToListAsync());
        //}

        #endregion

        #region delete

        //public async Task<IActionResult> Delete(int id)
        //{
        //    Category category = await _context.Categories.FindAsync(id);
        //    if (category is null) return NotFound();
        //    category.IsDelete = true;
        //    _context.Categories.Update(category);
        //    await _context.SaveChangesAsync();
        //    return RedirectToAction("Index");
        //}

        #endregion
    }
}
