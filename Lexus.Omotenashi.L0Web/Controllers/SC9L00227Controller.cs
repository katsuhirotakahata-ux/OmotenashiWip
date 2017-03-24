using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Mvc;

namespace Lexus.Omotenashi.L0Web.Controllers
{
    /// <summary>
    /// 予約登録コントローラ
    /// </summary>
    public class SC9L00227Controller : BaseController<SC9L00227Model>
    {

        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L00227Controller()
            : base(new SC9L00227Model())
        {
        }
        #endregion

        #region 非公開定数

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FuncId = "SC9L00227";
        #endregion

        #region 公開関数

        /// <summary>
        /// 予約登録画面 初期表示処理
        /// </summary>
        /// <returns></returns>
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

                this.Model.CdKaisya = UserInfo.CdKaisya;
                this.Model.CdTenpo = UserInfo.CdSyozoTen;
                this.Model.CdCstmr = GetId("CdCstmr");
                this.Model.CdVcl = GetId("CdVcl");
                this.Model.CdYoyaku = GetId("CdYoyaku");

                this.Model.DetailCommonHeader = this.Context.DetailCommonHeaderService.LoadDetailCommonHeaderInfo(11, 3408, 11, 11, this.Model.CdTenpo);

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

        /// <summary>
        /// データを読み込みます。
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="cstmrCd"></param>
        /// <param name="vclCd"></param>
        /// <param name="yoyakuId"></param>
        /// <returns></returns>
        public ActionResult LoadAll(string kaisyaCd, string tenpoCd, decimal cstmrCd, decimal vclCd, decimal yoyakuId)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpo:{1}, cstmrCd:{2}, vclCd:{3}, yoyakuId:{4}",
                kaisyaCd, tenpoCd, cstmrCd, vclCd, yoyakuId));

            var model = new SC9L00227Model();
            // TODO: データ取得

            var content = Content(JsonConvert.SerializeObject(model), "application/json");

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return content;
        }

        /// <summary>
        /// 配下のパーシャルのサービスを呼び出し、予約登録画面の入力内容を保存する
        /// </summary>
        /// <returns>正常終了時は"OK"</returns>
        public object AllCommit()
        {
            try
            {
                var watch = Stopwatch.StartNew();
                var str = new System.IO.StreamReader(Request.InputStream).ReadToEnd();
                var person = JsonConvert.DeserializeObject<CustomerDetailsPersonModel>(str);
                Log.Trace(string.Format("Begin. kaisyaCd:{0}, vclCd:{1}, cstmrCd:{2}, rttCd{3}", person.CdKaisya, person.CdVcl, person.Holder.CdCstmr, person.CdRtt));

                this.Context.Start();
                // TODO:配下のサービスを呼んで登録を行う
                this.Context.Success();

                Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

                return string.Format("OK:{0},{1}", person.Holder.CdCstmr, person.User.CdCstmr); // TODO:何を返せばよいのか。
            }
            catch (Exception ex)
            {
                this.Context.Abort();
                Log.Error(ex);
                return ex.Message;
            }
        }
        #endregion
    }
}
