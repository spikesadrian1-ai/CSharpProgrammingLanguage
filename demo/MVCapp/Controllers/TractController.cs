using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MVCapp.Controllers
{
    public class TractController : Controller
    {
        // GET: TractController
        public IActionResult Index()
        {
            return View();
        }

        // GET: TractController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: TractController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: TractController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: TractController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: TractController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: TractController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: TractController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
