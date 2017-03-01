using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Models.SC9L30303;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service.Views;
using Lexus.Omotenashi.L3Biz.Service.Interface.Views;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class SC9L30303Controller : BaseController<SC9L30303Model>
    {
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "SC9L30303";
        
        /// <summary>
        /// エラーコード
        /// </summary>
        private enum RetCode 
        { 
            None = 0,
            ErrSetMainChipCustomer,
            ErrNotify
        }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30303Controller()
            : base(new SC9L30303Model())
        {
        }

        #region "部分Viewのコントローラ"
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

        private OC9L00213Controller _OC9L00213;
        private OC9L00213Controller OC9L00213
        {
            get { return _OC9L00213 ?? (_OC9L00213 = new OC9L00213Controller()); }
        }

        private OC9L00214Controller _OC9L00214;
        private OC9L00214Controller OC9L00214
        {
            get { return _OC9L00214 ?? (_OC9L00214 = new OC9L00214Controller()); }
        }

        private OC9L00215Controller _OC9L00215;
        private OC9L00215Controller OC9L00215
        {
            get { return _OC9L00215 ?? (_OC9L00215 = new OC9L00215Controller()); }
        }
        #endregion

        /// <summary>
        /// 詳細画面初期描画
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdRtt"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        public ActionResult Index(string cdKaisya, string cdTenpo, decimal cdRtt, decimal chipNo)
        {
            Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, cdKaisya, cdTenpo, cdRtt, chipNo));
            
            // パラメータ取得
            this.Model.parameter.cdKaisya = cdKaisya;
            this.Model.parameter.cdTenpo = cdTenpo;
            this.Model.parameter.idRtt = cdRtt;
            this.Model.parameter.noChip = chipNo;

            //this.Model = this.Context.SC9L30303.GetParameter(cdKaisya, cdTenpo, cdRtt, chipNo);

            Log.Trace(LogUtil.CreateCommonEndMsg(this.Context.UserId, cdKaisya, cdTenpo));
            return View(this.Model);
        }

        /// <summary>
        /// 全部品のデータを一括で読み込みます。
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdRtt"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        public ActionResult LoadAll(string cdKaisya, string cdTenpo, decimal cdRtt, decimal chipNo)
        {

            Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, cdKaisya, cdTenpo, cdRtt, chipNo));

            try
            {
                // パラメータ取得
                this.Model = this.Context.SC9L30303.GetParameter(cdKaisya, cdTenpo, cdRtt, chipNo);
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }

            DateTime dtYoyaku = new DateTime();
            DateTime.TryParse(Model.parameter.dtYoyaku, out dtYoyaku);

            // 部品毎のデータを並行に取得
            OC9L00213Model OC9L00213Data = null;

            Parallel.Invoke(
                // お客様情報
                () => { Model.partsData.OC9L00206 = OC9L00206.GetModel(Model.parameter.cdKaisya, Model.parameter.cdTenpo, Model.parameter.idVehicle, Model.parameter.idCustomer, Model.parameter.idRtt, Url); },
                // 車両情報
                () => { Model.partsData.OC9L00207 = OC9L00207.GetModel((decimal)Model.parameter.idVehicle, (decimal)Model.parameter.idCustomer); },
                // 作業状況
                () => { Model.partsData.OC9L00214 = OC9L00214.GetModel(Model.parameter.cdKaisya, Model.parameter.cdTenpo, (decimal)Model.parameter.idRtt); },
                // 来店者情報
                () => { OC9L00213Data = OC9L00213.GetModel(Model.parameter.cdKaisya, Model.parameter.cdTenpo, (decimal)Model.parameter.idRtt, Model.parameter.idCustomerChip.ToString(), Model.parameter.noChip.ToString(), null); },
                // 来店者メモ情報
                () => { Model.partsData.OC9L00215 = OC9L00215.GetModel(Model.parameter.cdKaisya, Model.parameter.cdTenpo, (decimal)Model.parameter.idCustomerChip, (decimal)Model.parameter.idRtt, Model.parameter.noChip); },
                // ToDo
                () => { Model.partsData.OC9L00210 = OC9L00210.GetModel(Model.parameter.cdKaisya, Model.parameter.cdTenpo, Model.parameter.idTodo); },
                // 留意事項
                () => { Model.partsData.OC9L00211 = OC9L00211.GetModel(Model.parameter.cdKaisya, Model.parameter.cdTenpo, Model.parameter.idVehicle, Model.parameter.idCustomer, dtYoyaku); }
            );

            ViewData["OC9L00213Model"] = OC9L00213Data;
            using (var sw = new StringWriter())
            {
                var viewResult = ViewEngines.Engines.FindPartialView(this.ControllerContext, "_OC9L00213");
                var viewContext = new ViewContext(this.ControllerContext, viewResult.View, ViewData, TempData, sw);
                viewResult.View.Render(viewContext, sw);
                Model.partsData.OC9L00213 = sw.GetStringBuilder().ToString();
            }



            var content = Content(JsonConvert.SerializeObject(this.Model), "application/json");

            Log.Trace(LogUtil.CreateCommonEndMsg(this.Context.UserId, cdKaisya, cdTenpo));

            return content;
        }

        /// <summary>
        /// 登録ボタン押下時の最終処理
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdRtt"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        public string CommitFinally(string cdKaisya, string cdTenpo, decimal rttId, string befTArea, string aftTArea, string befTableNo, string aftTableNo)
        {
            RetCode rc = RetCode.None;

            // メインチップの顧客ＩＤを変更
            rc = SetMainChipCustomer(cdKaisya, cdTenpo, rttId);
            if (rc != RetCode.None)
                return "メインチップ顧客変更失敗";

            // 各画面に通知送信
            rc = Notify(cdKaisya, cdTenpo, rttId, befTArea, aftTArea, befTableNo, aftTableNo);
            if (rc != RetCode.None)
                return "通知失敗";

            return "OK";
        }

        /// <summary>
        /// 通知を送信する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdRtt"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        private RetCode Notify(string cdKaisya, string cdTenpo, decimal rttId, string befTArea, string aftTArea, string befTableNo, string aftTableNo)
        {
            RetCode ret = RetCode.None;
            try
            {
                CommonKey cmnKey = new CommonKey();
                cmnKey.KaisyaCd = cdKaisya;
                cmnKey.TenpoCd = cdTenpo;
                L3ServiceContext l3ServiceContent = new L3ServiceContext(FUNC_ID);
                Log.Info(LogUtil.CreateCommonMsg(FUNC_ID, UserInfo.CdSyain, "Visitor Move prevTArea[" + befTArea + "] -> nextTArea[" + aftTArea + "]"));
                l3ServiceContent.L3PushNotify.SendNotifyVisitorDetailUpDate(FUNC_ID, cmnKey, rttId, befTArea, aftTArea);

                var l0Context = new L0ServiceContext(FUNC_ID);
                foreach (var info in l0Context.SendNotifyUpdateCustomerInfoService.GetUpdateCustomerInfo(cdKaisya, cdTenpo, rttId))
                {
                    l0Context.SendNotifyUpdateCustomerInfoService.SendNotifyUpdateCustomerInfo(cdKaisya, cdTenpo, rttId, info.CustomerId, befTArea, befTableNo);
                }
            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                ret = RetCode.ErrNotify;
            }
            return ret;
        }

        /// <summary>
        /// メインチップ顧客を変更する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        private RetCode SetMainChipCustomer(string cdKaisya, string cdTenpo, decimal rttId)
        {
            RetCode ret = RetCode.None;
            try
            {
                // トランザクション開始
                L0ServiceContext l0ServiceContent = new L0ServiceContext(FUNC_ID, this.Context);
                this.Context.Start();

                // メインチップ顧客を変更する
                l0ServiceContent.VisitorService.SetMainChipCustomer(cdKaisya, cdTenpo, rttId);

                // トランザクション終了[コミット]
                this.Context.Success();
            }
            catch (Exception ex)
            {
                // トランザクション終了[ロールバック]
                this.Context.Abort();
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                ret = RetCode.ErrSetMainChipCustomer;
            }
            return ret;
        }

    }
}
