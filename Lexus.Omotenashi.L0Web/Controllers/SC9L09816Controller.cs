using System;
using System.Collections.Generic;
using System.Web.Mvc;
using System.Reflection;
using System.Diagnostics;
using System.Text;
using Newtonsoft.Json;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0Biz.Service;

namespace Lexus.Omotenashi.L0Web.Controllers
{
    /// <summary>
    /// SC9L09816_来店目的(SMB)表示設定画面
    /// </summary>
    public class SC9L09816Controller : BaseController<SC9L09816Model>
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L09816Controller()
            : base(new SC9L09816Model())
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

        #region 非公開定数

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FuncId = "SC9L09816";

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

                // システム設定より値を取得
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
            SC9L09816Model data = new SC9L09816Model();
            try
            {
                Log.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

                // 来店目的(SMB)情報取得
                data.SmbRaitenMokutekiList = this.Context.SC9L09816.GetRaitenMokutekiList(UserInfo.CdKaisya, UserInfo.CdSyozoTen, UserInfo.CdHanbaiten);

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

        
        /// <summary>
        /// 登録処理処理
        /// </summary>
        /// <param name="updateList">来店目的(SMB)リスト</param>
        /// <returns></returns>
        public ActionResult Registration(List<SC9L09816SmbRaitenMokuteki> updateList)
        {
            var watch = Stopwatch.StartNew();
            string resCode = ResultCode.Success;
            string message = string.Empty;
            string param = string.Empty;
            try
            {
                // トランザクション開始
                this.Context.Start();

                string logMsg1 = CreateLogMassage(updateList);

                param = string.Format("(param:updateList=[{0}])", logMsg1);
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                // 来店目的(SMB)情報の登録処理
                this.Context.SC9L09816.resistrationRaitenMokutekiInfo(UserInfo.CdKaisya, UserInfo.CdSyozoTen, updateList);

                // トランザクション終了[コミット]
                this.Context.Success();
            }
            catch (Exception e)
            {
                // トランザクション終了[ロールバック]
                this.Context.Abort();

                Log.Error(e);
                Log.Error(e.StackTrace);
                Log.Error(string.Format("{0} SystemError. {1}", MethodBase.GetCurrentMethod().Name, param));

                resCode = ResultCode.SystemError;
                message = WebUtil.GetErrorMessage(2, "来店目的(SMB)情報", string.Empty); ;
            }

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));

            return Json(new { ResultCode = resCode, Message = message });
        }

        #endregion

        #region 非公開関数

        /// <summary>
        /// ログ出力用文字列を作成
        /// </summary>
        /// <param name="list">来店目的(SMB)情報リスト</param>
        /// <returns>ログ出力用文字列</returns>
        private string CreateLogMassage(List<SC9L09816SmbRaitenMokuteki> list)
        {
            if (list == null)
            {
                return string.Empty;
            }

            StringBuilder sb = new StringBuilder();
            foreach (var item in list)
            {
                sb.Append("[");
                sb.AppendFormat("NoSyohin:{0},", item.NoSyohin);
                sb.AppendFormat("MjMokuP:{0},", item.MjMokuP);
                sb.AppendFormat("MJMokuA:{0},", item.MJMokuA);
                sb.AppendFormat("CdTeitensb:{0},", item.CdTeitensb);
                sb.AppendFormat("CdTeitensb:{0},", item.KbDuo);
                sb.AppendLine("],");
            }

            return sb.ToString();
        }

        #endregion
    }
}
