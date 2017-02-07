using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web.Mvc;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;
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
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>View</returns>
        public ActionResult Index(string cdKaisya, string cdTenpo)
        {
            var ck = CreateCommonKey();
            Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, ck.KaisyaCd, ck.TenpoCd));

            var staffId = HttpContext.Request.Params["cdSyain"];

            try
            {
                var l0Context = new L0ServiceContext(FUNC_ID, Context);
                ck.SettingMaster = l0Context.SettingMaster.GetSettingMaster(ck.KaisyaCd, ck.TenpoCd, L3Constant.DB.CD_GMBLOCK.L03);

                string interval = ck.GetSettingMasterValue(L3Constant.CD_SETTING.SC_STAFF_RETURN_SET_INTERVAL);
                if (interval == null) 
                {
                    interval = "15";
                }
                ViewBag.ReturnTimeInterval = int.Parse(interval);

                Model = Context.SC9L30321.GetStaffSchedule(ck, staffId);

                Model.WorkCategoryList = new List<SC9L30321Model.WorkCategory>();
                Model.WorkCategoryList.Add(new SC9L30321Model.WorkCategory("出勤", L3Constant.DB.KB_SCHEDULE.OFFICE_IN));
                Model.WorkCategoryList.Add(new SC9L30321Model.WorkCategory("外出", L3Constant.DB.KB_SCHEDULE.GOING_OUT));
                Model.WorkCategoryList.Add(new SC9L30321Model.WorkCategory("退勤", L3Constant.DB.KB_SCHEDULE.OFFICE_OUT));
                Model.WorkCategoryList.Add(new SC9L30321Model.WorkCategory("休暇", L3Constant.DB.KB_SCHEDULE.HOLIDAY));
                Model.WorkCategoryList.Add(new SC9L30321Model.WorkCategory("応対", L3Constant.DB.KB_SCHEDULE.SERVING));

                Model.StaffId = staffId;
                Model.StaffName = HttpContext.Request.Params["staffName"];

                ViewBag.errMsg0 = Message[Msg.MSG30321001];
            }
            catch (ArgumentException ex)
            {
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
                    , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
            }
            catch (ApplicationException ex)
            {
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
                    , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
            }
            catch (Exception ex)
            {
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
                    , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
            }

            Log.Trace(LogUtil.CreateCommonEndMsg(this.Context.UserId, ck.KaisyaCd, ck.TenpoCd));
            return View(Model);
        }

        /// <summary>
        /// スケジュール登録処理
        /// </summary>
        /// <param name="aData">登録データ</param>
        /// <returns>View</returns>
        public ActionResult RegistStaffSchedule(string scId, string date, string detail, string category, string startDate, string endDate)
        {
            var ck = CreateCommonKey();
            Log.Trace(LogUtil.CreateCommonStartMsg(this.Context.UserId, ck.KaisyaCd, ck.TenpoCd));

            string ret = "OK";
            try
            {
                Context.Start();

                // SCスケジュール登録
                int res = Context.SC9L30321.RegistStaffSchedule(ck, scId, detail, category, startDate, endDate);
                if (res != ReturnCode.SUCCESS) 
                {
                    ret = "err";
                }
                // SC在店設定変更通知
                Context.L3PushNotify.SendNotifyScScheduleSet(FUNC_ID, ck);

                Context.Success();
            }
            catch (ArgumentException ex)
            {
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
                    , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
                ret = "err";
                Context.Abort();
            }
            catch (ApplicationException ex)
            {
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
                    , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
                ret = "err";
                Context.Abort();
            }
            catch (Exception ex)
            {
                Log.Error(String.Format("FuncId:{0}, UserID:{1}, ErrMsg:{2}, StackTrace:{3}"
                    , FUNC_ID, UserInfo.CdSyain, ex.Message, ex.StackTrace));
                ret = "err";
                Context.Abort();
            }

            Log.Trace(LogUtil.CreateCommonEndMsg(this.Context.UserId, ck.KaisyaCd, ck.TenpoCd));
            return Json(ret);
        }
    }

}
