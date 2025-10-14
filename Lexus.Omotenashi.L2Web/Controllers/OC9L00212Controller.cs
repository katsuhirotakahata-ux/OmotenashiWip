using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Models.VehicleWash;

namespace Lexus.Omotenashi.L2Web.Controllers
{
    public class OC9L00212Controller : BaseController<OC9L00212Model>
    {
        #region 非公開定数

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "OC9L00212";

        /// <summary>
        /// 通知ID：洗車待ち目安表示 
        /// </summary>
        private const string TUTI_ID_CARWASH = "2320";

        #endregion

        #region 公開関数

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public OC9L00212Controller()
            : base(new OC9L00212Model())
        {
        }

        //
        // GET: /OC9L00212/

        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 来店者情報を読み込みます。
        /// </summary>
        /// <param name="KaisyaCode">会社コード</param>
        /// <param name="TenpoCode">店舗コード</param>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <param name="RaitenMokutekiCode">来店目的コード</param>
        /// <returns>来店者情報</returns>
        [HttpPost]
        public ActionResult Load(string KaisyaCode, string TenpoCode, decimal RaitenTutiId, decimal RaitenMokutekiCode,
            string RaitenMokutekiName, string MatiGaisyutuKbn, string ModoriDate, string ModoriTime)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. KaisyaCode:{0}, TenpoCode:{1}, RaitenTutiId:{2}, RaitenMokutekiCode:{2}", KaisyaCode, TenpoCode, RaitenTutiId));

            L0ServiceContext l0Context = new L0ServiceContext("OC9L00212", this.Context);
            OC9L00212Model person = l0Context.OC9L00212.Load(KaisyaCode, TenpoCode, RaitenTutiId, RaitenMokutekiCode,
                RaitenMokutekiName, MatiGaisyutuKbn, ModoriDate, ModoriTime);

            @ViewData["OC9L00212Model"] = person;

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return PartialView("_OC9L00212");
        }

        /// <summary>
        /// 来店者情報を読み込みます。
        /// </summary>
        /// <param name="KaisyaCode">会社コード</param>
        /// <param name="TenpoCode">店舗コード</param>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <param name="RaitenMokutekiCode">来店目的コード</param>
        /// <returns>来店者情報</returns>
        public OC9L00212Model GetModel(string KaisyaCode, string TenpoCode, decimal RaitenTutiId, decimal RaitenMokutekiCode,
            string RaitenMokutekiName, string MatiGaisyutuKbn, string ModoriDate, string ModoriTime)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. KaisyaCode:{0}, TenpoCode:{1}, RaitenTutiId:{2}, RaitenMokutekiCode:{3}", KaisyaCode, TenpoCode, RaitenTutiId, RaitenMokutekiCode));

            L0ServiceContext l0Context = new L0ServiceContext("OC9L00212", this.Context);

            OC9L00212Model person = l0Context.OC9L00212.Load(KaisyaCode, TenpoCode, RaitenTutiId, RaitenMokutekiCode,
                RaitenMokutekiName, MatiGaisyutuKbn, ModoriDate, ModoriTime);

            SettingMasterModel setModoriTime = l0Context.SettingMaster.GetSettingMaster(KaisyaCode, TenpoCode, "L02", "0007");

            if (setModoriTime == null || string.IsNullOrWhiteSpace(setModoriTime.SettingValue))
            {
                Log.Info(string.Format("{0} TVWL003M does not exist Parameters is [CD_GMBLOCK=L02,CD_SETTING=0007]", MethodBase.GetCurrentMethod().Name));
                person.ModoriTimeInterval = "5";
            }
            else
            {
                person.ModoriTimeInterval = setModoriTime.SettingValue.Trim();
            }

            return person;
        }

        /// <summary>
        /// 来店者情報を保存します。
        /// </summary>
        /// <param name="person">来店者情報</param>
        /// <returns>正常終了時は"OK"</returns>
        public object Commit(OC9L00212Model model)
        {
            L0ServiceContext l0Context = new L0ServiceContext("OC9L00212", this.Context);

            try
            {
                Log.Trace(string.Format("Begin."));
                var watch = Stopwatch.StartNew();
                Log.Trace(string.Format("Begin. rttCd:{0}, kaisyaCd:{1}, tenpoCd:{2}, mokutekiCd{3}, mokutekiMj{4}, matiazukariKb{5}, modoriDd{6}, modoriTm{7}, sntagymeMj{7}",
                        model.rttCd, model.kaisyaCd, model.tenpoCd, model.mokutekiCd, model.mokutekiMj, model.matiazukariKb, model.modoriDd, model.modoriTm, model.sntagymeMj));

                // トランザクション開始
                l0Context.Start();

                l0Context.OC9L00212.Commit(model);

                // トランザクション終了[コミット]
                l0Context.Success();

                Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

                return "OK";
            }
            catch (Exception ex)
            {
                // トランザクション終了[ロールバック]
                l0Context.Abort();

                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
                return ex.Message;
            }
        }

        /// <summary>
        /// 洗車時の戻り予定時間を取得
        /// </summary>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <param name="KokyakuId">顧客ID</param>
        /// <param name="SyaryoId">車両ID</param>
        /// <returns></returns>
        public ActionResult GetModoriTimeAtCarWash(decimal RaitenTutiId, decimal KokyakuId, decimal SyaryoId)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }

            string resultCode = "0";
            string message = string.Empty;
            string washNo = "";
            string modoriDate = "";
            string modoriTime = "";
            var watch = Stopwatch.StartNew();

            string param = string.Format("(param:RaitenTutiId=[{0}], KokyakuId=[{1}], SyaryoId=[{2}])", RaitenTutiId, KokyakuId, SyaryoId);
            Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

            try
            {
                L0ServiceContext l0Context = new L0ServiceContext(FUNC_ID, this.Context);
                
                // トランザクション開始
                this.Context.Start();

                // 洗車予約取得
                WashWaitInfo washInfo = l0Context.ReceptionService.GetCarWashReservation(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId, L2Constant.TVWL225TConst.KB_WASHMOTO.ReceptionBoard);
                washNo = washInfo.WashNo.ToString();
                modoriDate = washInfo.WashEndTime.ToString("MM/dd");
                modoriTime = washInfo.WashEndTime.ToString("HH:mm");

                // トランザクション終了[コミット]
                this.Context.Success();

                // 管理ﾓﾆﾀｰへPushする
                // Push通知
                l0Context.GeneralPurposeNotification.Notify(UserInfo.CdKaisya, UserInfo.CdSyozoTen, TUTI_ID_CARWASH);
            }
            catch (Exception e)
            {
                // トランザクション終了[ロールバック]
                this.Context.Abort();

                Log.Error(e.Message);
                Log.Error(e.StackTrace);
                resultCode = "9999";
            }

            Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return Json(new { ResultCode = resultCode, Message = message, ModoriDate = modoriDate, ModoriTime = modoriTime, WashNo = washNo });
        }

        #endregion
    }
}
