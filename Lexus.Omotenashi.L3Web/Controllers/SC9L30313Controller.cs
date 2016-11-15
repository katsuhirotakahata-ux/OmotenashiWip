using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Web.Mvc;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Interface;


namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class SC9L30313Controller : BaseController<SC9L30313Model>
    {
        #region 変数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "SC9L30313";

        /// <summary>
        /// サービスコンテキスト
        /// </summary>
        private L3ServiceContext _serviceContext = null;

        #endregion


        #region コンストラクタ
        
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30313Controller()
            : base(new SC9L30313Model())
        {
            _serviceContext = new L3ServiceContext(FUNC_ID);
            _serviceContext.SetUserIdFunc(new Func<string>(() =>
            {
                var userId = Request.Cookies["L3Omotenashi.UserId"];
                if (userId != null)
                    return userId.Value;
                else
                    return "unknown";
            }));
        }
        #endregion

        //
        // GET: /VehicleSearchResultList/

        /// <summary>
        /// 共通キー情報取得
        /// </summary>
        private CommonKey CreateCommonKey()
        {
            var ck = new CommonKey();
            ck.KaisyaCd = "T1"; // TODO: 会社コード取得
            ck.TenpoCd = "I11"; // TODO: 店舗コード取得
            return ck;
        }
        #region ActionResult

        /// <summary>
        /// Index()
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {

            // アプリケーションパス
            ViewBag.BaseUrl = "http://" + Request.Url.Authority +
                Request.ApplicationPath.TrimEnd('/');

            // TODO: 会社コード、店舗コード取得
            //ViewBag.CdKaisya = UserInfo.CdKaisya;
            //ViewBag.CdTenpo = UserInfo.CdSyozoTen.PadRight(3, ' ');
            ViewBag.CdKaisya = "T1";
            ViewBag.CdTenpo = "I11";
           
            // 表示項目を取得する
          //  Model.DrinkData = _serviceContext.SC9L30313.GetTeicyaMasterDisp(CreateCommonKey());

            return View(Model);
        }

        /// <summary>
        /// マスタテーブル登録処理
        /// </summary>
        /// <param name="aData">登録データ</param>
        /// <returns>View</returns>
        public JsonResult RegistMasterTable(string cdKaisya, string cdTenpo, string aData)
        {
            var ret = 0;
      //      int ret = _serviceContext.SC9L30313.RegistDrinkMaster(CreateCommonKey(), aData);
            return Json(ret);
        }

        #endregion
    }
}