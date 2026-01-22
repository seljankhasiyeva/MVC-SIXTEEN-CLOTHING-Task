using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SIXTEEN_CLOTHING.Areas.Admin.ViewModels;
using SIXTEEN_CLOTHING.DAL;
using SIXTEEN_CLOTHING.Models;
using SIXTEEN_CLOTHING.Utilities.Extensions;
using SIXTEEN_CLOTHING.Utilities.Enums;

namespace SIXTEEN_CLOTHING.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ProductsController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            List<LatestProducts> Products=await _context.Products.ToListAsync();
            return View(Products);
        }

        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateProductsVM createProductsVM)
        {
            if(!ModelState.IsValid)
            {
                return View(createProductsVM);
            }
            if(!createProductsVM.Photo.ValidateType("image/"))
            {
                ModelState.AddModelError("Photo","File type must be image");
                return View(createProductsVM);
            }
            if(!createProductsVM.Photo.ValidateSize(FileSize.MB,20))
            {
                ModelState.AddModelError("Photo", "File size is incorrect");
                return View(createProductsVM);
            }
            LatestProducts product = new LatestProducts()
            {
                Name = createProductsVM.Name,
                Price = createProductsVM.Price,
                Description = createProductsVM.Description,
                Image = await createProductsVM.Photo.CreateFile(_env.WebRootPath, "assets", "images")
            };
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int? id)
        {
            if(id==null || id<0)
            {
                return BadRequest();
            }
            LatestProducts product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
            if(product == null)
            {
                return NotFound();
            }
            UpdateProductsVM updateProductsVM = new UpdateProductsVM()
            {
                Name = product.Name,
                Price = product.Price,
                Description = product.Description,
                Image = product.Image
            };
            return View(updateProductsVM);
        }

        [HttpPost]

        public async Task<IActionResult> Update(int? id, UpdateProductsVM updateProductsVM)
        {
            if(!ModelState.IsValid)
            {
                return View(updateProductsVM);
            }
            LatestProducts product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (updateProductsVM.Photo!=null)
            {
                if(updateProductsVM.Photo.ValidateType("image/"))
                {
                    ModelState.AddModelError("Photo", "File type must be image");
                    return View(updateProductsVM);
                }
                if(updateProductsVM.Photo.ValidateSize(FileSize.MB,20))
                {
                    ModelState.AddModelError("Photo", "File size is incorrect");
                    return View(updateProductsVM);
                }
                string fileName = await updateProductsVM.Photo.CreateFile(_env.WebRootPath, "assets", "images");
                product.Image.DeleteFile(_env.WebRootPath, "assets", "images");
                product.Image = fileName;
            }
            product.Name = updateProductsVM.Name;
            product.Price = updateProductsVM.Price;
            product.Description = updateProductsVM.Description;
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if(id == null || id<1)
            {
                return BadRequest();
            }
            LatestProducts product=await _context.Products.FirstOrDefaultAsync(p=>p.Id==id);
            if(product == null)
            {
                return NotFound();
            }
            product.Image.DeleteFile(_env.WebRootPath, "assets", "images");
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Detail(int id)
        {
            LatestProducts product=await _context.Products.FirstOrDefaultAsync(p=>p.Id==id);
            if(product==null)
            {
                return NotFound();
            }
            DetailProductsVM detailProductVM = new DetailProductsVM()
            {
                Name = product.Name,
                Price = product.Price,
                Description = product.Description,
                Image = product.Image
            };
            return View(detailProductVM);
        }
    }
}
