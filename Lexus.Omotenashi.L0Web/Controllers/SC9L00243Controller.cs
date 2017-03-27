using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Web.Controllers;
using Newtonsoft.Json;
using System;
using System.Diagnostics;
using System.Reflection;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Lexus.Omotenashi.L0Web.Controllers
{
    /// <summary>
    /// 来店詳細コントローラ
    /// </summary>
    public class SC9L00243Controller : BaseController<SC9L00243Model>
    {

        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L00243Controller()
            : base(new SC9L00243Model())
        {
        }
        #endregion

        #region 非公開定数

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FuncId = "SC9L00243";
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
                this.Model.ChipNo = GetId("chipNo");
                this.Model.BackUrl = Request["backUrl"];
                this.Model.ModeM = Request["modeM"];
                this.Model.ModeD = Request["modeD"];
                this.Model.ModeG = Request["modeG"];
                this.Model.ModeT = Request["modeT"];
                this.Model.ModeR = Request["modeR"];

                // サービスコンテキスト
                L0ServiceContext l0Context = new L0ServiceContext(FuncId, this.Context);

                // 詳細共通ヘッダー作成処理
                this.Model.DetailCommonHeader = l0Context.DetailCommonHeaderService.LoadDetailCommonHeaderInfo(null, this.Model.CdRtt, null, null, UserInfo.CdSyozoTen);

                // 予約情報取得
                this.Model.Reservation = l0Context.SC9L00243Service.GetReservationInfo(this.Model.CdRtt);

                // 来店者情報取得
                this.Model.Comstore = new SC9L00243Comstore();
                this.Model.Comstore.FaceList = l0Context.FaceAuthenticationService.GetLinkedFaceInfoList(this.Model.CdRtt);

                // 呈茶情報取得
                this.Model.Teicya = new SC9L00243Teicya();
                // お好み取得
                this.Model.Teicya.Okonomi = l0Context.SC9L00243Service.GetOkonomiJoho(this.Model.DetailCommonHeader.CdCstmr);

                // 呈茶実績リスト取得
                int cnt = 0;
                this.Model.Teicya.TeicyaList = l0Context.TeicyaService.GetTeicyaActual(UserInfo.CdKaisya, UserInfo.CdSyozoTen, this.Model.CdRtt, this.Model.ChipNo, cnt);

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

        private OC9L00229Controller _OC9L00229;

        private OC9L00229Controller OC9L00229
        {
            get { return _OC9L00229 ?? (_OC9L00229 = new OC9L00229Controller()); }
        }

        private SC9L00243Controller _SC9L00243;

        private SC9L00243Controller SC9L00243
        {
            get { return _SC9L00243 ?? (_SC9L00243 = new SC9L00243Controller()); }
        }

        /// <summary>
        /// 全部品のデータを一括で読み込みます。
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="vclCd"></param>
        /// <param name="cstmrCd"></param>
        /// <param name="todoId"></param>
        /// <param name="rttCd"></param>
        /// <param name="yoyakuId"></param>
        /// <param name="yoyakuDate"></param>
        /// <returns></returns>
        public ActionResult LoadAll(decimal rttId, decimal chipNo, string backUrl, string modeM, string modeD, string modeG, string modeT, string modeR)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpo:{1}, vclCd:{2}, cstmrCd:{3}, todoId:{4}, rttCd:{5}, yoyakuId:{6}, yoyakuDate:{7}",
                rttId, chipNo, backUrl, modeM, modeD, modeG, modeT, modeR));

            var model = new DetailPartsModel();

            // 部品毎のデータを並行に取得
            //Parallel.Invoke(
            //    () => { model.OC9L00206 = OC9L00229.GetModel(null, rttId, null, null); }
            //);

            var content = Content(JsonConvert.SerializeObject(model), "application/json");

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return content;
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
