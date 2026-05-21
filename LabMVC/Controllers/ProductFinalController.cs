using LabMVC.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebApplication15.Controllers
{
    public class ProductFinalController : Controller
    {
        // GET: ProductFinal
        public ActionResult Index()
        {
            if (Session["products"] == null)
            {
                List<ProductModel> products = new List<ProductModel>();

                products.Add(new ProductModel { Id = 1, Name = "Laptop", Price = 999.99m });
                products.Add(new ProductModel { Id = 2, Name = "Smartphone", Price = 499.99m });
                products.Add(new ProductModel { Id = 3, Name = "Tablet", Price = 299.99m });
                Session["products"] = products;
            }

            return View(Session["products"]);
        }

        // GET: ProductFinal/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ProductFinal/Create
        [HttpPost]
        public ActionResult Create(ProductModel model)
        {
            try
            {
                var products = (List<ProductModel>)Session["products"];

                // Generar un ID único (el máximo ID + 1)
                model.Id = products.Count > 0 ? products.Max(p => p.Id) + 1 : 1;

                products.Add(model);
                Session["products"] = products;

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }


        // GET: ProductFinal/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }



        // GET: ProductFinal/Edit/5
        public ActionResult Edit(int id)
        {
            var products = (List<ProductModel>)Session["products"];
            var product = products.FirstOrDefault(p => p.Id == id);

            if (product == null)
                return HttpNotFound();

            return View(product);
        }

        // POST: ProductFinal/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, ProductModel model)
        {
            try
            {
                var products = (List<ProductModel>)Session["products"];
                var product = products.FirstOrDefault(p => p.Id == id);

                if (product == null)
                    return HttpNotFound();

                product.Name = model.Name;
                product.Price = model.Price;

                Session["products"] = products;
                return RedirectToAction("Index");
            }
            catch
            {
                return View(model);
            }
        }

        // GET: ProductFinal/Delete/5
        public ActionResult Delete(int id)
        {
            var products = (List<ProductModel>)Session["products"];
            var product = products.FirstOrDefault(p => p.Id == id);

            if (product == null)
                return HttpNotFound();

            return View(product);
        }

        // POST: ProductFinal/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                var products = (List<ProductModel>)Session["products"];
                var product = products.FirstOrDefault(p => p.Id == id);

                if (product != null)
                    products.Remove(product);

                Session["products"] = products;
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}