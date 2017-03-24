using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Web.Controllers;
using System;
using System.Diagnostics;
using System.Reflection;
using System.Web.Mvc;

namespace Lexus.Omotenashi.L2Web.Controllers
{
    /// <summary>
    /// 来店詳細コントローラ
    /// </summary>
    public class SC9L00149Controller : BaseController<SC9L00149Model>
    {

        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L00149Controller()
            : base(new SC9L00149Model())
        {
        }
        #endregion

        #region 非公開定数

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FuncId = "SC9L00149";
        #endregion

        #region 公開関数

        public ActionResult Index()
        {
            try
            {
                var watch = Stopwatch.StartNew();
                Log.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

                // モデル作成
                // プッシュID登録
                if (this.Model != null)
                {
                    this.Model.PushUserId = FuncId + "@" + UserInfo.CdKaisya + UserInfo.CdSyozoTen.PadRight(3, ' ');
                }

                // パラメータ取得
                this.Model.CdRtt = GetId("rttId");
                this.Model.ChipNo = Request["chipNo"];
                this.Model.BackUrl = Request["backUrl"];
                this.Model.ModeM = Request["modeM"];
                this.Model.ModeD = Request["modeD"];
                this.Model.ModeG = Request["modeG"];
                this.Model.ModeT = Request["modeT"];
                this.Model.ModeR = Request["modeR"];

                // 詳細共通ヘッダー作成処理
                L0ServiceContext l0Context = new L0ServiceContext(FuncId, this.Context);
                this.Model.DetailCommonHeader = l0Context.DetailCommonHeaderService.LoadDetailCommonHeaderInfo(null, this.Model.CdRtt, null, null, UserInfo.CdSyozoTen);

                // 予約情報取得
                
                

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
        #endregion

        #region 非公開関数

        /// <summary>
        /// リクエストの各種IDを数値で取得します。
        /// </summary>
        /// <param name="name">パラメータ名</param>
        /// <returns></returns>
        private decimal GetId(string name)
        {
            if (!string.IsNullOrEmpty(Request[name]))
            {
                return decimal.Parse(Request[name]);
            }
            return 0;
        }

        #endregion
    }
}
