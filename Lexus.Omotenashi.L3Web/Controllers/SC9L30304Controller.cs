using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using System.Runtime.Serialization;
using System.Web.Mvc;
using Lexus.Omotenashi.L3Biz.Service;
using System;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class SC9L30304Controller : BaseController<SC9L30304Model>
    {
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "SC9L30304";

        /// <summary>
        /// サービスコンテキスト
        /// </summary>
        private L3ServiceContext _serviceContext = null;

        public SC9L30304Controller()
            : base(new SC9L30304Model())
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
        private CommonKey CreateCommonKey(string cdKaisya, string cdTenpo)
        {
            CommonKey cmnkey = new CommonKey()
            {
                KaisyaCd = cdKaisya,
                TenpoCd = cdTenpo
            };
            return cmnkey;
        }

        // GET: /VehicleSearchResultList/

        /// <summary>
        /// 画面表示
        /// </summary>
        /// <returns>View</returns>
        public ActionResult Index(
            string cdKaisya = "L3",
            string cdTenpo = "391",
            int rttCd = 1,
            string tAreaCd = "10")
        {

            Log.Info(LogUtil.CreateCommonStartMsg(cdKaisya, cdTenpo));

            CommonKey ck = CreateCommonKey(cdKaisya, cdTenpo);

            // 表示項目を取得する
            Model = _serviceContext.SC9L30304.GetTeicyaJissekiInfo(ck, rttCd, tAreaCd);

            Log.Info(LogUtil.CreateCommonEndMsg(cdKaisya, cdTenpo));
            return View(Model);
        }
    }
}