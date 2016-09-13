using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2Biz.DTO;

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

        #region 公開関数

        /// <summary>
        /// 非通知追加確認画面表示
        /// </summary>
        /// <returns></returns>
        public ActionResult SC9L20124()
        {
            List<TVWL202MDTO> dto = this.Context.SC9L20124Service.GetNonNotificationTypeInfo("01", "001");


            return View();
        }

        #endregion
    }
}
