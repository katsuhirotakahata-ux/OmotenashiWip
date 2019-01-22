using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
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
    public class SC9L09811Controller : BaseController<SC9L00225Model>
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L09811Controller()
            : base(new SC9L00225Model())
        {

        }

        #endregion

        //
        // GET: /SC9L09811/
        #region 非公開定数

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "SC9L09811";

        #endregion

        #region 公開関数

        public ActionResult Index()
        {

            try
            {
                var watch = Stopwatch.StartNew();
                Log.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

                L0ServiceContext l0SvcContext = new L0ServiceContext("SC9L09811", this.Context);
                this.Model = l0SvcContext.SC9L00225Service.GetInitData(UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '));

                // プッシュID登録
                if (this.Model != null)
                {
                    this.Model.PushUserId = FUNC_ID + "@" + UserInfo.CdKaisya + UserInfo.CdSyozoTen.PadRight(3, ' ');
                }

                //引数：画面表示モード
                this.Model.displayMode = "11";
                this.Model.MSG20123013 = Message[Msg.MSG20123013];
                this.Model.MSG20123014 = Message[Msg.MSG20123014];

                Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                return View(this.Model);
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }
        }
        #endregion

    }
}
