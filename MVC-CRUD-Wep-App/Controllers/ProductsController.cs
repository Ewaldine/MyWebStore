using Microsoft.AspNetCore.Mvc;
using MVC_CRUD_Wep_App.Models;
using MVC_CRUD_Wep_App.Services;
using Microsoft.Extensions.Logging;

namespace MVC_CRUD_Wep_App.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext context;
        private readonly IWebHostEnvironment environment;
        private readonly ILogger<ProductsController> logger;

        public ProductsController(ApplicationDbContext context, IWebHostEnvironment environment, ILogger<ProductsController> logger)
        {
            this.context = context;
            this.environment = environment;
            this.logger = logger;
        }



        public IActionResult Index()
        {
            

            var products = context.Products.ToList();

            logger.LogInformation(
                "Viewing products page, {Count} products loaded from database",
                products.Count);

            return View(products);
        }
        public IActionResult Create()
        {
            logger.LogInformation("Create product page opened");

            return View();
        }



        [HttpPost]
        public IActionResult Create(ProductDto productDto)
        {
            logger.LogInformation(
                "Product creation started for {ProductName}",
                productDto.Name);

            if (productDto.ImageFile == null)
            {
                logger.LogWarning(
                    "Product creation failed because image was missing");

                ModelState.AddModelError(
                    "ImageFile",
                    "The image file is required");
            }

            if (!ModelState.IsValid)
            {
                logger.LogWarning(
                    "Invalid product data submitted");

                return View(productDto);
            }

            try
            {
                // save image
                string newFileName =
                    DateTime.Now.ToString("ddMMyyyyHHmmssfff");

                newFileName += Path.GetExtension(
                    productDto.ImageFile!.FileName);

                string imageFullPath =
                    environment.WebRootPath +
                    "/products/" +
                    newFileName;

                using (var stream = System.IO.File.Create(imageFullPath))
                {
                    productDto.ImageFile.CopyTo(stream);
                }

                logger.LogInformation(
                    "Image saved as {ImageName}",
                    newFileName);

                // save product
                Product product = new Product()
                {
                    Name = productDto.Name,
                    Brand = productDto.Brand,
                    Category = productDto.Category,
                    Price = productDto.Price,
                    Description = productDto.Description,
                    ImageFileName = newFileName,
                    CreateAt = DateTime.Now,
                };

                context.Products.Add(product);
                context.SaveChanges();

                logger.LogInformation(
                    "Product {ProductName} created successfully with ID {ProductId}",
                    product.Name,
                    product.Id);

                return RedirectToAction("Index", "Products");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while creating product {ProductName}", productDto.Name);

                return View(productDto);
            }
        }


        public IActionResult Edit(int id)
        {
            var product = context.Products.Find(id);
            if (product == null)
            {
                logger.LogWarning(
                    "Edit failed because product ID {ProductId} was not found", id);

                return RedirectToAction("Index", "Products");
            }

            // create productDto from products 
            var productDto = new ProductDto()
            {
                Name = product.Name,
                Brand = product.Brand,
                Category = product.Category,
                Price = product.Price,
                Description = product.Description,
            };

            ViewData["ProductId"] = product.Id;
            ViewData["ImageFileName"] = product.ImageFileName;
            ViewData["CreatedAt"] = product.CreateAt.ToString("MM/dd/yyyy");

            logger.LogInformation("Editing product ID {ProductId}", id);

            return View(productDto);
        }


        [HttpPost]
        public IActionResult Edit(int id, ProductDto productDto)
        {
            var product = context.Products.Find(id);
            if(product == null)
            {
                return RedirectToAction("Index", "Products");
            }

            if (!ModelState.IsValid)
            {
                ViewData["ProductId"] = product.Id;
                ViewData["ImageFileName"] = product.ImageFileName;
                ViewData["CreatedAt"] = product.CreateAt.ToString("MM/dd/yyyy");
                return View(productDto);
            }

            //update the image file if we have a new image file
            string newFileName = product.ImageFileName;
            if(productDto.ImageFile != null)
            {
                newFileName = DateTime.Now.ToString("ddMMyyyyHHmmssff");
                newFileName += Path.GetExtension(productDto.ImageFile.FileName);

                string imageFullPath = environment.WebRootPath + "/products/" + newFileName;
                using(var stream = System.IO.File.Create(imageFullPath))
                {
                    productDto.ImageFile.CopyTo(stream);
                }

                // delete the old image
                string oldImageFullPath = environment.WebRootPath + "/products/" + product.ImageFileName;
                System.IO.File.Delete(oldImageFullPath);
            }

            // update the product in the database
            product.Name = productDto.Name;
            product.Brand = productDto.Brand;
            product.Category = productDto.Category;
            product.Price = productDto.Price;
            product.Description = productDto.Description;
            product.ImageFileName = newFileName;

            logger.LogInformation("Updating product ID {ProductId}", id);
            context.SaveChanges();
            logger.LogInformation("Product ID {ProductId} updated successfully",id);

            return RedirectToAction("Index", "Products");
        }

        public IActionResult Delete(int id)
        {
            logger.LogInformation(
                "Delete requested for product ID {ProductId}",
                id);

            var product = context.Products.Find(id);

            if (product == null)
            {
                logger.LogWarning(
                    "Delete failed because product ID {ProductId} was not found",
                    id);

                return RedirectToAction("Index", "Products");
            }

            try
            {
                string imageFullPath =
                    environment.WebRootPath +
                    "/products/" +
                    product.ImageFileName;

                System.IO.File.Delete(imageFullPath);

                logger.LogInformation(
                    "Image deleted for product ID {ProductId}",
                    id);

                context.Products.Remove(product);
                context.SaveChanges(true);

                logger.LogInformation(
                    "Product {ProductName} deleted successfully",
                    product.Name);

                return RedirectToAction("Index", "Products");
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Error deleting product ID {ProductId}",
                    id);

                return RedirectToAction("Index", "Products");
            }
        }
    }
}
