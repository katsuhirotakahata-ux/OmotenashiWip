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
                        this.Model.rttCd = decimal.Parse(Request["RaitenTutiId"]);
                    }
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

        #endregion
    }
}
