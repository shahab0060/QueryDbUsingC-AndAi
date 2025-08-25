using Microsoft.AspNetCore.Mvc;
using QueryDbUsingC_AndAi.Context;

namespace QueryDbUsingC_AndAi.Controllers
{
    public class ProductController : Controller
    {
        #region ctor

        private readonly AppDbContext _context;
        public ProductController(AppDbContext context)
        {
            this._context = context;
        }

        #endregion


        #region index

        //[HttpGet]
        //public async Task<IActionResult> Index()
        //{
        //    return View(await _context.Products.Include(a=>a.Category).ToListAsync());
        //}

        #endregion

        #region delete

        //public async Task<IActionResult> Delete(int id)
        //{
        //    Product Product = await _context.Products.FindAsync(id);
        //    if (Product is null) return NotFound();
        //    Product.IsDelete = true;
        //    _context.Products.Update(Product);
        //    await _context.SaveChangesAsync();
        //    return RedirectToAction("Index");
        //}

        #endregion
    }
}
