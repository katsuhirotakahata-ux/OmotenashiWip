using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Reflection;
using System.Diagnostics;
using System.Threading.Tasks;
using System.IO;
using Newtonsoft.Json;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L2Biz.Models;

namespace Lexus.Omotenashi.L2Web.Controllers
{
    public class SC9L20116Controller : BaseController<SC9L20116Model>
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L20116Controller()
            : base(new SC9L20116Model())
        {

        }

        #endregion

        #region 各種コントローラー

        private OC9L00206Controller _OC9L00206;

        private OC9L00206Controller OC9L00206
        {
            get { return _OC9L00206 ?? (_OC9L00206 = new OC9L00206Controller()); }
        }

        private OC9L00207Controller _OC9L00207;

        private OC9L00207Controller OC9L00207
        {
            get { return _OC9L00207 ?? (_OC9L00207 = new OC9L00207Controller()); }
        }

        private OC9L00208Controller _OC9L00208;

        private OC9L00208Controller OC9L00208
        {
            get { return _OC9L00208 ?? (_OC9L00208 = new OC9L00208Controller()); }
        }

        private OC9L00209Controller _OC9L00209;

        private OC9L00209Controller OC9L00209
        {
            get { return _OC9L00209 ?? (_OC9L00209 = new OC9L00209Controller()); }
        }

        private OC9L00210Controller _OC9L00210;

        private OC9L00210Controller OC9L00210
        {
            get { return _OC9L00210 ?? (_OC9L00210 = new OC9L00210Controller()); }
        }

        private OC9L00211Controller _OC9L00211;

        private OC9L00211Controller OC9L00211
        {
            get { return _OC9L00211 ?? (_OC9L00211 = new OC9L00211Controller()); }
        }

        private OC9L00212Controller _OC9L00212;

        private OC9L00212Controller OC9L00212
        {
            get { return _OC9L00212 ?? (_OC9L00212 = new OC9L00212Controller()); }
        }

        private OC9L00213Controller _OC9L00213;

        private OC9L00213Controller OC9L00213
        {
            get { return _OC9L00213 ?? (_OC9L00213 = new OC9L00213Controller()); }
        }

        #endregion

        #region 非公開定数

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "SC9L20116";

        #endregion

        #region 公開関数

