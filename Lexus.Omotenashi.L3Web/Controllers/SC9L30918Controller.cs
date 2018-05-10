using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Diagnostics;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.Common.Util;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class SC9L30918Controller : BaseController<SC9L30918Model>
    {   
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30918Controller()
            : base(new SC9L30918Model())
        {
        }
        #endregion


        private const string FUNC_ID = "SC9L30918";

        CommonParameter _cp = null;
        /// <summary>
        /// 共通パラメータ
        /// </summary>
        private CommonParameter CommonParam
        {
            get
            {
                if (_cp == null)
                {
                    StackFrame stackFrame = new StackFrame(1);
                    _cp = new CommonParameter(stackFrame.GetMethod().Name, UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '));
                }
                return _cp;
            }
        }

        public ActionResult Index()
        {
            return View();
        }

        ///// <summary>
        ///// RFID更新
        ///// </summary>
        ///// <param name="cdRtt">来店通知ID</param>
        ///// <param name="mjTagInfo">RFIDタグ情報</param>
        ///// <returns></returns>
        ////[HttpPost]
        //public ActionResult UpdateRFID(decimal cdRtt, string mjTagInfo)
        //{
            
        //    try 
        //    {
        //        if (IsUpdateRFID(mjTagInfo))
        //        {
        //            //更新を実行
        //            int result;
        //            var watch = Stopwatch.StartNew();

        //            Log.Trace(string.Format("Begin. CdKaisya:{0}, CdTenpo:{1}, CdRtt:{2}, mjTagInfo:{3}",
        //                                     UserInfo.CdKaisya,
        //                                     UserInfo.CdSyozoTen.PadRight(3, ' '),
        //                                     cdRtt,
        //                                     mjTagInfo));
                    
        //            this.Context.Start();

        //            result = this.Context.SC9L30918.UpdateRFID(UserInfo.CdKaisya,
        //                                                       UserInfo.CdSyozoTen.PadRight(3, ' '),
        //                                                       cdRtt,
        //                                                       mjTagInfo);
                    

        //            this.Context.Success();

        //            //通知ID：4390(RFID変更通知)を送信
        //            Context.L3PushNotify.SendNotifyRFIDUpdate(FUNC_ID, CommonParam, cdRtt);

        //            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
        //        }
        //        else
        //        {
        //            return Json(-1);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        this.Context.Abort();
        //        Log.Error(ex);
        //        return Json(-1);
        //    }

        //    return Json(0);
        //}

        ///// <summary>
        ///// RFID削除
        ///// </summary>
        ///// <param name="cdRtt">来店通知ID</param>
        ///// <returns></returns>
        ////[HttpPost]
        //public ActionResult DeleteRFID(decimal cdRtt)
        //{

        //    try
        //    {
        //        int result;
        //        var watch = Stopwatch.StartNew();

        //        Log.Trace(string.Format("Begin. CdKaisya:{0}, CdTenpo:{1}, CdRtt:{2}",
        //                                 UserInfo.CdSyozoTen.PadRight(3, ' '),
        //                                 UserInfo.CdDealer,
        //                                 cdRtt));
                

        //        this.Context.Start();

        //        result = this.Context.SC9L30918.UpdateRFID(UserInfo.CdKaisya,
        //                                                   UserInfo.CdSyozoTen.PadRight(3, ' '),
        //                                                   cdRtt,
        //                                                   null);
                                                           
        //        this.Context.Success();

        //        //通知ID：4390(RFID変更通知)を送信
        //        Context.L3PushNotify.SendNotifyRFIDUpdate(FUNC_ID, CommonParam, cdRtt);

        //        Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
        //    }
        //    catch (Exception ex)
        //    {
        //        this.Context.Abort();
        //        Log.Error(ex);
        //        return Json(-1);
        //    }

        //    return Json(0);
        //}

        ///// <summary>
        ///// RFIDの更新可否チェック
        ///// </summary>
        ///// <param name="mjTagInfo">RFIDタグ情報</param>
        ///// <returns></returns>
        //private bool IsUpdateRFID(string mjTagInfo) 
        //{
        //    bool result = false;

        //    try
        //    {
        //        var watch = Stopwatch.StartNew();

        //        Log.Trace(string.Format("Begin. mjTagInfo:{0}",
        //                                     mjTagInfo));

        //        result = this.Context.SC9L30918.IsUpdateRFID(UserInfo.CdKaisya,
        //                                                     UserInfo.CdSyozoTen.PadRight(3, ' '),
        //                                                     mjTagInfo);
                

        //        Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
        //    }
        //    catch(Exception ex)
        //    {
        //        Log.Error(ex);
        //    }

        //    return result;
        //}

    }
}
