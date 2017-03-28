using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0Web.Controllers;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Text;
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

                // 画面でやり取りするJsonを初期状態で作成する
                SC9L00243JsonData jsonData = new SC9L00243JsonData();
                jsonData.RttId = this.Model.CdRtt;
                foreach (FaceChipData faceChipData in this.Model.Comstore.FaceList)
                {
                    SC9L00243KyakuData kyaku = new SC9L00243KyakuData();
                    kyaku.KaoTutiId = faceChipData.CdKaotuti;
                    kyaku.KokyakuId = faceChipData.CdCstmr;
                    kyaku.ZokugaraKb = faceChipData.KbZokugara;
                    kyaku.ZokugaraMj = GetZokugaraName(faceChipData.KbZokugara);
                    kyaku.KaoPath = faceChipData.MjLkaoimg;
                }

                this.Model.InitJsonData = JsonConvert.SerializeObject(jsonData);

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
        /// 登録処理
        /// </summary>
        /// <returns>正常終了時は"OK"</returns>
        [HttpPost]
        public object Commit()
        {
            try
            {
                var watch = Stopwatch.StartNew();
                var str = new System.IO.StreamReader(Request.InputStream).ReadToEnd();
                var data = JsonConvert.DeserializeObject<SC9L00243Model>(str);

                if (Encoding.GetEncoding("Shift_JIS").GetByteCount(data.Teicya.Okonomi) > 230)
                {
                    return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"" + Message[Msg.MSG00243001] + "\"" + "})";
                }

                // サービスコンテキスト
                L0ServiceContext l0Context = new L0ServiceContext(FuncId, this.Context);

                this.Context.Start();

                // お好み更新
                l0Context.SC9L00243Service.UpdateOkonomiJoho(data.CstmrCd, data.Teicya.Okonomi);

                // 来店者情報登録
                VisitNoticeLinkedFaceData faceData = new VisitNoticeLinkedFaceData();
                faceData.CdRtt = data.CdRtt;
                faceData.FaceChipList = data.Comstore.FaceList;
                l0Context.FaceAuthenticationService.UpdateLinkedFaceInfo(faceData);

                // 呈茶実績登録
                ServingResultInfo servingResultInfo = new ServingResultInfo();
                servingResultInfo.RttCd = data.CdRtt;
                servingResultInfo.RchipNo = data.ChipNo;
                servingResultInfo.TAreaCd = string.Empty;
                servingResultInfo.TableNo = string.Empty;

                List<CustomerInfoArray> customerInfoArrayList = new List<CustomerInfoArray>();

                l0Context.TeicyaService.SetJisseki(UserInfo.CdKaisya, UserInfo.CdSyozoTen, servingResultInfo);

                this.Context.Success();

                Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

                return "OK:";
            }
            catch (Exception ex)
            {
                Log.Error(ex);
                return ex.Message;
            }
        }

        /// <summary>
        /// 予約情報画面再描画処理
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public ActionResult ReloadReservation(decimal cdRtt)
        {
            try
            {
                var watch = Stopwatch.StartNew();

                string param = string.Format("()");
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                L0ServiceContext l0Context = new L0ServiceContext(FuncId);
                // 予約情報取得
                this.Model.Reservation = l0Context.SC9L00243Service.GetReservationInfo(cdRtt);

                Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));

                return PartialView("_SC9L00243_Reservation", Model.Reservation);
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

        /// <summary>
        /// 続柄区分より続柄名称を取得します。
        /// </summary>
        /// <param name="KbZokugara">続柄区分</param>
        /// <returns>続柄名称</returns>
        private string GetZokugaraName(string KbZokugara)
        {
            string name = "";
            switch (KbZokugara)
            {
                case "0":
                    name = "ご本人";
                    break;
                case "1":
                    name = "配偶者";
                    break;
                case "2":
                    name = "お子様";
                    break;
                case "3":
                    name = "ご両親";
                    break;
                case "4":
                    name = "ご友人";
                    break;
                case "9":
                    name = "お連れ様";
                    break;
                default:
                    break;
            }
            return name;
        }

        #endregion
    }
}
