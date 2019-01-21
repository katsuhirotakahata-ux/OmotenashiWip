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
        #endregion

        public ActionResult Index()
        {
            try
            {
                var watch = Stopwatch.StartNew();

                Model.CdKaisya = UserInfo.CdKaisya;
                Model.CdTenpo = UserInfo.CdSyozoTen;
                Model.CdCstmr = 12286;
                Model.CdVcl = 9623;
                Model.DtYoyaku = "20181129";
                Model.TmYotei = "1445";

                Log.Info(string.Format("Begin. CdCstmr:{0}, CdVcl:{1}, CdYoyaku:{2}",
                    Model.CdCstmr, Model.CdVcl, Model.CdYoyaku));

                L0ServiceContext l0Context = new L0ServiceContext("SC9L09812", this.Context);

                // 予約ID取得
                List<decimal> yoyakuCdList = l0Context.PurposeService.GetYoyakuId(Model.CdKaisya, Model.CdTenpo, Model.CdCstmr, Model.CdVcl, Model.DtYoyaku, Model.TmYotei);

                if (yoyakuCdList.Count > 0)
                {
                    Model.CdYoyaku = yoyakuCdList[0];
                    Model.DetailCommonHeader = l0Context.DetailCommonHeaderService.LoadDetailCommonHeaderInfo(
                    Model.CdYoyaku,
                    null,
                    GetNullableId(Model.CdVcl),
                    GetNullableId(Model.CdCstmr),
                    Model.CdTenpo, "0");
                }
                else
                {
                    Model.CdYoyaku = 0;
                    Model.DetailCommonHeader = l0Context.DetailCommonHeaderService.LoadDetailCommonHeaderInfo(
                        null,
                        null,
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
        /// データを読み込みます。
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="cstmrCd"></param>
        /// <param name="vclCd"></param>
        /// <param name="yoyakuId"></param>
        /// <returns></returns>
        public ActionResult LoadAll(string kaisyaCd, string tenpoCd, decimal cstmrCd, decimal vclCd, string yoyakuDt, string yoteiTm)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpo:{1}, cstmrCd:{2}, vclCd:{3}, yoyakuDt:{4}, yoteiTm:{5}",
                kaisyaCd, tenpoCd, cstmrCd, vclCd, yoyakuDt, yoteiTm));

            var model = new SC9L09812Model();
            L0ServiceContext l0Context = new L0ServiceContext("SC9L09812", this.Context);
            //model.PurposeList = l0Context.PurposeService.GetPurposeList(kaisyaCd, tenpoCd, cstmrCd, vclCd, yoyakuDt, yoteiTm);
            //model.CdYoyaku = model.PurposeList[0].CdYoyaku;
            //// 対象日の確認
            //var date = DateTime.Now.ToString("yyyyMMdd");
            //foreach (var purpose in model.PurposeList)
            //{
            //    if (!string.IsNullOrEmpty(purpose.DdRaiten))
            //    {
            //        date = purpose.DdRaiten;
            //        break;
            //    }
            //}
            //model.WashWaitTime = l0Context.VehicleWash.GetWashWaitTime(UserInfo.CdKaisya, UserInfo.CdSyozoTen);
            //model.GoyomeiList = l0Context.GoyomeiService.LoadGoyomeiList(0, 0, kaisyaCd, tenpoCd, cstmrCd, vclCd, yoyakuDt, yoteiTm, 0, 1);
            model.GoyomeiList = new GoyomeiListModel();
            model.GoyomeiList.EditMode = 0;
            //decimal cdRtuke = 0;
            //if (model.PurposeList[0].CdRtt != 0)
            //{
            //    cdRtuke = model.PurposeList[0].CdRtt;
            //}
            //model.TransferOfList = l0Context.TransferOfService.LoadTransferOfList(kaisyaCd, tenpoCd, cstmrCd, vclCd, date, cdRtuke, 0);
            model.TransferOfList = new TransferOfListModel();
            model.TransferOfList.EditMode = 0;
            model.CautionList = l0Context.CautionService.LoadCautionList(kaisyaCd, tenpoCd, vclCd, cstmrCd, 1);

            // お好み取得
            model.Okonomi = l0Context.SC9L00243Service.GetOkonomiJoho(cstmrCd);
            var content = Content(JsonConvert.SerializeObject(model), "application/json");

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return content;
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
