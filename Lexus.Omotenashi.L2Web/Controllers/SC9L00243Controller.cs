using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L2Web.Controllers;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Lexus.Omotenashi.L2Web.Controllers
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
                this.Model.CstmrCd = this.Model.DetailCommonHeader.CdCstmr;
                this.Model.VclCd = this.Model.DetailCommonHeader.CdVcl;

                // 予約情報取得
                this.Model.Reservation = l0Context.SC9L00243Service.GetReservationInfo(this.Model.CdRtt);

                // 来店者情報取得
                this.Model.Comstore = new SC9L00243Comstore();
                this.Model.Comstore.FaceList = l0Context.FaceAuthenticationService.GetLinkedFaceInfoList(this.Model.CdRtt);

                // 呈茶情報取得
                this.Model.Teicya = new SC9L00243Teicya();
                // お好み取得
                this.Model.Teicya.Okonomi = l0Context.SC9L00243Service.GetOkonomiJoho(this.Model.CstmrCd);

                // 呈茶実績リスト取得
                int cnt = 0;
                // TODO:2017/03/30 マージエラー this.Model.Teicya.TeicyaList = l0Context.TeicyaService.GetTeicyaActual(UserInfo.CdKaisya, UserInfo.CdSyozoTen, this.Model.CdRtt, this.Model.ChipNo, cnt);

                // 画面でやり取りするJsonを初期状態で作成する
                SC9L00243JsonData jsonData = new SC9L00243JsonData();
                jsonData.RttId = this.Model.CdRtt;
                jsonData.KyakuList = new List<SC9L00243KyakuData>();
                int tureCnt = 1; // お連れ様人数
                foreach (FaceChipData faceChipData in this.Model.Comstore.FaceList)
                {
                    SC9L00243KyakuData kyaku = new SC9L00243KyakuData();
                    kyaku.KaoTutiId = faceChipData.CdKaotuti;
                    kyaku.KokyakuId = faceChipData.CdCstmr;
                    kyaku.ZokugaraKb = faceChipData.KbZokugara;
                    if (faceChipData.KbZokugara == "0")
                    {
                        kyaku.ZokugaraMj = "ご本人様";
                    }
                    else if (faceChipData.KbZokugara == "9")
                    {
                        kyaku.ZokugaraMj = "お連れ様" + tureCnt++;
                    }
                    kyaku.KaoPath = faceChipData.MjSkaoimg;
                    kyaku.DrinkCdList = new string[] { "" };
                    kyaku.TFuyoFlag = string.Empty;

                    jsonData.KyakuList.Add(kyaku);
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

                // トランザクション開始
                this.Context.Start();

                // 来店者情報
                VisitNoticeLinkedFaceData faceData = new VisitNoticeLinkedFaceData();
                faceData.CdRtt = data.Json.RttId;
                List<FaceChipData> faceChipDataList = new List<FaceChipData>();

                foreach (SC9L00243KyakuData kyaku in data.Json.KyakuList)
                {
                    // 来店者情報
                    FaceChipData faceChipData = new FaceChipData()
                    {
                        CdCstmr = kyaku.KokyakuId,
                        CdKaotuti = kyaku.KaoTutiId,
                        KbZokugara = kyaku.ZokugaraKb
                    };

                    faceChipDataList.Add(faceChipData);

                }

                // 来店者情報登録
                faceData.FaceChipList = faceChipDataList;
                l0Context.FaceAuthenticationService.UpdateLinkedFaceInfo(faceData);

                // 呈茶情報
                List<CustomerTeicyaInfo> customerTeicyaInfoList = new List<CustomerTeicyaInfo>();

                foreach (SC9L00243KyakuData kyaku in data.Json.KyakuList)
                {
                    // 呈茶情報
                    if (!string.IsNullOrEmpty(kyaku.DrinkCdList[0]))
                    {
                        if (kyaku.KokyakuId == 0)
                        {
                            // 顧客IDが設定されていない場合、来店客リストから顧客IDを取得する
                            kyaku.KokyakuId = l0Context.SC9L00243Service.GetCstmrCd(data.Json.RttId, kyaku.KaoTutiId);
                        }

                        CustomerTeicyaInfo customerTeicyaInfo = new CustomerTeicyaInfo()
                        {
                            CstmrCd = kyaku.KokyakuId,
                            DrinkId = kyaku.DrinkCdList[0],
                            HuyoKbn = kyaku.TFuyoFlag
                        };
                        customerTeicyaInfoList.Add(customerTeicyaInfo);
                    }
                }

                // 呈茶実績登録
                CommonParameter cp = new CommonParameter(FuncId)
                {
                    cdKaisya = UserInfo.CdKaisya,
                    cdTenpo = UserInfo.CdSyozoTen
                };

                ServingResultInfo servingResultInfo = new ServingResultInfo()
                {
                    RttCd = data.Json.RttId,
                    RchipNo = data.ChipNo,
                    TAreaCd = string.Empty,
                    TableNo = string.Empty,
                    CustomerTeicyaInfoArray = customerTeicyaInfoList.ToArray()
                };

                l0Context.TeicyaService.SetJisseki(cp, servingResultInfo);

                // お好み更新
                l0Context.SC9L00243Service.UpdateOkonomiJoho(data.CstmrCd, data.Teicya.Okonomi);

                l0Context.GoyomeiService.CommitGoyomeiList(data.GoyomeiList);
                l0Context.TransferOfService.CommitTransferOfList(data.TransferOfList);
                l0Context.CautionService.CommitCautionList(data.CautionList);

                this.Context.Success();

                Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

                return "({" + "\"ResultCode\":" + "\"OK\"" + "})";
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

        /// <summary>
        /// データを読み込みます。
        /// </summary>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="yoyakuId">予約ID</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns>Jsonデータ</returns>
        public ActionResult LoadAll(decimal cstmrCd, decimal vclCd, decimal yoyakuId, decimal rttCd)
        {
            var watch = Stopwatch.StartNew();
            //Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpo:{1}, cstmrCd:{2}, vclCd:{3}, yoyakuId:{4}, rttCd:{5}",
            //    kaisyaCd, tenpoCd, cstmrCd, vclCd, yoyakuId, rttCd));

            // TODO:動作モードをClientから取得し、サービスの最後の引数として渡す

            // データ取得
            L0ServiceContext l0Context = new L0ServiceContext(FuncId, this.Context);
            var model = new SC9L00243Model();
            string kaisyaCd = UserInfo.CdKaisya;
            string tenpoCd = UserInfo.CdSyozoTen;
            model.GoyomeiList = l0Context.GoyomeiService.LoadGoyomeiList(yoyakuId, rttCd, kaisyaCd, tenpoCd, cstmrCd, vclCd, 0);
            model.TransferOfList = l0Context.TransferOfService.LoadTransferOfList(kaisyaCd, tenpoCd, cstmrCd, vclCd, DateTime.Now.ToString("yyyyMMdd"), rttCd, 0);
            model.CautionList = l0Context.CautionService.LoadCautionList(kaisyaCd, tenpoCd, vclCd, cstmrCd, 0);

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
            decimal result = 0;
            if (decimal.TryParse(Request[name], out result))
            {
                return result;
            }
            return 0;
        }

        #endregion
    }
}
