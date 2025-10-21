using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication13.Models;

namespace WebApplication13.Controllers
{
    public class ProductController : Controller
    {
        // GET: Product
        public ActionResult Index()
        {
            if (Session["products"] == null)
            {
                List<ProductModel> products = new List<ProductModel>();
                products = new List<ProductModel>
                {
                    new ProductModel { Id = 1, Name = "Laptop", Description = "High performance laptop", Price = 999.99m, Stock = 10 },
                    new ProductModel { Id = 2, Name = "Mouse", Description = "Wireless mouse", Price = 29.99m, Stock = 50 },
                    new ProductModel { Id = 3, Name = "Keyboard", Description = "Mechanical keyboard", Price = 79.99m, Stock = 30 }
                };

                Session["products"] = products;
                return View(products);
            }
            else
            {
                return View(Session["products"]);
            }
        }

        // GET: Product/Details/5
        public ActionResult Details(int id)
        {
            if (Session["products"] == null)
            {
                Session["products"] = new List<ProductModel>
                {
                    new ProductModel { Id = 1, Name = "Laptop", Description = "High performance laptop", Price = 999.99m, Stock = 10 },
                    new ProductModel { Id = 2, Name = "Mouse", Description = "Wireless mouse", Price = 29.99m, Stock = 50 },
                    new ProductModel { Id = 3, Name = "Keyboard", Description = "Mechanical keyboard", Price = 79.99m, Stock = 30 }
                };
            }

            ProductModel model = ((List<ProductModel>)Session["products"]).FirstOrDefault(p => p.Id == id);
            return View(model);
        }

        // GET: Product/Create        
        public ActionResult Create()
        {
            return View();
        }

        // POST: Product/Create
        [HttpPost]
        public ActionResult Create(ProductModel model)
        {
            try
            {
                // Initialize products list if session is null
                if (Session["products"] == null)
                {
                    Session["products"] = new List<ProductModel>
                    {
                        new ProductModel { Id = 1, Name = "Laptop", Description = "High performance laptop", Price = 999.99m, Stock = 10 },
                        new ProductModel { Id = 2, Name = "Mouse", Description = "Wireless mouse", Price = 29.99m, Stock = 50 },
                        new ProductModel { Id = 3, Name = "Keyboard", Description = "Mechanical keyboard", Price = 79.99m, Stock = 30 }
                    };
                }

                // Auto-generate Id based on existing products
                var products = (List<ProductModel>)Session["products"];
                if (products != null && products.Any())
                {
                    model.Id = products.Max(p => p.Id) + 1;
                }
                else
                {
                    model.Id = 1;
                }

                ((List<ProductModel>)Session["products"]).Add(model);

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Product/Edit/5
        public ActionResult Edit(int id)
        {
            if (Session["products"] == null)
            {
                Session["products"] = new List<ProductModel>
                {
                    new ProductModel { Id = 1, Name = "Laptop", Description = "High performance laptop", Price = 999.99m, Stock = 10 },
                    new ProductModel { Id = 2, Name = "Mouse", Description = "Wireless mouse", Price = 29.99m, Stock = 50 },
                    new ProductModel { Id = 3, Name = "Keyboard", Description = "Mechanical keyboard", Price = 79.99m, Stock = 30 }
                };
            }

            ProductModel model = ((List<ProductModel>)Session["products"]).FirstOrDefault(p => p.Id == id);
            return View(model);
        }

        // POST: Product/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, ProductModel model)
        {
            try
            {
                if (Session["products"] == null)
                {
                    Session["products"] = new List<ProductModel>
                    {
                        new ProductModel { Id = 1, Name = "Laptop", Description = "High performance laptop", Price = 999.99m, Stock = 10 },
                        new ProductModel { Id = 2, Name = "Mouse", Description = "Wireless mouse", Price = 29.99m, Stock = 50 },
                        new ProductModel { Id = 3, Name = "Keyboard", Description = "Mechanical keyboard", Price = 79.99m, Stock = 30 }
                    };
                }

                ProductModel product = ((List<ProductModel>)Session["products"]).FirstOrDefault(p => p.Id == id);

                product.Name = model.Name;
                product.Description = model.Description;
                product.Price = model.Price;
                product.Stock = model.Stock;

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Product/Delete/5
        public ActionResult Delete(int id)
        {
            if (Session["products"] == null)
            {
                Session["products"] = new List<ProductModel>
                {
                    new ProductModel { Id = 1, Name = "Laptop", Description = "High performance laptop", Price = 999.99m, Stock = 10 },
                    new ProductModel { Id = 2, Name = "Mouse", Description = "Wireless mouse", Price = 29.99m, Stock = 50 },
                    new ProductModel { Id = 3, Name = "Keyboard", Description = "Mechanical keyboard", Price = 79.99m, Stock = 30 }
                };
            }

            ProductModel model = ((List<ProductModel>)Session["products"]).FirstOrDefault(p => p.Id == id);
            return View(model);
        }

        // POST: Product/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, ProductModel model)
        {
            try
            {
                if (Session["products"] == null)
                {
                    Session["products"] = new List<ProductModel>
                    {
                        new ProductModel { Id = 1, Name = "Laptop", Description = "High performance laptop", Price = 999.99m, Stock = 10 },
                        new ProductModel { Id = 2, Name = "Mouse", Description = "Wireless mouse", Price = 29.99m, Stock = 50 },
                        new ProductModel { Id = 3, Name = "Keyboard", Description = "Mechanical keyboard", Price = 79.99m, Stock = 30 }
                    };
                }

                ProductModel product = ((List<ProductModel>)Session["products"]).FirstOrDefault(p => p.Id == id);
                ((List<ProductModel>)Session["products"]).Remove(product);

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
