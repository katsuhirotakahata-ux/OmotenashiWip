using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.Common.Util;

namespace Lexus.Omotenashi.L2Web.Controllers
{
    /// <summary>
    /// 非通知設定管理画面 コントローラ
    /// </summary>
    public class SC9L20125Controller : BaseController<SC9L20125Model>
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L20125Controller()
            : base(new SC9L20125Model())
        {

        }
		 
	    #endregion

        #region 非公開定数

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "SC9L20125";

        #endregion

        #region 公開関数

        /// <summary>
        /// 非通知設定管理画面表示
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 検索処理
        /// </summary>
        /// <returns></returns>
        public ActionResult Search()
        {
            return View();
        }

        /// <summary>
        /// 削除処理
        /// </summary>
        /// <returns></returns>
        public ActionResult Delete()
        {
            return View();
        }


        #endregion
    }
}
