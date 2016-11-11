using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Models.SC9L30303;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service.Views;
using Lexus.Omotenashi.L3Biz.Service.Interface.Views;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class SC9L30303Controller : BaseController<SC9L30303Model>
    {
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "SC9L30303";

        /// <summary>
        /// サービスコンテキスト
        /// </summary>
        private L3ServiceContext _serviceContext = null;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30303Controller()
            : base(new SC9L30303Model())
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

        /// <summary>
        /// 共通キー情報取得
        /// </summary>
        private CommonKey CreateCommonKey(string cdKaisya,string cdTenpo)
        {
            var ck = new CommonKey();
            ck.KaisyaCd = cdKaisya; 
            ck.TenpoCd = cdTenpo;
            return ck;
        }

        //
        // GET: /SC9L30302/

        public ActionResult Index()
        {
            return View();
        }

        #region 表示データ取得

        /// <summary>
        /// お客様情報表示エリア取得
        /// </summary>
        public JsonResult GetDispDataInfo(string cdKaisya, string cdTenpo, string cdRtt)
        {
            Log.Info(LogUtil.CreateCommonStartMsg(_serviceContext.UserId, cdKaisya, cdTenpo));

            // お客様詳細画面の全データ取得
            SC9L30303Model Data = _serviceContext.SC9L30303.GetDispDataInfo(CreateCommonKey(cdKaisya, cdTenpo), parseInt(cdRtt));

            Log.Info(LogUtil.CreateCommonEndMsg(_serviceContext.UserId, cdKaisya, cdTenpo));
            return Json(Data);
        }

        /// <summary>
        /// お客様情報表示エリア取得
        /// </summary>
        public JsonResult GetCustomerInfo(string cdKaisya, string cdTenpo, string cdRtt)
        {
            Log.Info(LogUtil.CreateCommonStartMsg(_serviceContext.UserId, cdKaisya, cdTenpo));

            // お客様情報取得
            CustomerInfo Data = _serviceContext.SC9L30303.GetCustomerInfo(CreateCommonKey(cdKaisya, cdTenpo), parseInt(cdRtt));

            Log.Info(LogUtil.CreateCommonEndMsg(_serviceContext.UserId, cdKaisya, cdTenpo));
            return Json(Data);
        }

        /// <summary>
        /// 所在地リスト取得
        /// </summary>
        public JsonResult GetAreaTableInfo(string cdKaisya, string cdTenpo, string cdRtt)
        {
            Log.Info(LogUtil.CreateCommonStartMsg(_serviceContext.UserId, cdKaisya, cdTenpo));

            // 所在地リスト取得
            AreaData[] Data = _serviceContext.SC9L30303.GetAreaTableInfo(CreateCommonKey(cdKaisya, cdTenpo));

            Log.Info(LogUtil.CreateCommonEndMsg(_serviceContext.UserId, cdKaisya, cdTenpo));
            return Json(Data);
        }

        /// <summary>
        /// 来店者リスト情報取得
        /// </summary>
        public JsonResult GetVisitorGroupInfo(string cdKaisya, string cdTenpo, string cdRtt)
        {
            Log.Info(LogUtil.CreateCommonStartMsg(_serviceContext.UserId, cdKaisya, cdTenpo));

            // 来店者リスト取得
            VisitorData[] Data = _serviceContext.SC9L30303.GetVisitorGroupInfo(CreateCommonKey(cdKaisya, cdTenpo), parseInt(cdRtt));

            Log.Info(LogUtil.CreateCommonEndMsg(_serviceContext.UserId, cdKaisya, cdTenpo));
            return Json(Data);
        }

        /// <summary>
        /// 来店者情報表示エリア取得(1人)
        /// </summary>
        public JsonResult GetVisitorInfo(string cdKaisya, string cdTenpo, string cdRtt, string noSeq)
        {
            Log.Info(LogUtil.CreateCommonStartMsg(_serviceContext.UserId, cdKaisya, cdTenpo));

            // 来店者情報取得
            VisitorData Data = _serviceContext.SC9L30303.GetVisitorInfo(CreateCommonKey(cdKaisya, cdTenpo), parseInt(cdRtt), parseInt(noSeq));

            Log.Info(LogUtil.CreateCommonEndMsg(_serviceContext.UserId, cdKaisya, cdTenpo));
            return Json(Data);
        }

        #endregion

        private int parseInt(string data)
        {
            int numValue = 0;
            Int32.TryParse(data, out numValue);
            return numValue;
        }

        #region 登録処理
        /// <summary>
        /// 更新ボタンクリック
        /// </summary>
        public JsonResult SetVisitorInfo(string cdKaisya, string cdTenpo, string addData)
        {
            Log.Info(LogUtil.CreateCommonStartMsg(_serviceContext.UserId, cdKaisya, cdTenpo));

            Log.Info(LogUtil.CreateCommonEndMsg(_serviceContext.UserId, cdKaisya, cdTenpo));
            return null;
        }
        #endregion

    }
}
