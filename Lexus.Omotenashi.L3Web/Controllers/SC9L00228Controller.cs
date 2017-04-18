using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Mvc;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    /// <summary>
    /// 予約登録コントローラ
    /// </summary>
    public class SC9L00228Controller : BaseController<SC9L00228Model>
    {

        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L00228Controller()
            : base(new SC9L00228Model())
        {
        }
        #endregion

        #region 非公開定数

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FuncId = "SC9L00228";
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

                Model.CdKaisya = UserInfo.CdKaisya;
                Model.CdTenpo = UserInfo.CdSyozoTen;
                Model.CdCstmr = GetId("CdCstmr");
                Model.CdVcl = GetId("CdVcl");
                Model.CdYoyaku = GetId("CdYoyaku");
                Model.CdRtt = GetId("CdRtt");
                Model.ChipNo = GetId("ChipNo");

                Log.Info(string.Format("Begin. CdCstmr:{0}, CdVcl:{1}, CdYoyaku:{2}, CdRtt:{3}, ChipNo:{4}",
                    Model.CdCstmr, Model.CdVcl, Model.CdYoyaku, Model.CdRtt, Model.ChipNo));

                L0ServiceContext l0Context = new L0ServiceContext("SC9L00228", this.Context);

                Model.DetailCommonHeader = l0Context.DetailCommonHeaderService.LoadDetailCommonHeaderInfo(
                    GetNullableId(Model.CdYoyaku),
                    GetNullableId(Model.CdRtt),
                    GetNullableId(Model.CdVcl),
                    GetNullableId(Model.CdCstmr),
                    Model.CdTenpo);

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
        /// <param name="yoyakuId"></param>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        public ActionResult LoadAll(string kaisyaCd, string tenpoCd, decimal cstmrCd, decimal vclCd, decimal yoyakuId, decimal rttCd)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpo:{1}, cstmrCd:{2}, vclCd:{3}, yoyakuId:{4}, rttCd:{5}",
                kaisyaCd, tenpoCd, cstmrCd, vclCd, yoyakuId, rttCd));

            // データ取得
            L0ServiceContext l0Context = new L0ServiceContext("SC9L00228", this.Context);

            var model = new SC9L00228Model();
            model.MokutekiMasterList = l0Context.PurposeService.GetMokutekiMasterList(kaisyaCd, tenpoCd);
            model.OtherMokutekiMasterList = l0Context.PurposeService.GetOtherMokutekiMasterList(kaisyaCd, tenpoCd);
            model.TimeInterval = l0Context.PurposeService.GetTimeInterval(kaisyaCd, tenpoCd);
            model.PurposeList = l0Context.PurposeService.GetPurposeList(yoyakuId, rttCd);
            model.WashWaitTime = l0Context.VehicleWash.GetWashWaitTime(UserInfo.CdKaisya, UserInfo.CdSyozoTen);
            model.GoyomeiList = l0Context.GoyomeiService.LoadGoyomeiList(yoyakuId, rttCd, kaisyaCd, tenpoCd, cstmrCd, vclCd, 1, 1);
            model.TransferOfList = l0Context.TransferOfService.LoadTransferOfList(kaisyaCd, tenpoCd, cstmrCd, vclCd, DateTime.Now.ToString("yyyyMMdd"), rttCd, 1);
            model.CautionList = l0Context.CautionService.LoadCautionList(kaisyaCd, tenpoCd, vclCd, cstmrCd, 1);

            var content = Content(JsonConvert.SerializeObject(model), "application/json");

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return content;
        }

        /// <summary>
        /// 配下のパーシャルのサービスを呼び出し、予約登録画面の入力内容を保存する
        /// </summary>
        /// <returns>正常終了時は"OK"</returns>
        public object CommitAll()
        {
            try
            {
                var watch = Stopwatch.StartNew();
                var str = new System.IO.StreamReader(Request.InputStream).ReadToEnd();
                var model = JsonConvert.DeserializeObject<SC9L00228Model>(str);
                Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpo:{1}, cstmrCd:{2}, vclCd:{3}, yoyakuId:{4}, rttCd:{5}, chipNo:{6}",
                    model.CdKaisya, model.CdTenpo, model.CdCstmr, model.CdVcl, model.CdYoyaku, model.CdRtt, model.ChipNo));

                L0ServiceContext l0Context = new L0ServiceContext("SC9L00228", this.Context);
                l0Context.Start();
                // データ登録
                var newCdYoyaku = l0Context.PurposeService.UpdatePurposeList(model.PurposeList);
                if (newCdYoyaku != 0)
                {
                    model.GoyomeiList.CdYoyaku = newCdYoyaku;
                }
                l0Context.GoyomeiService.CommitGoyomeiList(model.GoyomeiList);
                l0Context.TransferOfService.CommitTransferOfList(model.TransferOfList);
                l0Context.CautionService.CommitCautionList(model.CautionList);

                l0Context.Success();

                Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

                return "OK";
            }
            catch (ApplicationException aex)
            {
                Log.Error(aex);
                string msg = aex.Message;
                if (PurposeService.ERR_CD_FAILED_WASH_PLAN_LINK.Equals(msg))
                {
                    msg = Message[Msg.MSG00228001];
                }
                this.Context.Abort();
                return msg;
            }
            catch (Exception ex)
            {
                this.Context.Abort();
                Log.Error(ex);
                return ex.Message;
            }
        }

        /// <summary>
        /// 洗車予約を取得します。
        /// </summary>s
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        public object GetCarWashReservation(string kaisyaCd, string tenpoCd, decimal rttCd)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpo:{1}, rttCd:{2}", kaisyaCd, tenpoCd, rttCd));

            try
            {
                L0ServiceContext l0Context = new L0ServiceContext("SC9L00228", this.Context);
                l0Context.Start();
                l0Context.PurposeService.UpdateCarWashInfo(kaisyaCd, tenpoCd, rttCd);
                l0Context.Success();

                Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
                return "OK";
            }
            catch (Exception ex)
            {
                this.Context.Abort();
                Log.Error(ex);
                return ex.Message;
            }
        }

        /// <summary>
        /// 洗車予約をキャンセルします。
        /// </summary>s
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        public object CancelCarWashReservation(string kaisyaCd, string tenpoCd, decimal rttCd)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpo:{1}, rttCd:{2}", kaisyaCd, tenpoCd, rttCd));

            try
            {
                L0ServiceContext l0Context = new L0ServiceContext("SC9L00228", this.Context);
                l0Context.Start();
                l0Context.PurposeService.CancelCarWashInfo(kaisyaCd, tenpoCd, rttCd);
                l0Context.Success();

                Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
                return "OK";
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
