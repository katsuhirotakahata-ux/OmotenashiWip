using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using System.Runtime.Serialization;
using System.Web.Mvc;
using Lexus.Omotenashi.L3Biz.Service;
using System;
using Lexus.Omotenashi.L0Biz.Service;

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
        /// Test
        /// </summary>
        public ActionResult Test()
        {
            L0ServiceContext L0service = new L0ServiceContext("SC9L30304");
            var ret = L0service.OC9L00216.GetTeicyaJissekiInfo("L3", "304", 304001, 1);
            //L0service.OC9L00216.
            return View(ret);
            //this.Context.
        }
        

        // GET: /VehicleSearchResultList/

        /// <summary>
        /// 画面表示
        /// </summary>
        /// <returns>View</returns>
        public ActionResult Index(
            string kaisyaCd = "L3",
            string tenpoCd = "304",
            int rttCd = 304001,
            int rchipNo = 1)
        {

            Log.Info(LogUtil.CreateCommonStartMsg(kaisyaCd, tenpoCd));

            try
            {
                // トランザクション開始
                this.Context.Start();

                // 表示項目を取得する
                Model = _serviceContext.SC9L30304.GetTeicyaJissekiInfo(kaisyaCd, tenpoCd, rttCd, rchipNo);

                // コミット
                this.Context.Success();
            }
            catch (ArgumentException ex)
            {
                Model.Result = ReturnCode.ERR_ARG;
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                this.Context.Abort();
            }
            catch (ApplicationException ex)
            {
                Model.Result = ReturnCode.ERR_DB_UPDATE;
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                this.Context.Abort();
            }
            catch (Exception ex)
            {
                Model.Result = ReturnCode.ERR_SEQUENCE;
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                this.Context.Abort();
            }

            Log.Info(LogUtil.CreateCommonEndMsg(kaisyaCd, tenpoCd));
            return View(Model);
        }
    }
}