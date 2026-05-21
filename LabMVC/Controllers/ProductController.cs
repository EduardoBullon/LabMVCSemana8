using LabMVC.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebApplication15.Controllers
{
    public class ProductController : Controller
    {
        List<ProductModel> products = new List<ProductModel>();
        // GET: Product
        public ActionResult Index()
        {
            products.Add(new ProductModel { Id = 1, Name = "Laptop", Price = 999.99m });
            products.Add(new ProductModel { Id = 2, Name = "Smartphone", Price = 499.99m });
            products.Add(new ProductModel { Id = 3, Name = "Tablet", Price = 299.99m });

            Session["products"] = products;

            return View(products);
        }

        public ActionResult Index2()
        {
            return View(Session["products"]);
        }
    }
}