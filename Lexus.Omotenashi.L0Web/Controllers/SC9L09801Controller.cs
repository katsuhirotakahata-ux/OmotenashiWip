using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Reflection;
using System.Diagnostics;
using Newtonsoft.Json;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;

namespace Lexus.Omotenashi.L0Web.Controllers
{
    /// <summary>
    /// SC9L09801_マスタメンテメニュー画面
    /// </summary>
    public class SC9L09801Controller : BaseController<SC9L09801Model>
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L09801Controller()
            : base(new SC9L09801Model())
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
            /// 必須入力エラー
            /// </summary>
            public static readonly string InputError = "1001";

            /// <summary>
            /// システムエラー
            /// </summary>
            public static readonly string SystemError = "9999";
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
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));

            return View(this.Model);
        }

        /// <summary>
        /// 読込処理
        /// </summary>
        /// <returns></returns>
        public ActionResult Load()
        {
            var watch = Stopwatch.StartNew();

            ActionResult ret;
            SC9L09801Model data = new SC9L09801Model();
            try
            {
                Log.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

                // マスタメンテメニュー取得
                data.MasterMaintMenu = this.Context.SC9L09801.GetMasterMaintMenu(UserInfo.CdKaisya, UserInfo.CdSyozoTen);

                data.ResultCode = ResultCode.Success;
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);

                data.ResultCode = ResultCode.SystemError;
            }

            ret = Content(JsonConvert.SerializeObject(data), "application/json");

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));

            return ret;
        }

        #endregion

        #region 非公開関数
        #endregion
    }
}
