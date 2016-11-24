using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;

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

        #region 非公開定数

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "SC9L20116";

        #endregion

        #region 公開関数

        public ActionResult Index()
        {
            try
            {
                Log.Info(" 初期表示処理 開始");

                // プッシュID登録
                if (this.Model != null)
                {
                    this.Model.PushUserId = FUNC_ID + "@" + UserInfo.CdKaisya + UserInfo.CdSyozoTen.PadRight(3, ' ');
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
                    this.Model.notifyEntity = this.Context.SC9L20116Service.GetNotifyVisitInfo(this.Model.RaitenTutiId);
                }


                Log.Info(" 初期表示処理 終了");
                return View(this.Model);
            }
            catch (Exception e)
            {
                Log.Error(e);
                throw;
            }
        }

        /// <summary>
        /// 来店通知チップのステータスチェック
        /// </summary>
        /// <returns>true/false</returns>
        public bool CheckNotifyVisitInfo(decimal notifyVisitId)
        {
            return this.Context.SC9L20116Service.CheckNotifyVisitInfo(notifyVisitId);
        }

        /// <summary>
        /// 来店目的情報を更新する
        /// </summary>
        /// <returns>true/false</returns>
        public void UpdateNotifyVisitInfo(decimal notifyVisitId, decimal cstmrCd, string cameraCd)
        {
            this.Context.SC9L20116Service.UpdateNotifyVisitInfo(notifyVisitId, DateTime.Now, "30", UserInfo.CdSyain);

            L0ServiceContext l0ServiceContent = new L0ServiceContext("SC9L20116");

            //AC9L30312_来店者情報登録APIの呼び出し
            l0ServiceContent.VisitorService.SetInitStatus(UserInfo.CdKaisya, UserInfo.CdSyozoTen, notifyVisitId, cstmrCd);

            //AC9L30312_来店者情報登録APIの呼び出し
            l0ServiceContent.VisitorService.SetMainChipCustomer(UserInfo.CdKaisya, UserInfo.CdSyozoTen, notifyVisitId);

            Dictionary<string, string> pushParams = new Dictionary<string, string>();

            // SC9L20115 来店表示(管理モニター)へのPush通知
            pushParams.Add("CAMERACODE", cameraCd);
            l0ServiceContent.GeneralPurposeNotification.Notify(UserInfo.CdKaisya, UserInfo.CdSyozoTen, "2180", pushParams);

            // SC9L30302 お客様行先管理へのPush通知
            pushParams = new Dictionary<string, string>();
            pushParams.Add("kaisyaCd", UserInfo.CdKaisya);
            pushParams.Add("tenpoCd", UserInfo.CdSyozoTen);
            pushParams.Add("rttCd", notifyVisitId.ToString());
            l0ServiceContent.GeneralPurposeNotification.Notify(UserInfo.CdKaisya, UserInfo.CdSyozoTen, "2030", pushParams);

            //SC9L30302 お客様行先管理へのPush通知
            l0ServiceContent.GeneralPurposeNotification.Notify(UserInfo.CdKaisya, UserInfo.CdSyozoTen, "4240", pushParams);

            // SC9L20128 来店通知(AS、警備用）へのPush通知
            pushParams = new Dictionary<string, string>();
            pushParams.Add("rttCd", notifyVisitId.ToString());
            l0ServiceContent.GeneralPurposeNotification.Notify(UserInfo.CdKaisya, UserInfo.CdSyozoTen, "2080", pushParams);
        }

        #endregion
    }
}
