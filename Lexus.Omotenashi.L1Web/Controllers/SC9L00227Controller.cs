using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Web.Mvc;

namespace Lexus.Omotenashi.L1Web.Controllers
{
    /// <summary>
    /// 予約確認コントローラ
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
        /// 予約確認画面 初期表示処理
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            try
            {
                var watch = Stopwatch.StartNew();

                Model.CdKaisya = UserInfo.CdKaisya;
                Model.CdTenpo = UserInfo.CdSyozoTen;
                Model.CdCstmr = GetId("CdCstmr");
                Model.CdVcl = GetId("CdVcl");
                Model.DtYoyaku = Request["DtYoyaku"];
                Model.TmYotei = Request["TmYotei"];
                // メッセージマスタからメッセージを取得
                Model.LimitMessage = Message[Msg.MSG00230002];

                Log.Info(string.Format("Begin. CdCstmr:{0}, CdVcl:{1}, CdYoyaku:{2}",
                    Model.CdCstmr, Model.CdVcl, Model.CdYoyaku));

                L0ServiceContext l0Context = new L0ServiceContext("SC9L00227", this.Context);

                // 予約ID取得
                List<decimal> yoyakuCdList = l0Context.PurposeService.GetYoyakuId(Model.CdKaisya, Model.CdTenpo, Model.CdCstmr, Model.CdVcl, Model.DtYoyaku, Model.TmYotei);

                // 来店通知ID取得
                decimal? cdRtt = null;

                foreach (var yoyakuCd in yoyakuCdList)
                {
                    decimal? tmp = l0Context.PurposeService.GetRaitenTutiIdByYoyakuId(Model.CdKaisya, Model.CdTenpo, yoyakuCd);

                    if (tmp != null)
                    {
                        cdRtt = tmp;
                        break;
                    }
                }

                if (yoyakuCdList.Count > 0)
                {
                    Model.CdYoyaku = yoyakuCdList[0];
                    Model.DetailCommonHeader = l0Context.DetailCommonHeaderService.LoadDetailCommonHeaderInfo(
                    Model.CdYoyaku,
                    cdRtt,
                    GetNullableId(Model.CdVcl),
                    GetNullableId(Model.CdCstmr),
                    Model.CdTenpo, "0");
                }
                else
                {
                    Model.CdYoyaku = 0;
                    Model.DetailCommonHeader = l0Context.DetailCommonHeaderService.LoadDetailCommonHeaderInfo(
                        null,
                        cdRtt,
                        GetNullableId(Model.CdVcl),
                        GetNullableId(Model.CdCstmr),
                        Model.CdTenpo, "0");
                }

                Log.Info(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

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
        /// ヘッダー再描画処理
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <returns>ビュー</returns>
        public ActionResult ReloadHeader(decimal cdYoyaku, decimal cdVcl, decimal cdCstmr)
        {
            try
            {
                var watch = Stopwatch.StartNew();

                string param = string.Format("()");
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                L0ServiceContext l0Context = new L0ServiceContext("SC9L00227", this.Context);

                // 来店通知ID取得
                decimal? cdRtt = l0Context.PurposeService.GetRaitenTutiIdByYoyakuId(UserInfo.CdKaisya, UserInfo.CdSyozoTen, cdYoyaku);

                // 詳細共通ヘッダー作成処理
                this.Model.DetailCommonHeader = l0Context.DetailCommonHeaderService.LoadDetailCommonHeaderInfo(cdYoyaku, cdRtt, cdVcl, cdCstmr, UserInfo.CdSyozoTen, "0");

                Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));

                return PartialView("_OC9L00229", this.Model.DetailCommonHeader);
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
        /// IDが0の場合はnullとして扱う
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        private decimal? GetNullableId(decimal id)
        {
            if (id == 0)
            {
                return null;
            }
            else
            {
                return id;
            }
        }

        /// <summary>
        /// データを読み込みます。
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="cstmrCd"></param>
        /// <param name="vclCd"></param>
        /// <param name="yoyakuDt"></param>
        /// <param name="yoteiTm"></param>
        /// <param name="yoyakuCd">予約ID</param>
        /// <returns></returns>
        public ActionResult LoadAll(string kaisyaCd, string tenpoCd, decimal cstmrCd, decimal vclCd, string yoyakuDt, string yoteiTm, decimal yoyakuCd)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpo:{1}, cstmrCd:{2}, vclCd:{3}, yoyakuDt:{4}, yoteiTm:{5}",
                kaisyaCd, tenpoCd, cstmrCd, vclCd, yoyakuDt, yoteiTm));

