using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Lexus.Omotenashi.Common.Util;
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
        public void UpdateNotifyVisitInfo(decimal notifyVisitId)
        {
            this.Context.SC9L20116Service.UpdateNotifyVisitInfo(notifyVisitId, DateTime.Now, "30", UserInfo.CdSyain);
        }

        #endregion
    }
}
