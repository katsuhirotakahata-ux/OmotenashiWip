using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Web.Mvc;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Interface;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class SC9L30328Controller : BaseController<SC9L30328Model>
    {
        private const string FUNC_ID = "SC9L30328";

        public SC9L30328Controller()
            : base(new SC9L30328Model())
        {
        }

        private CommonKey CreateCommonKey()
        {
            // 共通キー
            CommonKey cmnkey = new CommonKey()
            {
                KaisyaCd = UserInfo.CdKaisya,
                TenpoCd = UserInfo.CdSyozoTen.PadRight(3, ' ')
            };
            return cmnkey;
        }

        /// <summary>
        /// 画面表示
        /// </summary>
        /// <returns>View</returns>
        public ActionResult Index()
        {
            // アプリケーションパス
            ViewBag.BaseUrl = "http://" + Request.Url.Authority +
                Request.ApplicationPath.TrimEnd('/');

            CommonKey ck = CreateCommonKey();

            // TODO: 会社コード、店舗コード取得
            ViewBag.CdKaisya = ck.KaisyaCd;
            ViewBag.CdTenpo = ck.TenpoCd;

            return View();

            //Log.Info(LogUtil.CreateCommonStartMsg(cdKaisya, cdTenpo));

            //var tareaCd = HttpContext.Request.Params["tareaCd"];

            //var ck = CreateCommonKey();
            ////Model = Context.SC9L30302.GetAreaData(ck, tareaCd);

            ////Model.WorkCategoryList = new List<SC9L30321Model.WorkCategory>();
            ////Model.WorkCategoryList.Add(new SC9L30321Model.WorkCategory("出勤", L3Constant.DB.KB_SCHEDULE.OFFICE_IN));
            ////Model.WorkCategoryList.Add(new SC9L30321Model.WorkCategory("外出", L3Constant.DB.KB_SCHEDULE.GOING_OUT));
            ////Model.WorkCategoryList.Add(new SC9L30321Model.WorkCategory("退勤", L3Constant.DB.KB_SCHEDULE.OFFICE_OUT));
            ////Model.WorkCategoryList.Add(new SC9L30321Model.WorkCategory("休暇", L3Constant.DB.KB_SCHEDULE.HOLIDAY));
            ////Model.WorkCategoryList.Add(new SC9L30321Model.WorkCategory("応対", L3Constant.DB.KB_SCHEDULE.SERVING));

            ////Model.StaffId = staffId;
            ////Model.StaffName = HttpContext.Request.Params["staffName"];
            
            //Log.Info(LogUtil.CreateCommonEndMsg(cdKaisya, cdTenpo));
            //return View(Model);
        }

        /// <summary>
        /// 店内利用状況詳細データ取得
        /// </summary>
        /// <param name="tAreaCd">店内エリアコード</param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetUsedAreaData(string tAreaCd)
        {
            var ck = CreateCommonKey();

            

            return null;
        }

        /// <summary>
        /// マスタテーブル登録処理
        /// </summary>
        /// <param name="aData">登録データ</param>
        /// <returns>View</returns>
    //    public ActionResult RegistStaffSchedule(string scId, string date, string detail, string category, string startDate, string endDate)
    //    {
    //        int ret = ReturnCode.SUCCESS;
    //        try
    //        {
    //            Context.Start();
    //            var ck = CreateCommonKey();

    //            Log.Info(LogUtil.CreateCommonStartMsg(ck.KaisyaCd, ck.TenpoCd));

    //            // SCスケジュール登録
    //            ret = Context.SC9L30321.RegistStaffSchedule(ck, scId, detail, category, startDate, endDate);
    //            // SC在店設定変更通知
    //            Context.L3PushNotify.SendNotifyScScheduleSet(FUNC_ID, ck);

    //            Log.Info(LogUtil.CreateCommonStartMsg(ck.KaisyaCd, ck.TenpoCd));
    //            Context.Success();
    //        }
    //        catch (ArgumentException ex)
    //        {
    //            Context.Abort();
    //            ret = ReturnCode.ERR_ARG;
    //        }
    //        catch (ApplicationException ex)
    //        {
    //            Context.Abort();
    //            ret = ReturnCode.ERR_SEQUENCE;
    //        }
    //        catch (Exception ex)
    //        {
    //            Context.Abort();
    //            ret = ReturnCode.ERR_SEQUENCE;
    //        }
    //        return Json(ret);
    //    }
    }

}