            var model = new SC9L00227Model();
            L0ServiceContext l0Context = new L0ServiceContext("SC9L00227", this.Context);
            model.PurposeList = l0Context.PurposeService.GetPurposeList(kaisyaCd, tenpoCd, cstmrCd, vclCd, yoyakuDt, yoteiTm);
            model.CdYoyaku = model.PurposeList[0].CdYoyaku;
            // 対象日の確認
            var date = DateTime.Now.ToString("yyyyMMdd");
            foreach (var purpose in model.PurposeList)
            {
                if (!string.IsNullOrEmpty(purpose.DdRaiten))
                {
                    date = purpose.DdRaiten;
                    break;
                }
            }
            model.WashWaitTime = l0Context.VehicleWash.GetWashWaitTime(UserInfo.CdKaisya, UserInfo.CdSyozoTen);
            model.GoyomeiList = l0Context.GoyomeiService.LoadGoyomeiList(0, 0, kaisyaCd, tenpoCd, cstmrCd, vclCd, yoyakuDt, yoteiTm, 0, 1);
            decimal cdRtuke = 0;
            if (model.PurposeList[0].CdRtt != 0)
            {
                cdRtuke = model.PurposeList[0].CdRtt;
            }
            // 車両、顧客、予約時間から新代表予約IDを取得
            decimal newRepYoyakuId = 0;
            if (model.PurposeList.Count > 0)
            {
                newRepYoyakuId = l0Context.ReservationService.GetRepresentYoyakuId(kaisyaCd, tenpoCd, vclCd, cstmrCd, model.PurposeList[0].DdRaiten, model.PurposeList[0].TmRaiten);
            }
            model.TransferOfList = l0Context.TransferOfService.LoadTransferOfList(kaisyaCd, tenpoCd, cstmrCd, vclCd, date, cdRtuke, 0, cdYoyaku: newRepYoyakuId);
            model.CautionList = l0Context.CautionService.LoadCautionList(kaisyaCd, tenpoCd, vclCd, cstmrCd, 0);

            // お好み取得
            model.Okonomi = l0Context.SC9L00243Service.GetOkonomiJoho(cstmrCd);
            model.ZyuyoMemoModelList = new ZyuyoMemoListModel();
            model.ZyuyoMemoModelList.ZyuyoMemoModelList = l0Context.ZyuyoMemoService.GetZyuyoMemoList(kaisyaCd, cstmrCd);
            model.ZyuyoMemoModelList.EditMode = 0;

            model.JikiJRenkeiKbn = l0Context.ZyuyoMemoService.GetJikiJRenkeiKbn(kaisyaCd, tenpoCd, cstmrCd);
            model.JikiJErrorMessage = "";

            if (model.JikiJRenkeiKbn == "1")
            {
                model.ZyuyoMemoRecordJikiJUrl = l0Context.ZyuyoMemoService.GetZyuyoMemoRecordJikiJUrl(kaisyaCd, cstmrCd);

                if (String.IsNullOrEmpty(model.ZyuyoMemoRecordJikiJUrl))
                {
                    model.JikiJErrorMessage = l0Context.GetMessage.GetMessage(Msg.MSG00230001, kaisyaCd, tenpoCd);
                }
            }

