using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Mvc;

namespace Lexus.Omotenashi.L0Web.Controllers
{
    /// <summary>
    /// SC9L09913_iPhoneメニュー画面
    /// </summary>
    public class SC9L09913Controller : BaseController<SC9L09913Model>
    {

        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L09913Controller()
            : base(new SC9L09913Model())
        {
        }

        #endregion
        #region 公開関数

        public ActionResult Index()
        {
            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

            // メッセージマスタからメッセージを取得
            this.Model.LogOutMessage = Message[Msg.MSG09916001];

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
            return View(this.Model);
        }

        #endregion

    }
}
