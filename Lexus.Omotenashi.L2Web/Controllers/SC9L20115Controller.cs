using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L2Biz.Models;

namespace Lexus.Omotenashi.L2Web.Controllers
{
    public class SC9L20115Controller : BaseController<SC9L20115Model>
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L20115Controller()
            : base(new SC9L20115Model())
        {

        }
		 
	    #endregion
        //
        // GET: /SC9L20115/

        public ActionResult Index()
        {
            try
            {
                Log.Info(" 初期表示処理 開始");

                // モデル作成
                //this.Model = this.Context.SC9L20115Service.GetInitData(UserInfo.CdKaisya, UserInfo.CdSyozoTen);
                this.Model = this.Context.SC9L20115Service.GetInitData("01", "085", "SC9L20115", "111111");

                List<SelectListItem> selectList = new List<SelectListItem>();

                //foreach (var item in this.Model.raitenmokutekiList)
                //{
                //    selectList.Add(new SelectListItem { Text = item.MjMoku, Value = item.CdMokuteki });
                //}
                //ViewData["visitPurposeSel"] = selectList;
                //int i = 0;
                //foreach (var item in this.Model.raitenInfoList) {
                //    i++;
                //    if (!string.IsNullOrEmpty(item.CdMokuteki))
                //    {
                //        ViewData["visitPurposeSel" + i] = item.CdMokuteki;
                //    }
                //    else
                //    {
                //        ViewData["visitPurposeSel" + i] = "";
                //    }
                //}

                Log.Info(" 初期表示処理 終了");

                return View(this.Model);
            }
            catch (Exception e)
            {
                Log.Error(e);
                throw;
            }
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
