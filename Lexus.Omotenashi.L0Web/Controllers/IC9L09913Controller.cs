using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Lexus.Omotenashi.L0Web.Controllers
{
    /// <summary>
    /// ai21運用情報連携取得IF
    /// </summary>
    public class IC9L09913Controller : BaseController<IC9L09913Model>
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public IC9L09913Controller()
            : base(new IC9L09913Model())
        {

        }

        #endregion

        #region 公開関数

        /// <summary>
        /// ai21稼働時間外判定
        /// </summary>
        /// <returns>ai21接続可否</returns>
        [HttpPost]
        public ActionResult IsAi21Usable()
        {
            try
            {
                L0ServiceContext l0SvcContext = new L0ServiceContext("IC9L09913", this.Context);
                IAi21OutsideHoursJudgementService ai21Service = Ai21OutsideHoursJudgementService.GetInstance(l0SvcContext);

                // ai21稼働時間外チェック
                bool ai21Usable = ai21Service.IsAi21Usable();

                if (ai21Usable)
                {
                    return Content(L0Constant.IC9L09913Const.AI21_AVAILABLE);
                }
                else
                {
                    return Content(L0Constant.IC9L09913Const.AI21_UNAVAILABLE);
                }
            }
            catch (Exception e)
            {
                Log.Info(e.Message);
                Log.Info(e.StackTrace);
                return Content(L0Constant.IC9L09913Const.AI21_AVAILABLE);
            }
        }

        #endregion
    }
}
