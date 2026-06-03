using Microsoft.AspNetCore.Mvc;
using MVC_CRUD_Wep_App.Models;
using MVC_CRUD_Wep_App.Services;

namespace MVC_CRUD_Wep_App.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext context;

        public ProductsController(ApplicationDbContext context)
        {
            this.context = context;
        }

        public IActionResult Index()
        {
            var products = context.Products.ToList();
            return View(products);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(ProductDto productDto)
        {
            if (productDto.ImageFile == null)
            {
                ModelState.AddModelError(
                    "ImageFile",
                    "The image file is required");
            }

            if (!ModelState.IsValid)
            {
                return View(productDto);
            }

            byte[] imageBytes;

            using (var memoryStream = new MemoryStream())
            {
                productDto.ImageFile!.CopyTo(memoryStream);
                imageBytes = memoryStream.ToArray();
            }

            Product product = new Product()
            {
                Name = productDto.Name,
                Brand = productDto.Brand,
                Category = productDto.Category,
                Price = productDto.Price,
                Description = productDto.Description,
                ImageData = imageBytes,
                ImageContentType = productDto.ImageFile.ContentType,
                CreateAt = DateTime.Now
            };

            context.Products.Add(product);
            context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var product = context.Products.Find(id);

            if (product == null)
            {
                return RedirectToAction("Index");
            }

            var productDto = new ProductDto()
            {
                Name = product.Name,
                Brand = product.Brand,
                Category = product.Category,
                Price = product.Price,
                Description = product.Description
            };

            ViewData["ProductId"] = product.Id;
            ViewData["CreatedAt"] =
                product.CreateAt.ToString("MM/dd/yyyy");

            return View(productDto);
        }

        [HttpPost]
        public IActionResult Edit(int id, ProductDto productDto)
        {
            var product = context.Products.Find(id);

            if (product == null)
            {
                return RedirectToAction("Index");
            }

            if (!ModelState.IsValid)
            {
                ViewData["ProductId"] = product.Id;
                ViewData["CreatedAt"] =
                    product.CreateAt.ToString("MM/dd/yyyy");

                return View(productDto);
            }

            product.Name = productDto.Name;
            product.Brand = productDto.Brand;
            product.Category = productDto.Category;
            product.Price = productDto.Price;
            product.Description = productDto.Description;

            if (productDto.ImageFile != null)
            {
                using var memoryStream =
                    new MemoryStream();

                productDto.ImageFile.CopyTo(memoryStream);

                product.ImageData =
                    memoryStream.ToArray();

                product.ImageContentType =
                    productDto.ImageFile.ContentType;
            }

            context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var product = context.Products.Find(id);

            if (product == null)
            {
                return RedirectToAction("Index");
            }

            context.Products.Remove(product);
            context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult GetImage(int id)
        {
            var product = context.Products.Find(id);

            if (product == null || product.ImageData == null)
            {
                return NotFound();
            }

            return File(
                product.ImageData,
                product.ImageContentType ?? "image/jpeg");
        }
    }
}

