using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2Biz.DTO;
using Lexus.Omotenashi.Common.Util;

namespace Lexus.Omotenashi.L2Web.Controllers
{
    public class SC9L20124Controller : BaseController<SC9L20124ViewModel>
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L20124Controller()
            : base(new SC9L20124ViewModel())
        {

        }
		 
	    #endregion

        #region 非公開定数

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "SC9L20124";

        /// <summary>
        /// 日時フォーマット
        /// </summary>
        private const string FMT_DT = "yyyy/MM/dd HH:mm:ss";

        #endregion


        #region 公開関数

        /// <summary>
        /// 非通知追加確認画面表示
        /// </summary>
        /// <returns></returns>
        public ActionResult SC9L20124()
        {
            try
            {
                string param = string.Format("(param:NotifyVisitId=[{0}])",　Request["NotifyVisitId"]);
                Log.Info("[" + DateTime.Now.ToString(FMT_DT) + "][" + FUNC_ID + "] 非通知追加確認画面表示 開始" + param);

                this.Model.NotifyVisitInfo = this.Context.SC9L20124Service.GetNotifyVisitInfo(1);
                this.Model.NonNotificationTypeList = this.Context.SC9L20124Service.GetNonNotificationTypeInfo(UserInfo.CdKaisya, UserInfo.CdSyozoTen);

                Log.Info("[" + DateTime.Now.ToString(FMT_DT) + "][" + FUNC_ID + "] 非通知追加確認画面表示 終了");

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
