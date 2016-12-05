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

        public SC9L30321Controller()
            : base(new SC9L30321Model())
        {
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
            Log.Trace(LogUtil.CreateCommonStartMsg(cdKaisya, cdTenpo));

            var staffId = HttpContext.Request.Params["cdSyain"];

            var ck = CreateCommonKey();
            Model = Context.SC9L30321.GetStaffSchedule(ck, staffId);

            Model.WorkCategoryList = new List<SC9L30321Model.WorkCategory>();
            Model.WorkCategoryList.Add(new SC9L30321Model.WorkCategory("出勤", L3Constant.DB.KB_SCHEDULE.OFFICE_IN));
            Model.WorkCategoryList.Add(new SC9L30321Model.WorkCategory("外出", L3Constant.DB.KB_SCHEDULE.GOING_OUT));
            Model.WorkCategoryList.Add(new SC9L30321Model.WorkCategory("退勤", L3Constant.DB.KB_SCHEDULE.OFFICE_OUT));
            Model.WorkCategoryList.Add(new SC9L30321Model.WorkCategory("休暇", L3Constant.DB.KB_SCHEDULE.HOLIDAY));
            Model.WorkCategoryList.Add(new SC9L30321Model.WorkCategory("応対", L3Constant.DB.KB_SCHEDULE.SERVING));

            Model.StaffId = staffId;
            Model.StaffName = HttpContext.Request.Params["staffName"];
            
            Log.Trace(LogUtil.CreateCommonEndMsg(cdKaisya, cdTenpo));
            return View(Model);
        }

        /// <summary>
        /// マスタテーブル登録処理
        /// </summary>
        /// <param name="aData">登録データ</param>
        /// <returns>View</returns>
        public ActionResult RegistStaffSchedule(string scId, string date, string detail, string category, string startDate, string endDate)
        {
            int ret = ReturnCode.SUCCESS;
            try
            {
                Context.Start();
                var ck = CreateCommonKey();

                Log.Trace(LogUtil.CreateCommonStartMsg(ck.KaisyaCd, ck.TenpoCd));

                // SCスケジュール登録
                ret = Context.SC9L30321.RegistStaffSchedule(ck, scId, detail, category, startDate, endDate);
                // SC在店設定変更通知
                Context.L3PushNotify.SendNotifyScScheduleSet(FUNC_ID, ck);

                Log.Trace(LogUtil.CreateCommonStartMsg(ck.KaisyaCd, ck.TenpoCd));
                Context.Success();
            }
            catch (ArgumentException ex)
            {
                Context.Abort();
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                ret = ReturnCode.ERR_ARG;
            }
            catch (ApplicationException ex)
            {
                Context.Abort();
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                ret = ReturnCode.ERR_SEQUENCE;
            }
            catch (Exception ex)
            {
                Context.Abort();
                Log.Error(LogUtil.CreateCommonErrMsg(FUNC_ID, this.Context.UserId, ex));
                ret = ReturnCode.ERR_SEQUENCE;
            }
            return Json(ret);
        }
    }

}
