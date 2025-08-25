using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using System.Diagnostics;
using System.Reflection;
using System.Web.Mvc;

namespace Lexus.Omotenashi.L0Web.Controllers
{
    public class SC9L09914Controller : BaseController<SC9L09914Model>
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L09914Controller()
            : base(new SC9L09914Model())
        {
        }
        #endregion

        public ActionResult Index()
        {
            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

            Log.Info("★★★★★★★★★" +  "通知履歴取得前" + UserInfo);

            // 通知履歴を取得
            this.Model.NotificationHistory = this.Context.SC9L09914.GetNotificationHistoryMaster(UserInfo.CdKaisya, UserInfo.CdSyozoTen);

            Log.Info("★★★★★★★★★" + "通知履歴取得後"+ UserInfo);

            // メッセージマスタからメッセージを取得
            this.Model.LogOutMessage = Message[Msg.MSG09916001];

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
            return View(this.Model);
        }

    }
}