            var content = Content(JsonConvert.SerializeObject(model), "application/json");

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return content;
        }

        /// <summary>
        /// 編集可能かどうかをチェックします
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cstmrCd">顧客コード</param>
        /// <param name="vclCd">車両コード</param>
        /// <param name="yoyakuDt">予約年月日</param>
        /// <param name="yoteiTm">予約時刻</param>
        /// <returns></returns>
        public object CheckEdit(string kaisyaCd, string tenpoCd, decimal cstmrCd, decimal vclCd, string yoyakuDt, string yoteiTm)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpo:{1}, cstmrCd:{2}, vclCd:{3}, yoyakuDt:{4}, yoteiTm:{5}",
                kaisyaCd, tenpoCd, cstmrCd, vclCd, yoyakuDt, yoteiTm));

            string result = "OK";

            try
            {
                var model = new SC9L00227Model();
                L0ServiceContext l0Context = new L0ServiceContext("SC9L00227", this.Context);
                string resultCode = l0Context.PurposeService.CheckEdit(kaisyaCd, tenpoCd, cstmrCd, vclCd, yoyakuDt, yoteiTm);

                if ("MSG00227001".Equals(resultCode))
                {
                    result = Message[Msg.MSG00227001];
                }
                else if ("MSG00227002".Equals(resultCode))
                {
                    result = Message[Msg.MSG00227002];
                }
                else if ("MSG00227003".Equals(resultCode))
                {
                    result = Message[Msg.MSG00227003];
                }
                else if ("MSG00227004".Equals(resultCode))
                {
                    result = Message[Msg.MSG00227004];
                    Log.Info(string.Format("{0}Parameters：会社コード：{1},店舗コード：{2},顧客ID：{3},車両ID：{4},予約年月日：{5},予約時刻：{6}"
                        , result.Replace("<br>", ""), kaisyaCd, tenpoCd, cstmrCd, vclCd, yoyakuDt, yoteiTm));
                }
            }
            catch (Exception e)
            {
                Log.Error(e);
                result = e.Message;
            }

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return result;

        }

        /// <summary>
        /// 重要メモを読み込みます。
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="cstmrCd"></param>
        /// <param name="vclCd"></param>
        /// <param name="yoyakuDt"></param>
        /// <param name="yoteiTm"></param>
        /// <param name="yoyakuCd">予約ID</param>
        /// <returns></returns>
        public ActionResult LoadZyuyoMemo(string kaisyaCd, string tenpoCd, decimal cstmrCd)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpo:{1}, cstmrCd:{2}", kaisyaCd, tenpoCd, cstmrCd));

            var model = new SC9L00227Model();
            L0ServiceContext l0Context = new L0ServiceContext("SC9L00227", this.Context);

            model.ZyuyoMemoModelList = new ZyuyoMemoListModel();
            model.ZyuyoMemoModelList.ZyuyoMemoModelList = l0Context.ZyuyoMemoService.GetZyuyoMemoList(kaisyaCd, cstmrCd);
            model.ZyuyoMemoModelList.EditMode = 0;

            model.JikiJRenkeiKbn = l0Context.ZyuyoMemoService.GetJikiJRenkeiKbn(kaisyaCd, tenpoCd, cstmrCd);
            model.JikiJErrorMessage = "";

            if (model.JikiJRenkeiKbn == "1")
            {
                model.ZyuyoMemoRecordJikiJUrl = l0Context.ZyuyoMemoService.GetZyuyoMemoRecordJikiJUrl(kaisyaCd, cstmrCd);

                if (String.IsNullOrEmpty(model.ZyuyoMemoRecordJikiJUrl))
                {
                    model.JikiJErrorMessage = l0Context.GetMessage.GetMessage(Msg.MSG00230001, kaisyaCd, tenpoCd);
                }
            }

            var content = Content(JsonConvert.SerializeObject(model), "application/json");

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return content;
        }

        #endregion
    }
}
