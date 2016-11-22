using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Diagnostics;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class OC9L00215Controller : BaseController<CustomerDetailsVisitorMemoModel>
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public OC9L00215Controller()
            : base(new CustomerDetailsVisitorMemoModel())
        {
        }

        //
        // GET: /OC9L00215/
        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 来店者メモ情報の初期描画データを読み込みます。
        /// </summary>
        /// <param name="KaisyaCode">会社コード</param>
        /// <param name="TenpoCode">店舗コード</param>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <returns>来店者情報</returns>
        public object Load(string cdKaisya, string cdTenpo, decimal cstmrId, decimal rttId, decimal chipNo)
        {
            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("Begin. kaisyaCd:{0}, tenpoCd:{1}, rrtId:{2}", cdKaisya, cdTenpo, rttId));

            L0ServiceContext l0Context = new L0ServiceContext("OC9L00215", this.Context);
            var visitor = l0Context.CustomerDetailsVisitorMemoService.GetVisitorChipInfo(cdKaisya, cdTenpo, cstmrId, rttId, chipNo);

            Log.Info(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return Json(visitor);
        }

        /// <summary>
        /// 来店者メモ情報を読み込みます。
        /// </summary>
        /// <param name="KaisyaCode">会社コード</param>
        /// <param name="TenpoCode">店舗コード</param>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <returns>来店者情報</returns>
        public object GetVisitorInfo(string cdKaisya, string cdTenpo, decimal cstmrId)
        {
            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("Begin. kaisyaCd:{0}, tenpoCd:{1}, cstmrId:{2}", cdKaisya, cdTenpo, cstmrId));

            L0ServiceContext l0Context = new L0ServiceContext("OC9L00215", this.Context);
            var visitor = l0Context.CustomerDetailsVisitorMemoService.GetVisitorInfo(cdKaisya, cdTenpo, cstmrId);

            Log.Info(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return Json(visitor);
        }

        /// <summary>
        /// 入力チェック
        /// </summary>
        /// <param name="KaisyaCode">会社コード</param>
        /// <param name="TenpoCode">店舗コード</param>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <returns>来店者情報</returns>
        //public object IsMemoInput(string[] memo)
        //{
        //    var watch = Stopwatch.StartNew();
        //    Log.Info(string.Format("Begin. memo:{0}", string.Join(",", memo)));

        //    bool IsOk = true;
        //    for (int i = 0; i < memo.Length; i++) {

        //        // ShiftJISチェック
        //        if (Validator.IsShiftJIS(memo[i]) == false) {
        //            IsOk = false;
        //        }
        //    }
        //    Log.Info(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
        //    return Json(IsOk);
        //}

        /// <summary>
        /// コミット
        /// </summary>
        public object Commit(CustomerDetailsVisitorMemoModel data)
        {
            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("Begin. memo:{0}",""));

            Log.Info(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return Json("");
        }

    }
}
