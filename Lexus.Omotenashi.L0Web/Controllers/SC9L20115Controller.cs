using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Lexus.Omotenashi.L0Web.Controllers
{
    public class SC9L20115Controller : Controller
    {
        //
        // GET: /SC9L20115/

        public ActionResult Index()
        {
            List<SelectListItem> selectList = new List<SelectListItem>();
            selectList.Add(new SelectListItem { Text = "商談", Value = "00" });
            selectList.Add(new SelectListItem { Text = "洗車", Value = "01" });
            selectList.Add(new SelectListItem { Text = "サービス", Value = "02" });
            selectList.Add(new SelectListItem { Text = "その他", Value = "03" });
            ViewData["visitPurposeSel"] = selectList;
            return View();
        }

        //
        // GET: /SC9L20115/Details/5

        public ActionResult Details(int id)
        {
            return View();
        }

        //
        // GET: /SC9L20115/Create

        public ActionResult Create()
        {
            return View();
        }

        //
        // POST: /SC9L20115/Create

        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        //
        // GET: /SC9L20115/Edit/5

        public ActionResult Edit(int id)
        {
            return View();
        }

        //
        // POST: /SC9L20115/Edit/5

        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        //
        // GET: /SC9L20115/Delete/5

        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /SC9L20115/Delete/5

        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