        /// <summary>
        /// 初期表示
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            var watch = Stopwatch.StartNew();
            try
            {
                Log.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

                // プッシュID登録
                if (this.Model != null)
                {
                    this.Model.PushUserId = FUNC_ID + "@" + UserInfo.CdHanbaiten + UserInfo.CdKaisya + UserInfo.CdSyozoTen.PadRight(3, ' ');
                    this.Model.kaiyaCd = UserInfo.CdKaisya;
                    this.Model.tenpoCd = UserInfo.CdSyozoTen.PadRight(3, ' ');
                    if (!string.IsNullOrEmpty(Request["RaitenTutiId"]))
                    {
                        this.Model.RaitenTutiId = decimal.Parse(Request["RaitenTutiId"]);
                    }
                    this.Model.RaitenMokutekiCode = Request["RaitenMokutekiCode"];
                    this.Model.RaitenMokutekiName = Request["RaitenMokutekiName"];
                    this.Model.MatiGaisyutuKbn = Request["MatiGaisyutuKbn"];
                    this.Model.ModoriDate = Request["ModoriDate"];
                    this.Model.ModoriTime = Request["ModoriTime"];

                    if (!string.IsNullOrEmpty(Request["DisplayType"]))
                    {
                        this.Model.DisplayType = Request["DisplayType"];
                    }
                    else
                    {
                        this.Model.DisplayType = "0";
                    }

                    this.Model.notifyEntity = this.Context.SC9L20116Service.GetNotifyVisitInfo(this.Model.RaitenTutiId);
                }

                Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
                return View(this.Model);
            }
            catch (Exception e)
            {
                Log.Error(e);
                throw;
            }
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
        public ActionResult LoadAll(string kaisyaCd, string tenpoCd, decimal vclCd, decimal cstmrCd, decimal todoId, decimal rttCd, decimal yoyakuId
            , decimal mokutekiCode, string mokutekiName, string matiGaisyutuKbn, string modoriDate, string modoriTime)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpo:{1}, vclCd:{2}, cstmrCd:{3}, todoId:{4}, rttCd:{5}, yoyakuId:{6}, mokutekiCode:{7}, mokutekiName:{8}, matiGaisyutuKbn:{9}, modoriDate:{10}, modoriTime:{11}",
                kaisyaCd, tenpoCd, vclCd, cstmrCd, todoId, rttCd, yoyakuId, mokutekiCode, mokutekiName, matiGaisyutuKbn, modoriDate, modoriTime));

            var model = new DetailPartsModel();

            // 部品毎のデータを並行に取得
            OC9L00212Model OC9L00212Data = null;
            OC9L00213Model OC9L00213Data = null;
            Parallel.Invoke(
                () => { model.OC9L00206 = OC9L00206.GetModel(kaisyaCd, tenpoCd, vclCd, cstmrCd, rttCd, Url); },
                () => { model.OC9L00207 = OC9L00207.GetModel(vclCd, cstmrCd); },
                () => { model.OC9L00208 = OC9L00208.GetModel(kaisyaCd, tenpoCd, vclCd, cstmrCd); },
                () => { model.OC9L00209 = OC9L00209.GetModel(kaisyaCd, tenpoCd, yoyakuId, rttCd); },
                () => { model.OC9L00210 = OC9L00210.GetModel(kaisyaCd, tenpoCd, todoId); },
                () => { model.OC9L00211 = OC9L00211.GetModel(kaisyaCd, tenpoCd, vclCd, cstmrCd, DateTime.Now); },
                () => { OC9L00212Data = OC9L00212.GetModel(kaisyaCd, tenpoCd, rttCd, mokutekiCode, mokutekiName, matiGaisyutuKbn, modoriDate, modoriTime); },
                () => { OC9L00213Data = OC9L00213.GetModel(kaisyaCd, tenpoCd, rttCd, null, null, null); }
            );

            ViewData["OC9L00212Model"] = OC9L00212Data;
            ViewData["OC9L00213Model"] = OC9L00213Data;

            using (var sw = new StringWriter())
            {
                var viewResult = ViewEngines.Engines.FindPartialView(this.ControllerContext, "_OC9L00212");
                var viewContext = new ViewContext(this.ControllerContext, viewResult.View, ViewData, TempData, sw);
                viewResult.View.Render(viewContext, sw);
                model.OC9L00212 = sw.GetStringBuilder().ToString();
            }

            using (var sw = new StringWriter())
            {
                var viewResult = ViewEngines.Engines.FindPartialView(this.ControllerContext, "_OC9L00213");
                var viewContext = new ViewContext(this.ControllerContext, viewResult.View, ViewData, TempData, sw);
                viewResult.View.Render(viewContext, sw);
                model.OC9L00213 = sw.GetStringBuilder().ToString();
            }

            var content = Content(JsonConvert.SerializeObject(model), "application/json");

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return content;
        }

        /// <summary>
        /// 来店通知チップのステータスチェック
        /// </summary>
        /// <returns>true/false</returns>
        public string CheckNotifyVisitInfo(decimal notifyVisitId)
        {
            var watch = Stopwatch.StartNew();
            try
            {
                Log.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

                bool ret = this.Context.SC9L20116Service.CheckNotifyVisitInfo(notifyVisitId);

                string msg = string.Empty;
                if (ret)
                {
                    msg = "True";
                }
                else
                {
                    msg = Message[Msg.MSG20116001];
                }

                Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
                return msg;
            }
            catch (Exception e)
            {
                Log.Error(e);
                throw;
            }
        }

        /// <summary>
        /// 来店目的情報を更新する
        /// </summary>
        /// <returns>true/false</returns>
        public void UpdateNotifyVisitInfo(decimal notifyVisitId, decimal cstmrCd, string cameraCd, string displayType)
        {
            var watch = Stopwatch.StartNew();
            try
            {
                string param = string.Format("(param:notifyVisitId=[{0}],cstmrCd=[{1}],cameraCd=[{2}],displayType=[{3}])", notifyVisitId, cstmrCd, cameraCd, displayType);
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                L0ServiceContext l0ServiceContent = new L0ServiceContext(FUNC_ID, this.Context);

                // トランザクション開始
                this.Context.Start();

                var rnt = 0;
                if (displayType == "0")
                {
                    // パラメータ．処理タイプが「0：受付登録」の場合
                    // 来店目的情報を更新する
                    //this.Context.SC9L20116Service.UpdateNotifyVisitInfo(notifyVisitId, DateTime.Now, L2Constant.TVWL225TConst.CD_UKEST.ReceptionComplete, UserInfo.CdSyain);

                    //AC9L30312_来店者情報登録APIの呼び出し
                    // 来店客リストよりメインとなる顧客の顧客IDを取得する
                    decimal mainCstId = l0ServiceContent.ReceptionService.GetRaitenKyakuMeinKyakuId(notifyVisitId);
                    if (mainCstId == 0)
                    {
                        // 取得できない場合は、名義人の顧客IDを指定
                        //rnt = l0ServiceContent.VisitorService.SetInitStatus(UserInfo.CdKaisya, UserInfo.CdSyozoTen, notifyVisitId, cstmrCd);
                    }
                    else
                    {
                        // 取得できる場合は、メインとなる顧客の顧客IDを指定
                        //rnt = l0ServiceContent.VisitorService.SetInitStatus(UserInfo.CdKaisya, UserInfo.CdSyozoTen, notifyVisitId, mainCstId);
                    }
                }
                else
                {
                    // パラメータ．処理タイプが「1：受付修正」の場合
                    //AC9L30312_来店者情報登録APIの呼び出し
                    rnt = l0ServiceContent.VisitorService.SetMainChipCustomer(UserInfo.CdKaisya, UserInfo.CdSyozoTen, notifyVisitId);

                    // 洗車予約の確定処理
                    l0ServiceContent.ReceptionService.CarWashReservComplete(UserInfo.CdKaisya, UserInfo.CdSyozoTen, notifyVisitId);
                }

                // トランザクション終了[コミット]
                this.Context.Success();

                if (rnt == 0)
                {
                    //AC9L30331_顧客情報更新通知：SendNotifyUpdateCustomerInfoメソッドを実施する
                    l0ServiceContent.SendNotifyUpdateCustomerInfoService.SendNotifyUpdateCustomerInfo(UserInfo.CdKaisya, UserInfo.CdSyozoTen, notifyVisitId, false);
                }
                else
                {
                    return;
                }

                Dictionary<string, string> pushParams = new Dictionary<string, string>();

                // SC9L20115 来店表示(管理モニター)へのPush通知
                pushParams.Add("CAMERACODE", cameraCd);
                l0ServiceContent.GeneralPurposeNotification.Notify(UserInfo.CdKaisya, UserInfo.CdSyozoTen, "2180", pushParams);

                // SC9L30302 お客様行先管理へのPush通知
                pushParams = new Dictionary<string, string>();
                pushParams.Add("kaisyaCd", UserInfo.CdKaisya);
                pushParams.Add("tenpoCd", UserInfo.CdSyozoTen);
                pushParams.Add("rttCd", notifyVisitId.ToString());
                if (displayType == "0")
                {
                    // パラメータ．処理タイプが「0：受付登録」の場合
                    // SC9L30302 お客様行先管理へのPush通知
                    l0ServiceContent.GeneralPurposeNotification.Notify(UserInfo.CdKaisya, UserInfo.CdSyozoTen, "2030", pushParams);
                }
                else
                {
                    // パラメータ．処理タイプが「1：受付修正」の場合
                    //SC9L30302 お客様行先管理へのPush通知
                    l0ServiceContent.GeneralPurposeNotification.Notify(UserInfo.CdKaisya, UserInfo.CdSyozoTen, "4240", pushParams);
                }

                // SC9L20128 来店通知(AS、警備用）へのPush通知
                //if (displayType == "0")
                //{
                //    // パラメータ．処理タイプが「0：受付登録」の場合のみ実施
                //    pushParams = new Dictionary<string, string>();
                //    pushParams.Add("TUTI", notifyVisitId.ToString());
                //    l0ServiceContent.GeneralPurposeNotification.Notify(UserInfo.CdKaisya, UserInfo.CdSyozoTen, "2080", pushParams);
                //}

                Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            }
            catch (Exception e)
            {
                // トランザクション終了[ロールバック]
                this.Context.Abort();

                Log.Error(e);
                throw;
            }
        }

        #endregion
    }
}
