using System;
using System.Web.Mvc;
using System.Reflection;
using System.Diagnostics;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    /// <summary>
    /// SC9L00254_座席使用リスト画面
    /// </summary>
    public class SC9L00254Controller : BaseController<SC9L00254Model>
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L00254Controller()
            : base(new SC9L00254Model())
        {

        }

        #endregion

        #region 公開定数

        /// <summary>
        /// 終了コード
        /// </summary>
        public static class ResultCode
        {
            /// <summary>
            /// 正常終了
            /// </summary>
            public static readonly string Success = "0";

            /// <summary>
            /// システムエラー
            /// </summary>
            public static readonly string SystemError = "-1";
        }

        #endregion

        #region 非公開定数

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FuncId = "SC9L00254";

        private CommonParameter _cp = null;

        /// <summary>
        /// 共通パラメータ
        /// </summary>
        private CommonParameter CommonParam
        {
            get
            {
                if (_cp == null)
                {
                    StackFrame stackFrame = new StackFrame(1);
                    _cp = new CommonParameter(stackFrame.GetMethod().Name, UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '));
                }
                return _cp;
            }
        }

        #endregion

        #region 公開関数

        /// <summary>
        /// 初期表示処理
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            var watch = Stopwatch.StartNew();

            try
            {
                Log.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

                // パラメータ取得
                decimal rttId = 0;
                decimal result = 0;
                if (decimal.TryParse(Request["rttId"], out result))
                {
                    rttId = result;
                }
                this.Model.CdRtt = rttId;

                string dtMove = "";
                if (!string.IsNullOrEmpty(Request["dtMove"]))
                {
                    dtMove = Request["dtMove"];
                }
                this.Model.DtMove = dtMove;

                Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));

                return View(this.Model);
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }
        }

        /// <summary>
        /// 人単位の座席使用リスト取得
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="dtMove">移動時間</param>
        /// <returns>人単位の座席履歴リスト</returns>
        [HttpPost]
        public ActionResult GetSearchCustomerSeatList(decimal cdRtt, string dtMove)
        {
            var cp = CommonParam;
            Log.Trace(cp.TraceStart());

            try
            {
                Context.Start();
                // サービスコンテキスト
                L0ServiceContext l0Context = new L0ServiceContext(FuncId, this.Context);
                var ret = l0Context.SC9L00254Service.GetSearchClosedCustomerSeatList(cp.cdKaisya, cp.cdTenpo, cdRtt, dtMove);
                Context.Success();

                return Json(ret);
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString());
                return Json(ResultCode.SystemError);
            }
            finally
            {
                Log.Trace(CommonParam.TraceEnd());
            }
        }

        #endregion
    }
}