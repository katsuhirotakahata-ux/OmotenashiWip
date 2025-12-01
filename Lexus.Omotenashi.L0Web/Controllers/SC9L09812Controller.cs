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
using System.Text;

namespace Lexus.Omotenashi.L0Web.Controllers
{
    public class SC9L09812Controller : BaseController<SC9L09812Model>
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L09812Controller()
            : base(new SC9L09812Model())
        {
        }
        #endregion

        #region 非公開定数

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FuncId = "SC9L09812";

        /// <summary>
        /// 機能名
        /// </summary>
        private const string CarWashPara = "お客様情報編集";
        #endregion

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
                Model.FgCallResave = "0";
                Model.LimitMessage = Message[Msg.MSG00230002];

                if (!string.IsNullOrEmpty(Request["FgCallResave"]))
                {
                    Model.FgCallResave = Request["FgCallResave"];
                }

                // サービスコンテキスト
                L0ServiceContext l0Context = new L0ServiceContext(FuncId, this.Context);

                // 来店通知IDを取得する
                decimal? cdRtt = l0Context.PurposeService.GetRaitenTutiIdByCdCstmr(Model.CdKaisya, Model.CdTenpo, Model.CdCstmr);

                Model.DetailCommonHeader = l0Context.DetailCommonHeaderService.LoadDetailCommonHeaderInfo(
                    GetNullableId(Model.CdYoyaku),
                    cdRtt,
                    GetNullableId(Model.CdVcl),
                    GetNullableId(Model.CdCstmr),
                    Model.CdTenpo, "0");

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
        /// データを読み込みます。
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="cstmrCd"></param>
        /// <param name="vclCd"></param>
        /// <param name="yoyakuId"></param>
        /// <returns></returns>
        public ActionResult LoadAll(string kaisyaCd, string tenpoCd, decimal cstmrCd, decimal vclCd, decimal yoyakuId, decimal rttCd)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpo:{1}, cstmrCd:{2}, vclCd:{3}, yoyakuId:{4}, rttCd:{5}",
                kaisyaCd, tenpoCd, cstmrCd, vclCd, yoyakuId, rttCd));

            var model = new SC9L09812Model();
            L0ServiceContext l0Context = new L0ServiceContext(FuncId, this.Context);
            model.GoyomeiList = new GoyomeiListModel();
            model.GoyomeiList.EditMode = 0;
            model.TransferOfList = new TransferOfListModel();
            model.TransferOfList.EditMode = 0;
            model.ZyuyoMemoModelList = new ZyuyoMemoListModel();
            model.ZyuyoMemoModelList.ZyuyoMemoModelList = l0Context.ZyuyoMemoService.GetZyuyoMemoList(kaisyaCd, cstmrCd);
            model.ZyuyoMemoModelList.EditMode = 1;
            //  留意事項リスト取得
            model.CautionList = l0Context.CautionService.LoadCautionList(kaisyaCd, tenpoCd, vclCd, cstmrCd, 1);

            // お好み取得
            model.Okonomi = l0Context.SC9L00243Service.GetOkonomiJoho(cstmrCd);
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
        /// 配下のパーシャルのサービスを呼び出し、お客様情報編集画面の入力内容を保存する
        /// </summary>
        /// <returns>正常終了時は"OK"</returns>
        public object CommitAll()
        {
            string jsonStr = string.Empty;
            string msgKino = string.Empty;

            try
            {
                var watch = Stopwatch.StartNew();
                jsonStr = new System.IO.StreamReader(Request.InputStream).ReadToEnd();
                var model = JsonConvert.DeserializeObject<SC9L09812Model>(jsonStr);
                Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpoCd:{1}, cstmrCd:{2}, vclCd:{3}, yoyakuId:{4}, rttCd:{5}, chipNo:{6}",
                    model.CdKaisya, model.CdTenpo, model.CdCstmr, model.CdVcl, model.CdYoyaku, model.CdRtt, model.ChipNo));

                if (Encoding.GetEncoding("Shift_JIS").GetByteCount(model.Okonomi) > 250)
                {
                    return Json(new { ResultCode = "NG", Message = Message[Msg.MSG00243001] });
                }
                // サービスコンテキスト
                L0ServiceContext l0Context = new L0ServiceContext(FuncId, this.Context);

                this.Context.Start();

                // 留意事項リスト更新
                l0Context.CautionService.CommitCautionList(model.CautionList);

                // お好み更新
                l0Context.SC9L00243Service.UpdateOkonomiJoho(model.CdCstmr, model.Okonomi);

                this.Context.Success();

                Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

                return Json(new { ResultCode = "OK", Message = string.Empty });
            }
            catch (Exception ex)
            {
                this.Context.Abort();
                Log.Error(ex);
                Log.Error("登録失敗データ:" + jsonStr);

                return Json(new { ResultCode = "NG", Message = WebUtil.GetErrorMessage(1, msgKino, string.Empty) });
            }
        }

        /// <summary>
        /// 重要メモを読み込みます。
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="cstmrCd"></param>
        /// <returns></returns>
        public ActionResult LoadZyuyoMemo(string kaisyaCd, string tenpoCd, decimal cstmrCd)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpo:{1}, cstmrCd:{2}", kaisyaCd, tenpoCd, cstmrCd));

            var model = new SC9L09812Model();
            L0ServiceContext l0Context = new L0ServiceContext(FuncId, this.Context);
            model.ZyuyoMemoModelList = new ZyuyoMemoListModel();
            model.ZyuyoMemoModelList.ZyuyoMemoModelList = l0Context.ZyuyoMemoService.GetZyuyoMemoList(kaisyaCd, cstmrCd);
            model.ZyuyoMemoModelList.EditMode = 1;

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

    }
}
