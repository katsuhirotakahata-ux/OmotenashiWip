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
    public class SC9L30321Controller : BaseController<SC9L30321Model>
    {
        private const string FUNC_ID = "SC9L30321";

        private L3ServiceContext _serviceContext;

        public SC9L30321Controller()
            : base(new SC9L30321Model())
        {
            _serviceContext = new L3ServiceContext(FUNC_ID);
            _serviceContext.SetUserIdFunc(new Func<string>(() =>
            {
                // TODO: ユーザーID取得
                var userId = Request.Cookies["L3Omotenashi.UserId"];
                if (userId != null)
                    return userId.Value;
                else
                    return "unknown";
            }));
        }

        private CommonKey CreateCommonKey()
        {
            // 共通キー
            CommonKey cmnkey = new CommonKey()
            {
                KaisyaCd = UserInfo.CdKaisya,
                TenpoCd = UserInfo.CdSyozoTen
            };
            return cmnkey;
        }

        /// <summary>
        /// 画面表示
        /// </summary>
        /// <param name="seiriNo">登録No整理番号</param>
        /// <returns>View</returns>
        public ActionResult Index(string cdKaisya, string cdTenpo)
        {
            Log.Info(LogUtil.CreateCommonStartMsg(cdKaisya, cdTenpo));

            Model.WorkCategoryList = new List<SC9L30321Model.WorkCategory>();
            Model.WorkCategoryList.Add(new SC9L30321Model.WorkCategory("出勤", L3Constant.DB.KB_SCHEDULE.OFFICE_IN));
            Model.WorkCategoryList.Add(new SC9L30321Model.WorkCategory("外出", L3Constant.DB.KB_SCHEDULE.GOING_OUT));
            Model.WorkCategoryList.Add(new SC9L30321Model.WorkCategory("退勤", L3Constant.DB.KB_SCHEDULE.OFFICE_OUT));
            Model.WorkCategoryList.Add(new SC9L30321Model.WorkCategory("休暇", L3Constant.DB.KB_SCHEDULE.HOLIDAY));
            Model.WorkCategoryList.Add(new SC9L30321Model.WorkCategory("応対", L3Constant.DB.KB_SCHEDULE.SERVING));

            Model.StaffId = HttpContext.Request.Params["cdSyain"];
            Model.StaffName = HttpContext.Request.Params["staffName"];

            Log.Info(LogUtil.CreateCommonEndMsg(cdKaisya, cdTenpo));
            return View(Model);
        }

        /// <summary>
        /// マスタテーブル登録処理
        /// </summary>
        /// <param name="aData">登録データ</param>
        /// <returns>View</returns>
        public ActionResult RegistStaffSchedule(string scId, string date, string detail, string category, string startDate, string endDate)
        {
            var ck = CreateCommonKey();

            Log.Info(LogUtil.CreateCommonStartMsg(ck.KaisyaCd, ck.TenpoCd));

            // SCスケジュール登録
            var ret = _serviceContext.SC9L30321.RegistStaffSchedule(ck, scId, detail, category, startDate, endDate);
            // SC在店設定変更通知
            _serviceContext.L3PushNotify.SendNotifyScScheduleSet(FUNC_ID, ck);
            
            Log.Info(LogUtil.CreateCommonStartMsg(ck.KaisyaCd, ck.TenpoCd));
            return Json(ret);
        }
    }

}