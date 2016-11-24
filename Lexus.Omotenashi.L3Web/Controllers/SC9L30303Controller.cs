using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Models.SC9L30303;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service.Views;
using Lexus.Omotenashi.L3Biz.Service.Interface.Views;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class SC9L30303Controller : BaseController<SC9L30303Model>
    {
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "SC9L30303";

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30303Controller()
            : base(new SC9L30303Model())
        {
        }

        /// <summary>
        /// 詳細画面初期描画
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdRtt"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        public ActionResult Index(string cdKaisya, string cdTenpo, decimal cdRtt, decimal chipNo)
        {
            Log.Info(LogUtil.CreateCommonStartMsg(this.Context.UserId, cdKaisya, cdTenpo, cdRtt, chipNo));

            try
            {
                // パラメータ取得
                this.Model =  this.Context.SC9L30303.GetParameter(cdKaisya, cdTenpo, cdRtt);

            }
            catch (Exception ex) 
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }
            
            Log.Info(LogUtil.CreateCommonEndMsg(this.Context.UserId, cdKaisya, cdTenpo));
            return View(this.Model);
        }

        /// <summary>
        /// 通知を送信する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdRtt"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        public ActionResult Notify(string cdKaisya, string cdTenpo, decimal cdRtt, string befTArea, string AftTArea)
        {
            Log.Info(LogUtil.CreateCommonStartMsg(this.Context.UserId, cdKaisya, cdTenpo, cdRtt, befTArea, AftTArea));
            try
            {
                // パラメータ取得
                this.Model = this.Context.SC9L30303.GetParameter(cdKaisya, cdTenpo, cdRtt);

            }
            catch (Exception ex)
            {
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
            }
            Log.Info(LogUtil.CreateCommonEndMsg(this.Context.UserId, cdKaisya, cdTenpo));
            return View(this.Model);
        }


    }
}
